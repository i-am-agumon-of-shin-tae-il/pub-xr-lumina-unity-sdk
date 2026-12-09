using UnityEngine;

namespace XRLumina.Unity.Configuration
{
    [CreateAssetMenu(fileName = "XRLuminaMirroringSettings", menuName = "XRLumina/Mirroring Settings")]
    public sealed class XRLuminaMirroringSettings : ScriptableObject
    {
        [SerializeField] private bool streamEnabled = true;
        [SerializeField, Min(1)] private int width = 640;
        [SerializeField, Min(1)] private int height = 480;
        [SerializeField, Min(1)] private int framesPerSecond = 20;
        [SerializeField, Range(1, 100)] private int jpegQuality = 50;

        public bool StreamEnabled => streamEnabled;
        public int Width => width;
        public int Height => height;
        public int FramesPerSecond => framesPerSecond;
        public int JpegQuality => jpegQuality;
    }
}
