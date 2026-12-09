using System;

using UnityEngine;

namespace XRLumina.Unity.Configuration
{
    [CreateAssetMenu(fileName = "XRLuminaEventLogSettings", menuName = "XRLumina/Event Log Settings")]
    public sealed class XRLuminaEventLogSettings : ScriptableObject
    {
        [SerializeField] private bool enabled = true;
        [SerializeField] private string projectAppAuthKey = "";
        [SerializeField] private string serverUrl = "https://dev-was.xrlumina.com";

        [Header("고급 설정")]
        [SerializeField, Min(1)] private int batchIntervalMs = 1000;
        [SerializeField, Min(1)] private int requestTimeoutMs = 10000;
        [SerializeField, Range(1, 1024)] private int maxPendingBatches = 64;

        public bool Enabled => enabled;
        public string ProjectAppAuthKey => projectAppAuthKey?.Trim() ?? "";
        public string ServerUrl => serverUrl?.Trim() ?? "";
        public int BatchIntervalMs => batchIntervalMs;
        public int RequestTimeoutMs => requestTimeoutMs;
        public int MaxPendingBatches => maxPendingBatches;

        /// <summary>
        /// 이벤트 로그에 필요한 인증키와 전송 설정을 확인한다.
        /// </summary>
        public bool TryValidate(out string error)
        {
            error = null;
            if (!enabled)
            {
                return true;
            }
            if (string.IsNullOrWhiteSpace(projectAppAuthKey))
            {
                error = "Event Log Settings의 Project App Auth Key에 프로젝트앱 인증키를 입력해 주세요.";
            }
            else if (!Uri.TryCreate(ServerUrl, UriKind.Absolute, out var address) ||
                string.IsNullOrEmpty(address.Host) || !string.IsNullOrEmpty(address.UserInfo) ||
                ServerUrl.IndexOfAny(new[] { '\r', '\n', '?', '#' }) >= 0 ||
                (address.Scheme != Uri.UriSchemeHttps &&
                    !(address.Scheme == Uri.UriSchemeHttp &&
                        (string.Equals(address.Host, "localhost", StringComparison.OrdinalIgnoreCase) ||
                            address.Host == "127.0.0.1" || address.Host == "[::1]"))))
            {
                error = "Event Log Settings의 Server Url에 HTTPS 주소 또는 같은 기기의 로컬 HTTP 주소(localhost, 127.0.0.1, [::1])를 입력해 주세요.";
            }
            else if (batchIntervalMs < 1 || requestTimeoutMs < 1 || maxPendingBatches < 1 || maxPendingBatches > 1024)
            {
                error = "Event Log Settings의 전송 주기와 요청 제한 시간은 1 이상, 대기 배치 수는 1~1024로 지정해 주세요.";
            }
            return error == null;
        }
    }
}
