using UnityEngine;

namespace XRLumina.Unity.Configuration
{
    [CreateAssetMenu(fileName = "XRLuminaEyeTrackingSettings", menuName = "XRLumina/Eye Tracking Settings")]
    public sealed class XRLuminaEyeTrackingSettings : ScriptableObject
    {
        [SerializeField] private XRLuminaCaptureSettings captureSettings;
        [SerializeField] private LayerMask gazeLayerMask = ~0;
        [SerializeField, Min(0f)] private float maxDistance = 100f;
        [SerializeField, Min(1)] private int framesPerSecond = 5;
        [SerializeField, Min(1)] private int panoramaWidth = 2048;
        [SerializeField, Min(1)] private int panoramaHeight = 1024;
        [SerializeField, Min(1)] private int panoramaCubemapSize = 512;

        public LayerMask GazeLayerMask => gazeLayerMask;
        public float MaxDistance => maxDistance;
        public XRLuminaCaptureSettings CaptureSettings => captureSettings;
        public int FramesPerSecond => framesPerSecond;
        public int PanoramaWidth => panoramaWidth;
        public int PanoramaHeight => panoramaHeight;
        public int PanoramaCubemapSize => panoramaCubemapSize;
    }
}
