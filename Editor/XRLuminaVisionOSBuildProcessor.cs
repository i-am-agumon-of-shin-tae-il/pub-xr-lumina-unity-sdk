using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.iOS.Xcode;

namespace XRLumina.Editor
{
    internal sealed class XRLuminaVisionOSBuildProcessor : IPostprocessBuildWithReport
    {
        private const string LocalNetworkUsageKey = "NSLocalNetworkUsageDescription";

        /// <summary>
        /// Apple visionOS XR 플러그인의 Info.plist 후처리 뒤에 실행한다.
        /// </summary>
        public int callbackOrder => 10000;

        /// <summary>
        /// visionOS 앱에 로컬 네트워크 접근 목적의 기본 설명을 추가한다.
        /// </summary>
        public void OnPostprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.VisionOS)
            {
                return;
            }

            var plistPath = Path.Combine(report.summary.outputPath, "Info.plist");
            var plist = new PlistDocument();
            plist.ReadFromString(File.ReadAllText(plistPath));

            if (plist.root.values.ContainsKey(LocalNetworkUsageKey))
            {
                return;
            }

            plist.root.SetString(LocalNetworkUsageKey,
                "Connects to the XRLumina desktop app for test sessions and screen mirroring.");

            var temporaryPath = $"{plistPath}.{Guid.NewGuid():N}.tmp";
            try
            {
                plist.WriteToFile(temporaryPath);
                File.Replace(temporaryPath, plistPath, null);
            }
            finally
            {
                File.Delete(temporaryPath);
            }
        }
    }
}
