using System;
using System.Runtime.InteropServices;

namespace XRLumina.Core.Interop
{
    /// <summary>
    /// 평가 통신 ABI와 독립적인 이벤트 수집 C ABI 선언
    /// </summary>
    internal static class NativeEventLogMethods
    {
#if (UNITY_IOS || UNITY_VISIONOS) && !UNITY_EDITOR
        private const string Library = "__Internal";
#elif UNITY_ANDROID && !UNITY_EDITOR
        private const string Library = "xrlumina_core_android_arm64";
#elif UNITY_EDITOR_OSX || UNITY_STANDALONE_OSX
        private const string Library = "xrlumina_core_osx_universal";
#elif UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN
        private const string Library = "xrlumina_core_windows_x64";
#else
        private const string Library = "xrlumina_core";
#endif
        [StructLayout(LayoutKind.Sequential)]
        internal struct Options
        {
            [MarshalAs(UnmanagedType.LPUTF8Str)] internal string ServerUrl;
            [MarshalAs(UnmanagedType.LPUTF8Str)] internal string AppKey;
            internal uint BatchIntervalMs;
            internal uint RequestTimeoutMs;
            internal UIntPtr MaxPendingBatches;
        }
        [StructLayout(LayoutKind.Sequential)]
        internal struct Notice
        {
            internal uint Type;
            internal ulong RequestId;
            internal UIntPtr ItemCount;
            internal int HttpStatus;
            internal IntPtr Body, Error;
        }
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        internal delegate void Callback(ref Notice notice, IntPtr user);
        /// <summary>네이티브 오류를 예외로 변환하고 제출 불가 상태를 구분한다.</summary>
        internal static bool Check(int code)
        {
            if (code == 1)
            {
                throw new InvalidOperationException(NativeMethods.Text(LastError()));
            }
            return code == 0;
        }
        /// <summary>수집 핸들 생성</summary>
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "xrl_log_create_with_callback")]
        internal static extern int Create(ref Options options, Callback callback, IntPtr user, out IntPtr client);
        /// <summary>수집 핸들 폐기</summary>
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "xrl_log_destroy")]
        internal static extern void Destroy(IntPtr client);
        /// <summary>UUID별 증가량 전달</summary>
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "xrl_log_add")]
        internal static extern int Add(IntPtr client, [MarshalAs(UnmanagedType.LPUTF8Str)] string uuid, long value);
        /// <summary>즉시 배치 생성</summary>
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "xrl_log_flush")]
        internal static extern int Flush(IntPtr client);
        /// <summary>수집 토큰 인증 여부</summary>
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "xrl_log_ready")]
        internal static extern int Ready(IntPtr client);
        /// <summary>ABI 마지막 오류</summary>
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "xrl_log_last_error")]
        internal static extern IntPtr LastError();
        /// <summary>HTTP 처리 오류</summary>
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "xrl_log_status_error")]
        internal static extern IntPtr StatusError(IntPtr client);
    }
}
