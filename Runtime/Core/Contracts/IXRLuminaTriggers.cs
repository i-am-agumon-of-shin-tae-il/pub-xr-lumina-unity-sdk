using System;
using System.Threading.Tasks;

using XRLumina.Core.Models;

namespace XRLumina.Core.Contracts
{
    /// <summary>
    /// 엔진에서 공용 코어로 전달하는 실행 및 데이터 제출 계약
    /// </summary>
    public interface IXRLuminaTriggers : IDisposable
    {
        /// <summary>
        /// 현재 세션 조회
        /// </summary>
        SessionData Session { get; }
        /// <summary>
        /// 코어 실행 상태 조회
        /// </summary>
        bool IsRunning { get; }
        /// <summary>
        /// 세션 인증 상태 조회
        /// </summary>
        bool IsAuthenticated { get; }
        /// <summary>
        /// 코어가 확정한 측정 상태 조회
        /// </summary>
        bool IsMeasuring { get; }
        /// <summary>
        /// 연결과 호스트 탐색 시작
        /// </summary>
        void Start();
        /// <summary>
        /// 엔진 스레드에서 결과 콜백 처리
        /// </summary>
        void Tick(double deltaSeconds);
        /// <summary>
        /// 연결 종료와 대기 요청 취소
        /// </summary>
        void Stop();
        /// <summary>
        /// 측정 시작 요청
        /// </summary>
        bool RequestStart();
        /// <summary>
        /// 측정 종료 요청
        /// </summary>
        bool RequestFinish();
        /// <summary>
        /// 사용자 자세 데이터 제출
        /// </summary>
        bool SendTracking(Tracking value);
        /// <summary>
        /// 상호작용 데이터 제출
        /// </summary>
        bool SendInteractionEvent(InteractionEvent value);
        /// <summary>
        /// 공간 메쉬 제출
        /// </summary>
        bool SendMesh(Mesh value);
        /// <summary>
        /// 준비된 맵의 식별자와 이동 영역을 등록한다.
        /// </summary>
        bool SetMapReady(string mapId, string mapName, Mesh mesh);
        /// <summary>
        /// 현재 방문을 닫고 새 맵 준비를 기다린다.
        /// </summary>
        bool BeginMapTransition();
        /// <summary>
        /// 시선 데이터 제출
        /// </summary>
        bool SendGaze(Gaze value);
        /// <summary>
        /// 촬영 위치와 회전 제출
        /// </summary>
        bool SendCameraPose(CameraPose value);
        /// <summary>
        /// 미러링 설정을 공용 코어에 적용
        /// </summary>
        void ConfigureMirroring(MirroringOptions options);
        /// <summary>
        /// 코어가 현재 요청한 GPU 캡처 조회
        /// </summary>
        bool PollMirrorCapture(out MirrorCapture capture);
        /// <summary>
        /// 원본 픽셀을 코어의 JPEG 인코딩과 전송에 제출
        /// </summary>
        bool SubmitMirrorPixels(ulong captureId, byte[] pixels, int rowStride, MirrorPixelFormat format, bool bottomUp);
        /// <summary>
        /// 실패하거나 해제된 GPU 캡처 취소
        /// </summary>
        void CancelMirrorCapture(ulong captureId);
        /// <summary>
        /// JPEG 미러링 이미지 제출
        /// </summary>
        bool SendMirrorFrame(byte[] bytes);
        /// <summary>
        /// 측정 캡처 이미지 제출
        /// </summary>
        bool SendCapture(string name, byte[] bytes);
        /// <summary>
        /// 휴리스틱 발생 조건과 이미지 제출
        /// </summary>
        bool SendScreenshot(string name, HeuristicScreenshotTrigger trigger, byte[] bytes);
        /// <summary>
        /// 업로드 완료 확인 요청과 콜백 식별자 반환
        /// </summary>
        string Flush(FlushGroup group, float interval, double timeoutSeconds = 10);
        /// <summary>
        /// 코어 완료 콜백과 연결한 업로드 결과 대기. 완료와 시간 제한 처리를 위해 Tick 호출 유지
        /// </summary>
        Task<FlushResult> FlushAsync(FlushGroup group, float interval, double timeoutSeconds = 10);
    }
}
