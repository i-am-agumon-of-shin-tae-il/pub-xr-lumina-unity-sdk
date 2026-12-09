using System;

using UnityEngine;

using XRLumina.Core.API;
using XRLumina.Unity.Configuration;

namespace XRLumina.Unity.Components.Features
{
    public sealed class XRLuminaEventLogController : MonoBehaviour
    {
        [SerializeField] private XRLuminaEventLogSettings settings;
        private XRLuminaEventLogClient _client;

        public bool LogEnabled => isActiveAndEnabled && settings != null && settings.Enabled;
        public bool IsReady => _client?.IsReady ?? false;

        /// <summary>
        /// 연결한 설정으로 데스크톱 연결과 독립적인 이벤트 수집을 시작한다.
        /// </summary>
        private void OnEnable()
        {
            if (settings == null)
            {
                Debug.LogError("[XRLumina.EventLog] Event Log 컨트롤러의 Settings에 설정 어셋을 연결해 주세요.", this);
                return;
            }
            if (!settings.Enabled)
            {
                return;
            }
            if (!settings.TryValidate(out var error))
            {
                Debug.LogError($"[XRLumina.EventLog] {error}", settings);
                return;
            }
            try
            {
                _client = new XRLuminaEventLogClient(settings);
            }
            catch (Exception exception)
            {
                Debug.LogError($"[XRLumina.EventLog] 초기화 실패: {exception.Message}", this);
            }
        }

        /// <summary>
        /// 등록된 이벤트 UUID의 증가량을 Core의 전송 대기열에 전달한다.
        /// </summary>
        public bool EventLog(string eventUuid, long increment = 1)
        {
            if (!Guid.TryParseExact(eventUuid?.Trim(), "D", out _))
            {
                Debug.LogWarning("[XRLumina.EventLog] 이벤트 UUID를 확인해 주세요. 샘플에서는 타깃의 Event Log Uuid에 입력합니다.", this);
                return false;
            }
            if (increment < 1 || increment > 1_000_000_000_000L)
            {
                Debug.LogWarning("[XRLumina.EventLog] 증가량은 1~1000000000000이어야 합니다.", this);
                return false;
            }
            if (!LogEnabled || _client == null)
            {
                Debug.LogWarning("[XRLumina.EventLog] Settings의 Enabled, 인증키와 서버 주소를 확인해 주세요.", this);
                return false;
            }
            return _client.EventLog(eventUuid.Trim(), increment);
        }

        /// <summary>
        /// 백그라운드 전환 전에 현재 증가량의 전송을 시작한다.
        /// </summary>
        private void OnApplicationPause(bool paused)
        {
            if (paused)
            {
                _client?.Flush();
            }
        }

        /// <summary>
        /// 컴포넌트를 비활성화하거나 제거할 때 이벤트 수집 자원을 해제한다.
        /// </summary>
        private void OnDisable()
        {
            _client?.Dispose();
            _client = null;
        }
    }
}
