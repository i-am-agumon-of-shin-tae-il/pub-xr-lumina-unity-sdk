using UnityEngine;
using UnityEngine.Serialization;

namespace XRLumina.Unity.Configuration
{
    [CreateAssetMenu(fileName = "XRLuminaClientOptions", menuName = "XRLumina/Client Options")]
    public sealed class XRLuminaClientOptionsAsset : ScriptableObject
    {
        [Header("기본 설정")]
        [SerializeField] private bool desktopEnabled = true;

        [Header("고급 설정")]
        [SerializeField, FormerlySerializedAs("Host")] private string host = "";
        [SerializeField, FormerlySerializedAs("Port")] private int port = 9999;
        [SerializeField, FormerlySerializedAs("DiscoveryPort")] private int discoveryPort = 9998;
        [SerializeField, Min(1), FormerlySerializedAs("RetryDelayMs")] private int retryDelayMs = 1500;
        [SerializeField, FormerlySerializedAs("UsbEnabled")] private bool usbEnabled = true;
        [SerializeField, FormerlySerializedAs("UsbPort")] private int usbPort = 10000;

        public string ClientId { get; set; }
        public string Model { get; set; } = "";
        public string Name { get; set; } = "";
        public bool DesktopEnabled => desktopEnabled;
        public string Host => host;
        public int Port => port;
        public int DiscoveryPort => discoveryPort;
        public int RetryDelayMs => retryDelayMs;
        public bool UsbEnabled => usbEnabled;
        public int UsbPort => usbPort;

        /// <summary>
        /// 데스크톱 평가를 사용할 때 필요한 연결 설정을 확인한다.
        /// </summary>
        public bool TryValidateDesktop(out string error)
        {
            error = null;
            if (!desktopEnabled)
            {
                return true;
            }
            if (port < 1 || port > 65535 || discoveryPort < 1 || discoveryPort > 65535 ||
                (usbEnabled && (usbPort < 1 || usbPort > 65535)))
            {
                error = "Client Options의 Port, Discovery Port, 사용할 Usb Port는 1~65535로 지정해 주세요.";
            }
            else if (retryDelayMs < 1)
            {
                error = "Client Options의 Retry Delay Ms는 1 이상으로 지정해 주세요.";
            }
            return error == null;
        }
    }
}
