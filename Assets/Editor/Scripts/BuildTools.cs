using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildTools
{
    private const string AndroidIdentifier = "com.agentalabs.vampiresurvivors";
    private const string CompanyName = "Agenta Labs";
    private const string ProductName = "Vampire Survivors Clone";
    private const string VersionName = "1.0.0";
    private const int VersionCode = 2;
    private const string OutputPath = "Builds/Android/vampire-survivors-clone.aab";

    public static void ConfigureAndroid()
    {
        PlayerSettings.companyName = CompanyName;
        PlayerSettings.productName = ProductName;
        PlayerSettings.bundleVersion = VersionName;
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, AndroidIdentifier);
        PlayerSettings.Android.bundleVersionCode = VersionCode;

        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.SetIl2CppCompilerConfiguration(NamedBuildTarget.Android, Il2CppCompilerConfiguration.Release);
        // Minimal is the IL2CPP default; the project file carried Low, which is slated for deprecation.
        PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android, ManagedStrippingLevel.Minimal);
        PlayerSettings.stripEngineCode = true;
        // 64-bit-only: ARMv9 devices no longer execute AArch32 and Play serves per-ABI splits anyway.
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

        // Setters clamp silently to the editor floor; fail loudly if the result drifts.
        PlayerSettings.Android.minSdkVersion = (AndroidSdkVersions)26;
        PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)36;
        if ((int)PlayerSettings.Android.minSdkVersion != 26)
            throw new Exception($"minSdkVersion clamped to {(int)PlayerSettings.Android.minSdkVersion}, expected 26");
        if ((int)PlayerSettings.Android.targetSdkVersion != 36)
            throw new Exception($"targetSdkVersion resolved to {(int)PlayerSettings.Android.targetSdkVersion}, expected 36");

        // android:appCategory="game" exempts the landscape lock from Android 16 large-screen orientation ignoring.
        PlayerSettings.Android.appCategory = "game";
        // Target 36 stops KEYCODE_BACK dispatch unless onBackInvoked support is declared; EscapeToQuit depends on it.
        PlayerSettings.Android.predictiveBackSupport = true;
        // GameActivity would add an androidx.games dependency and move the player loop; keep the classic entry.
        PlayerSettings.Android.applicationEntry = AndroidApplicationEntry.Activity;

        StripMcpToolingFromPlayer();

        AssetDatabase.SaveAssets();
        Debug.Log($"BuildTools.ConfigureAndroid: id={PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android)} " +
                  $"versionCode={PlayerSettings.Android.bundleVersionCode} " +
                  $"minSdk={(int)PlayerSettings.Android.minSdkVersion} targetSdk={(int)PlayerSettings.Android.targetSdkVersion} " +
                  $"arch={PlayerSettings.Android.targetArchitectures} " +
                  $"stripping={PlayerSettings.GetManagedStrippingLevel(NamedBuildTarget.Android)}");
    }

    public static void BuildAndroid()
    {
        ConfigureAndroid();
        ConfigureKeystoreFromEnvironment();

        EditorUserBuildSettings.buildAppBundle = true;
        Directory.CreateDirectory(Path.GetDirectoryName(OutputPath));

        var options = new BuildPlayerOptions
        {
            scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
            locationPathName = OutputPath,
            target = BuildTarget.Android,
            options = BuildOptions.None,
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception($"Android build {report.summary.result}: {report.summary.totalErrors} errors");
        Debug.Log($"BuildTools.BuildAndroid: OK -> {report.summary.outputPath} ({report.summary.totalSize / (1024 * 1024)} MB)");
    }

    private static void StripMcpToolingFromPlayer()
    {
        // com.ivanmurzak.unity.mcp stamps UNITY_MCP_READY into every build target and marks its
        // NuGet DLLs (SignalR client stack) as include-in-build, so its MCP runtime would ship in
        // the AAB. The editor tooling self-heals both on the next domain reload, so stripping here
        // only affects the build being produced.
        PlayerSettings.GetScriptingDefineSymbols(NamedBuildTarget.Android, out string[] defines);
        string[] kept = defines.Where(d => d != "UNITY_MCP_READY").ToArray();
        if (kept.Length != defines.Length)
        {
            PlayerSettings.SetScriptingDefineSymbols(NamedBuildTarget.Android, kept);
            Debug.Log("BuildTools: removed UNITY_MCP_READY from Android defines");
        }

        const string nugetFolder = "Assets/Plugins/NuGet";
        if (!AssetDatabase.IsValidFolder(nugetFolder))
            return;

        int demoted = 0;
        foreach (string guid in AssetDatabase.FindAssets("", new[] { nugetFolder }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!path.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
                continue;
            if (!(AssetImporter.GetAtPath(path) is PluginImporter importer))
                continue;
            if (!importer.GetCompatibleWithAnyPlatform() && importer.GetCompatibleWithEditor())
                continue;

            importer.SetCompatibleWithAnyPlatform(false);
            importer.SetCompatibleWithEditor(true);
            importer.SaveAndReimport();
            demoted++;
        }
        if (demoted > 0)
            Debug.Log($"BuildTools: demoted {demoted} MCP NuGet DLLs to editor-only");
    }

    private static void ConfigureKeystoreFromEnvironment()
    {
        string path = Environment.GetEnvironmentVariable("UNITY_KEYSTORE_PATH");
        string storePass = Environment.GetEnvironmentVariable("UNITY_KEYSTORE_PASS");
        string alias = Environment.GetEnvironmentVariable("UNITY_KEYALIAS_NAME");
        string aliasPass = Environment.GetEnvironmentVariable("UNITY_KEYALIAS_PASS");

        string[] values = { path, storePass, alias, aliasPass };
        int present = values.Count(v => !string.IsNullOrEmpty(v));
        if (present == 4)
        {
            PlayerSettings.Android.useCustomKeystore = true;
            PlayerSettings.Android.keystoreName = path;
            PlayerSettings.Android.keystorePass = storePass;
            PlayerSettings.Android.keyaliasName = alias;
            PlayerSettings.Android.keyaliasPass = aliasPass;
            Debug.Log("BuildTools: release keystore configured from environment");
        }
        else if (present > 0)
        {
            // A partial set must never silently fall back to debug signing.
            throw new Exception("Partial keystore configuration; set all of UNITY_KEYSTORE_PATH, UNITY_KEYSTORE_PASS, UNITY_KEYALIAS_NAME, UNITY_KEYALIAS_PASS");
        }
        else
        {
            PlayerSettings.Android.useCustomKeystore = false;
            Debug.Log("BuildTools: no keystore in environment; using debug signing (not uploadable)");
        }
    }
}
