using System.Runtime.InteropServices;

namespace XRLumina.Core.Models
{
    /// <summary>
    /// 공용 코어에 적용할 미러링 설정
    /// </summary>
    public struct MirroringOptions
    {
        public bool Enabled;
        public int Width;
        public int Height;
        public int FramesPerSecond;
        public int JpegQuality;
    }

    /// <summary>
    /// 코어가 발급한 GPU 캡처 요청
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct MirrorCapture
    {
        public ulong Id;
        public uint Width;
        public uint Height;
    }

    /// <summary>
    /// 원본 픽셀의 바이트 채널 순서
    /// </summary>
    public enum MirrorPixelFormat : uint
    {
        Rgb24 = 0,
        Rgba32 = 1,
        Bgra32 = 2
    }
}
