using System;
using System.Threading;
using UnityEngine;
using XRLumina.Core.Interop;
using XRLumina.Unity.Configuration;

namespace XRLumina.Core.API
{
    public sealed class XRLuminaEventLogClient : IDisposable
    {
        private static readonly NativeEventLogMethods.Callback LogCallback = Receive;
        private IntPtr _native;
        private readonly int _owner = Thread.CurrentThread.ManagedThreadId;

        public bool IsReady { get { VerifyAccess(); return NativeEventLogMethods.Ready(_native) != 0; } }
        public string LastError { get { VerifyAccess(); return NativeMethods.Text(NativeEventLogMethods.StatusError(_native)); } }

        /// <summary>옵션을 Core에 전달하고 자체 인증 및 주기 전송을 시작한다.</summary>
        public XRLuminaEventLogClient(XRLuminaEventLogSettings settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }
            if (settings.BatchIntervalMs <= 0 || settings.RequestTimeoutMs <= 0 ||
                settings.MaxPendingBatches <= 0 || settings.MaxPendingBatches > 1024)
            {
                throw new ArgumentOutOfRangeException(nameof(settings));
            }
            var nativeOptions = new NativeEventLogMethods.Options
            {
                ServerUrl = settings.ServerUrl,
                AppKey = settings.ProjectAppAuthKey,
                BatchIntervalMs = (uint)settings.BatchIntervalMs,
                RequestTimeoutMs = (uint)settings.RequestTimeoutMs,
                MaxPendingBatches = new UIntPtr((uint)settings.MaxPendingBatches),
            };
            NativeEventLogMethods.Check(NativeEventLogMethods.Create(ref nativeOptions, LogCallback, IntPtr.Zero, out _native));
        }

        /// <summary>폐기된 객체와 다른 스레드의 접근을 방지한다.</summary>
        private void VerifyAccess()
        {
            if (_owner != Thread.CurrentThread.ManagedThreadId)
            {
                throw new InvalidOperationException("Call event log API on the creating thread.");
            }
            if (_native == IntPtr.Zero)
            {
                throw new ObjectDisposedException(nameof(XRLuminaEventLogClient));
            }
        }

        /// <summary>Core의 실제 전송 결과를 Unity 디버그 로그로 출력한다.</summary>
#if ENABLE_IL2CPP
        [AOT.MonoPInvokeCallback(typeof(NativeEventLogMethods.Callback))]
#endif
        private static void Receive(ref NativeEventLogMethods.Notice notice, IntPtr user)
        {
            try
            {
                bool authentication = notice.Type < 3;
                string operation = authentication ? "인증" : "배치 전송";
                string details = authentication ? "" : $", 항목 수={notice.ItemCount.ToUInt64()}, 데이터={NativeMethods.Text(notice.Body)}";
                string prefix = $"[XRLumina.EventLog] {operation}";
                if (notice.Type % 3 == 0)
                {
                    Debug.Log($"{prefix} 시작: 요청={notice.RequestId}{details}");
                }
                else if (notice.Type % 3 == 1)
                {
                    Debug.Log($"{prefix} 성공: 요청={notice.RequestId}{details}, HTTP={notice.HttpStatus}");
                }
                else
                {
                    Debug.LogWarning($"{prefix} 실패: 요청={notice.RequestId}{details}, HTTP={notice.HttpStatus}, 오류={NativeMethods.Text(notice.Error)}");
                }
            }
            catch (Exception)
            {
            }
        }

        /// <summary>이벤트 UUID와 증가량을 Core의 누적 딕셔너리에 전달한다.</summary>
        public bool EventLog(string eventUuid, long increment = 1)
        {
            VerifyAccess();
            bool accepted = NativeEventLogMethods.Check(NativeEventLogMethods.Add(_native, eventUuid, increment));
            if (accepted)
            {
                Debug.Log($"[XRLumina.EventLog] 이벤트 접수: UUID={eventUuid}, 증가량={increment}");
            }
            else
            {
                Debug.LogWarning($"[XRLumina.EventLog] 이벤트 접수 실패: UUID={eventUuid}, 증가량={increment}, 오류={LastError}");
            }
            return accepted;
        }

        /// <summary>현재 증가량의 전송을 Core에 예약한다.</summary>
        public bool Flush()
        {
            VerifyAccess();
            return NativeEventLogMethods.Check(NativeEventLogMethods.Flush(_native));
        }

        /// <summary>Core의 진행 중 요청과 작업 스레드를 종료한다.</summary>
        public void Dispose()
        {
            if (_native == IntPtr.Zero)
            {
                return;
            }
            VerifyAccess();
            NativeEventLogMethods.Destroy(_native);
            _native = IntPtr.Zero;
        }
    }
}
