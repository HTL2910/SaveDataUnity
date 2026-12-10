using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Build file .aab cho Google Play từ dòng lệnh (batchmode).
//
// Biến môi trường:
//   MF_KEYSTORE_PATH  đường dẫn upload keystore (mặc định ~/Keystores/matchfruits-upload.jks)
//   MF_KEY_ALIAS      alias của key (mặc định "upload")
//   MF_KEYSTORE_PASS  mật khẩu keystore
//   MF_KEY_PASS       mật khẩu key (bỏ trống thì dùng MF_KEYSTORE_PASS)
//   MF_DEBUG_BUILD=1  build thử, ký bằng debug key của Unity (KHÔNG upload được lên Play)
public static class BuildAAB
{
    private static readonly string[] Scenes =
    {
        "Assets/Scenes/Menu.unity",
        "Assets/Scenes/Splash.unity",
        "Assets/Scenes/Main.unity",
        "Assets/Scenes/Shop.unity",
    };

    public static void Build()
    {
        try
        {
            bool debugBuild = Environment.GetEnvironmentVariable("MF_DEBUG_BUILD") == "1";
            EditorUserBuildSettings.buildAppBundle = true;

            if (debugBuild)
            {
                PlayerSettings.Android.useCustomKeystore = false;
            }
            else
            {
                string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                string keystorePath = Env("MF_KEYSTORE_PATH", Path.Combine(home, "Keystores", "matchfruits-upload.jks"));
                string storePass = Environment.GetEnvironmentVariable("MF_KEYSTORE_PASS");
                string keyPass = Env("MF_KEY_PASS", storePass);

                if (!File.Exists(keystorePath))
                {
                    Fail("Không tìm thấy keystore: " + keystorePath);
                    return;
                }
                if (string.IsNullOrEmpty(storePass))
                {
                    Fail("Thiếu biến môi trường MF_KEYSTORE_PASS");
                    return;
                }

                PlayerSettings.Android.useCustomKeystore = true;
                PlayerSettings.Android.keystoreName = keystorePath;
                PlayerSettings.Android.keystorePass = storePass;
                PlayerSettings.Android.keyaliasName = Env("MF_KEY_ALIAS", "upload");
                PlayerSettings.Android.keyaliasPass = keyPass;
            }

            string suffix = debugBuild ? "-debug-signed" : "";
            string output = Path.Combine("Builds", string.Format("MatchFruits-v{0}-code{1}{2}.aab",
                PlayerSettings.bundleVersion, PlayerSettings.Android.bundleVersionCode, suffix));
            Directory.CreateDirectory("Builds");

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = Scenes,
                locationPathName = output,
                target = BuildTarget.Android,
                options = BuildOptions.None,
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                Fail("Build thất bại: " + report.summary.result + ", " + report.summary.totalErrors + " lỗi");
                return;
            }

            Debug.Log("BUILD OK: " + Path.GetFullPath(output) + " (" + report.summary.totalSize / (1024 * 1024) + " MB)");
            EditorApplication.Exit(0);
        }
        catch (Exception e)
        {
            Fail(e.ToString());
        }
    }

    private static string Env(string name, string fallback)
    {
        string value = Environment.GetEnvironmentVariable(name);
        return string.IsNullOrEmpty(value) ? fallback : value;
    }

    private static void Fail(string message)
    {
        Debug.LogError("BUILD FAILED: " + message);
        EditorApplication.Exit(1);
    }
}
