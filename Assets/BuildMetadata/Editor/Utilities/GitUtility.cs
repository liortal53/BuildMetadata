using System;
using System.Diagnostics;
using System.IO;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace BuildMetadata.Editor
{
    internal static class GitUtility
    {
        internal static string RunCommand(string args)
        {
            try {
                var projectRoot = Directory.GetParent(Application.dataPath)?.FullName;
                if (string.IsNullOrEmpty(projectRoot)) {
                    return string.Empty;
                }

                var startInfo = new ProcessStartInfo
                {
                    FileName = "git",
                    Arguments = args,
                    WorkingDirectory = projectRoot,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                };

                using (var process = Process.Start(startInfo)) {
                    if (process == null) {
                        return string.Empty;
                    }
                    var output = process.StandardOutput.ReadToEnd().Trim();
                    process.WaitForExit();
                    return process.ExitCode == 0 ? output : string.Empty;
                }
            }
            catch (Exception e) {
                Debug.LogWarning($"[BuildMetadata] Git command failed: {e.Message}");
                return string.Empty;
            }
        }
    }
}
