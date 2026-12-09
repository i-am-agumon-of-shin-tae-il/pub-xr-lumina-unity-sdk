using System.Collections;

using UnityEngine;
using UnityEngine.Rendering;

using XRLumina.Core.Contracts;
using XRLumina.Core.Models;
using XRLumina.Unity.Components.Client;
using XRLumina.Unity.Configuration;

namespace XRLumina.Unity.Components.Features
{
    /// <summary>
    /// 엔진 프레임 종료 시 코어가 요청한 카메라 픽셀을 제공
    /// </summary>
    public sealed class XRLuminaMirroringController : MonoBehaviour
    {
        [SerializeField] private XRLuminaMirroringSettings settings;

        private XRLuminaClientController _rig;
        private IXRLuminaTriggers _client;
        private Coroutine _captureCoroutine;
        private RenderTexture _renderTexture;
        private byte[] _pixels;
        private bool _readbackPending;
        private ulong _captureId;
        private int _resourceGeneration;

        /// <summary>
        /// 클라이언트 참조와 캡처 설정을 연결한다.
        /// </summary>
        internal void Initialize(XRLuminaClientController client)
        {
            _rig = client;
            _client = client.Client;
            if (!client.DesktopEnabled || _client == null)
            {
                enabled = false;
                return;
            }
            if (settings == null)
            {
                Debug.LogError("[XRLumina] Mirroring 컨트롤러의 Settings에 설정 어셋을 연결해 주세요.", this);
                enabled = false;
                return;
            }
            if (isActiveAndEnabled)
            {
                OnEnable();
            }
        }

        /// <summary>
        /// 활성화된 캡처 어댑터의 설정과 프레임 종료 호출을 연결한다.
        /// </summary>
        private void OnEnable()
        {
            if (!HasClient() || settings == null || _captureCoroutine != null)
            {
                return;
            }
            Configure(true);
            _captureCoroutine = StartCoroutine(CaptureLoop());
        }

        /// <summary>
        /// 비활성화 시 코어 요청과 엔진 렌더링 자원을 정리한다.
        /// </summary>
        private void OnDisable()
        {
            if (_captureCoroutine != null)
            {
                StopCoroutine(_captureCoroutine);
                _captureCoroutine = null;
            }
            if (HasClient())
            {
                _client.CancelMirrorCapture(_captureId);
                Configure(false);
            }
            ++_resourceGeneration;
            _captureId = 0;
            ReleaseBuffers();
        }

        /// <summary>
        /// 프레임 종료마다 코어의 GPU 캡처 요청을 확인한다.
        /// </summary>
        private IEnumerator CaptureLoop()
        {
            var endOfFrame = new WaitForEndOfFrame();
            while (true)
            {
                yield return endOfFrame;
                CaptureFrame();
            }
        }

        /// <summary>
        /// 엔진 설정을 코어에 전달하며 스트림 시작과 주기는 코어에 맡긴다.
        /// </summary>
        private void Configure(bool available)
        {
            _client.ConfigureMirroring(new MirroringOptions
            {
                Enabled = available && settings != null && settings.StreamEnabled,
                Width = settings != null ? settings.Width : 640,
                Height = settings != null ? settings.Height : 480,
                FramesPerSecond = settings != null ? settings.FramesPerSecond : 20,
                JpegQuality = settings != null ? settings.JpegQuality : 50,
            });
        }

        /// <summary>
        /// 코어의 현재 요청으로 카메라를 렌더링하고 GPU 읽기를 예약한다.
        /// </summary>
        private void CaptureFrame()
        {
            if (!HasClient())
            {
                return;
            }
            Configure(true);
            if (!_client.PollMirrorCapture(out var capture))
            {
                InvalidateReadback();
                if (capture.Width == 0)
                {
                    ReleaseBuffers();
                }
                return;
            }
            if (_readbackPending)
            {
                if (_captureId != capture.Id)
                {
                    InvalidateReadback();
                    ReleaseBuffers();
                }
                return;
            }
            var camera = _rig.HeadCamera;
            if (camera == null || !camera.isActiveAndEnabled)
            {
                _client.CancelMirrorCapture(capture.Id);
                return;
            }
            EnsureBuffers((int)capture.Width, (int)capture.Height);
            var target = _renderTexture;
            var previousTarget = camera.targetTexture;
            _captureId = capture.Id;
            var generation = _resourceGeneration;
            try
            {
                camera.targetTexture = target;
                camera.Render();
                _readbackPending = true;
                AsyncGPUReadback.Request(target, 0, TextureFormat.RGB24,
                    request => OnReadbackComplete(request, capture, generation, target));
            }
            catch
            {
                _readbackPending = false;
                _captureId = 0;
                _client.CancelMirrorCapture(capture.Id);
                throw;
            }
            finally
            {
                camera.targetTexture = previousTarget;
            }
        }

        /// <summary>
        /// GPU 픽셀을 하단 행부터 시작하는 버퍼로 전달하고 코어에서 JPEG 행 순서로 변환한다.
        /// </summary>
        private void OnReadbackComplete(AsyncGPUReadbackRequest request, MirrorCapture capture, int generation, RenderTexture target)
        {
            try
            {
                if (generation != _resourceGeneration || !HasClient())
                {
                    return;
                }
                if (request.hasError)
                {
                    _client.CancelMirrorCapture(capture.Id);
                    return;
                }
                var data = request.GetData<byte>();
                if (_pixels == null || data.Length != _pixels.Length)
                {
                    _client.CancelMirrorCapture(capture.Id);
                    return;
                }
                data.CopyTo(_pixels);
                _client.SubmitMirrorPixels(capture.Id, _pixels, (int)capture.Width * 3,
                    MirrorPixelFormat.Rgb24, true);
            }
            finally
            {
                _captureId = 0;
                _readbackPending = false;
                if (target != _renderTexture)
                {
                    target.Release();
                    Destroy(target);
                }
            }
        }

        /// <summary>
        /// 코어가 요청한 해상도에 맞는 엔진 버퍼를 준비한다.
        /// </summary>
        private void EnsureBuffers(int width, int height)
        {
            if (_renderTexture != null && _renderTexture.width == width && _renderTexture.height == height)
            {
                return;
            }
            ReleaseBuffers();
            _renderTexture = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            _pixels = new byte[width * height * 3];
        }

        /// <summary>
        /// 지연된 GPU 콜백이 현재 캡처에 접근하지 못하게 한다.
        /// </summary>
        private void InvalidateReadback()
        {
            if (_captureId != 0)
            {
                ++_resourceGeneration;
                _captureId = 0;
            }
        }

        /// <summary>
        /// 읽는 중인 렌더 타깃은 콜백에서 해제하고 나머지 버퍼는 즉시 해제한다.
        /// </summary>
        private void ReleaseBuffers()
        {
            if (_renderTexture != null && !_readbackPending)
            {
                _renderTexture.Release();
                Destroy(_renderTexture);
            }
            _renderTexture = null;
            _pixels = null;
        }

        /// <summary>
        /// 소유 클라이언트가 아직 같은 코어 브리지를 사용하는지 확인한다.
        /// </summary>
        private bool HasClient()
        {
            return _rig != null && _client != null && ReferenceEquals(_client, _rig.Client);
        }
    }
}
