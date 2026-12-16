using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using MirraGames.SDK.Common;

namespace MirraGames.SDK.Editor
{
    public class YouTubePlayablesBuildProcessor : IPreprocessBuildWithReport, IPostprocessBuildWithReport
    {
        public int callbackOrder => -1000;

        // DreamsTemplate serves every portal; this template variable switches it to YouTube Playables mode.
        private const string YouTubeTemplateVariable = "YOUTUBE_PLAYABLES";

        private static readonly WebGLTemplateVariable youTubeVariable = new WebGLTemplateVariable(YouTubeTemplateVariable);

        // The compression format before a YouTube build disabled it, restored once that build ends.
        private static bool isCompressionFormatSet;
        private static WebGLCompressionFormat previousCompressionFormat;

        private bool IsYouTubeBuild()
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL) return false;
            PreferencesEditor preferencesEditor = PreferencesEditor.CreateEditor();
            string activeConfigName = preferencesEditor.GetBuildConfigurationName();
            bool isYouTubeConfig = activeConfigName == "YouTubePlayables" ||
                                  activeConfigName == "YouTubePlayablesConfiguration" ||
                                  activeConfigName.Contains("YouTubePlayables");

            return isYouTubeConfig;
        }

        public void OnPreprocessBuild(BuildReport report)
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL) return;
            bool isYouTubeBuild = IsYouTubeBuild();
            ApplyYouTubeTemplateVariable(isYouTubeBuild);
            if (!isYouTubeBuild) return;
            Debug.Log("<color=cyan>[YouTubePlayables] PRE-BUILD: Template found. Disabling compression...</color>");
            if (!isCompressionFormatSet) previousCompressionFormat = PlayerSettings.WebGL.compressionFormat;
            isCompressionFormatSet = true;
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            // A failed build may skip the post-build callback; the editor restores the format once the build is over.
            EditorApplication.delayCall += RestoreCompressionFormat;
        }

        public void OnPostprocessBuild(BuildReport report)
        {
            Debug.Log($"<color=yellow>[YouTubePlayables] POST-BUILD triggered. Result: {report.summary.result}</color>");
            youTubeVariable.Restore();
            RestoreCompressionFormat();

            if (report.summary.result == BuildResult.Failed || report.summary.result == BuildResult.Cancelled)
            {
                Debug.Log($"<color=red>[YouTubePlayables] Build failed or cancelled. Skipping packaging.</color>");
                return;
            }

            if (!IsYouTubeBuild())
            {
                Debug.Log("<color=gray>[YouTubePlayables] This is not a YouTube build. Skipping.</color>");
                return;
            }

            Debug.Log("<color=green>[YouTubePlayables] Starting to package .data and .wasm into ZIP...</color>");
            ProcessBuildFolder(report.summary.outputPath);
        }

        // In a template that declares YOUTUBE_PLAYABLES (DreamsTemplate) the build configuration alone decides the mode: true
        // for the YouTube Playables configuration, false for every other build, whatever Player Settings hold.
        private static void ApplyYouTubeTemplateVariable(bool isYouTubeBuild)
        {
            if (!youTubeVariable.IsDeclared()) return;
            if (!youTubeVariable.Register())
            {
                Debug.LogWarning($"[YouTubePlayables] This editor has no PlayerSettings.templateCustomKeys. Set {YouTubeTemplateVariable} to {(isYouTubeBuild ? "true" : "false")} in Player Settings.");
                return;
            }
            string value = isYouTubeBuild ? "true" : "false";
            youTubeVariable.SetForBuild(value);
            Debug.Log($"<color=cyan>[YouTubePlayables] PRE-BUILD: {YouTubeTemplateVariable} set to {value} for this build.</color>");
        }

        private static void RestoreCompressionFormat()
        {
            if (!isCompressionFormatSet) return;
            isCompressionFormatSet = false;
            PlayerSettings.WebGL.compressionFormat = previousCompressionFormat;
        }

        public static void ProcessBuildFolder(string buildFolderPath)
        {
            string webBuildFolder = Path.Combine(buildFolderPath, "Build");

            if (!Directory.Exists(webBuildFolder))
            {
                if (Directory.Exists(Path.Combine(buildFolderPath, "TemplateData")))
                    webBuildFolder = buildFolderPath;
                else
                {
                    Debug.LogError($"[YouTubePlayables] Build folder not found at path: {buildFolderPath}");
                    return;
                }
            }

            var filesToZip = Directory.GetFiles(webBuildFolder, "*.data")
                                      .Concat(Directory.GetFiles(webBuildFolder, "*.wasm"))
                                      .Concat(ListedDataFiles(buildFolderPath))
                                      .Select(Path.GetFullPath)
                                      .Distinct()
                                      .ToList();

            int zippedCount = 0;
            foreach (var filePath in filesToZip)
            {
                string fileName = Path.GetFileName(filePath);
                string zipFilePath = filePath + ".zip";

                if (File.Exists(zipFilePath)) File.Delete(zipFilePath);

                using (ZipArchive archive = ZipFile.Open(zipFilePath, ZipArchiveMode.Create))
                {
                    archive.CreateEntryFromFile(filePath, fileName, System.IO.Compression.CompressionLevel.Optimal);
                }

                File.Delete(filePath);
                zippedCount++;
                Debug.Log($"<color=white>[YouTubePlayables] Packaged: <b>{fileName}</b> -> <b>{Path.GetFileName(zipFilePath)}</b></color>");
            }

            if (zippedCount > 0)
                Debug.Log($"<color=green>[YouTubePlayables] SUCCESS: Packaged {zippedCount} files. Originals deleted.</color>");
            else
                Debug.LogWarning("[YouTubePlayables] WARNING: No .data or .wasm files found to package!");
        }

        // Unity 6.6 progressive asset loading has no single .data file: index.html lists every data file, relative to the
        // build root, in primaryDataUrls and secondaryDataUrls, and the template downloads each one as <path>.zip.
        private static IEnumerable<string> ListedDataFiles(string buildFolderPath)
        {
            string indexPath = Path.Combine(buildFolderPath, "index.html");
            if (!File.Exists(indexPath)) yield break;
            string html = File.ReadAllText(indexPath);
            foreach (Match list in Regex.Matches(html, @"(?:primary|secondary)DataUrls:\s*(\[[^\]]*\])"))
            {
                foreach (Match item in Regex.Matches(list.Groups[1].Value, "\"((?:[^\"\\\\]|\\\\.)*)\""))
                {
                    string relativePath = Regex.Unescape(item.Groups[1].Value).Replace('/', Path.DirectorySeparatorChar);
                    string filePath = Path.Combine(buildFolderPath, relativePath);
                    if (File.Exists(filePath)) yield return filePath;
                }
            }
        }
    }
}
