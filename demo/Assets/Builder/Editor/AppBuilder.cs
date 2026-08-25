using System.IO;
using Diting.Integration;
using JetBrains.Annotations;
using UnityEditor;
using UnityEngine;
using USDK.Unity.Editor;

public static class AppBuilder
{
    private static readonly string[] SCENES =
    {
        "Assets/Scenes/PrepareScene.unity","Assets/Scenes/GameScene.unity"
    };

    private const string UNSET_VALUE = "Unset";

    private static bool isDebugBuild;
    private static BuildTarget buildTarget = BuildTarget.Android;
    private static string apkVersion = UNSET_VALUE;
    private static string outputDir = UNSET_VALUE;
    private static string buildChannel = "default";
    private static bool noWriteVersion = false;
    // private static int channelIndex = 0;

    private const string VERSION_FILE_PATH = "GPCSDKDemo/Packages/com.gpc.sdk.base/GPC/GPC.Base/Resources/GPCSDK/Version/GPCSDKVersion.txt";
    // private const string VERSION_FILE_PATH = "GPCSDKDemo/Assets/GPC/GPC.Base/Resources/GPCSDKVersion.txt";

    private const string XCODE_PROJECT_NAME = "XCodeProject";
    // private const string WINDOWS_EXE_NAME = "WindowsOutput";
    private const string DEFAULT_OUTPUT = "../compilerOutput";
    
    /// <summary>
    /// 打包前准备（环境配置）
    /// </summary>
    [UsedImplicitly]
    public static void PreBuild()
    {
        Debug.Log("PreBuild");
        UpdateBuildFlag();
    }
    
    private static void UpdateBuildFlag()
    {
        var args = System.Environment.GetCommandLineArgs();
        foreach(var oneArg in args)
        {
            if (!string.IsNullOrEmpty(oneArg))
            {
                if (oneArg.ToLower().Contains("-debug"))
                {
                    Debug.Log("\"-debug\" is detected, switch to debug build.");
                    isDebugBuild = true;
                    return;
                }

                if (oneArg.ToLower().Contains("-release"))
                {
                    Debug.Log("\"-release\" is detected, switch to release build.");
                    isDebugBuild = false;
                    return;
                }
            }
        }
        Debug.Log($"neither \"-debug\" nor \"-release\" is detected, current is to {(isDebugBuild ? "debug" : "release")} build.");
    }
 
    
    /// <summary>
    /// 构建 apk | 导出 xcode
    /// </summary>
    [UsedImplicitly]
    public static void Build()
    {
        Debug.Log("Build start");
        AnalysisArgs();

        DTBuildingConfig.AndroidDebuggable = DTAndroidDebuggableType.Enable;
        
        var projectRoot = Directory.GetParent(Directory.GetCurrentDirectory());
        if (projectRoot == null)
        {
            Debug.Log(" projectRoot is null");
            return;
        }
       
        //=======修改版本号
        if (!noWriteVersion)
        {
            var versionFilePath = Path.Combine(projectRoot.FullName, VERSION_FILE_PATH);
            Debug.Log($"versionFilePath : {versionFilePath}");
            if (File.Exists(versionFilePath))
            {
                Debug.Log($"versionFilePath Exists");
                File.Delete(versionFilePath);
            }

            var fileStream = File.Create(versionFilePath);
            fileStream.Close();    
            
            var versionInfo = apkVersion.Split("+".ToCharArray());
            var versionName = versionInfo[0].Replace("v", "");
            var buildId = versionInfo[1];
            
            var productionVersion = new ProductionVersion(versionName, buildId);
            var version = productionVersion.GenerateVersion();
            
            Debug.Log($"write version : {version}");
            File.WriteAllText(versionFilePath, version);
        }
        
        //设置输出路径
        if (string.Equals(UNSET_VALUE, outputDir))
        {
            outputDir = DEFAULT_OUTPUT;
        }
        
        var buildOption = BuildOptions.None;
        if (isDebugBuild)
        {
            buildOption |= BuildOptions.Development;
            buildOption |= BuildOptions.AllowDebugging;
            buildOption |= BuildOptions.ConnectWithProfiler;
        }
        
        // EditorUserBuildSettings.SwitchActiveBuildTarget(BuildPipeline.GetBuildTargetGroup(buildTarget), buildTarget);
        string destPath;
        switch (buildTarget)
        {
            case BuildTarget.iOS:
                BuildPipeline.BuildPlayer(SCENES, XCODE_PROJECT_NAME, buildTarget, buildOption);
                return;
            case BuildTarget.Android:
            {
                // destPath = $"{outputDir}/USDKDemo_for_Android_{apkVersion}_{System.DateTime.Now:yyyyMMddHHmmss}.apk";
                destPath = $"{outputDir}/USDKDemo_for_Android_{apkVersion}_{buildChannel}.apk";
                Debug.Log($"destPath : {destPath}");
                BuildPipeline.BuildPlayer(SCENES, destPath, buildTarget, buildOption);
                return;
            }
            case BuildTarget.StandaloneWindows64:
            case BuildTarget.StandaloneWindows:
                // destPath = $"{outputDir}/USDKDemo_for_Windows_{apkVersion}_{System.DateTime.Now:yyyyMMddHHmmss}/USDKDemo_for_Windows_{apkVersion}.exe";
                destPath = $"{outputDir}/USDKDemo_for_Windows_{apkVersion}.exe";
                BuildPipeline.BuildPlayer(SCENES, destPath, buildTarget, buildOption);
                return;
            default:
                Debug.LogError($"buildTarget not support : {buildTarget}");
                break;
        }
    }
    
    /// <summary>
    /// 解析参数
    /// </summary>
    private static void AnalysisArgs()
    {
        var args = System.Environment.GetCommandLineArgs();
        for (var i = 0; i < args.Length; i++)
        {
            if (!string.IsNullOrEmpty(args[i]))
            {
                var oneArg = args[i];
                Debug.Log($" ---- oneArg : {oneArg}");
                if (oneArg.ToLower().Equals("-apkversion") && args.Length > i+1)
                {
                    apkVersion = args[i + 1];
                    Debug.Log($"-apkVersion : {apkVersion}");
                    i++;
                }
                else if (oneArg.Equals("-channel") && args.Length > i + 1)
                {
                    buildChannel = args[i + 1];
                    Debug.Log($"-channel : {buildChannel}");
                    i++;
                }
                else if (oneArg.Equals("-output") && args.Length > i+1 )
                {
                    outputDir = args[i + 1];
                    Debug.Log($"-output : {outputDir}");
                    i++;
                }
                else if (oneArg.Equals("-noWriteVersion"))
                {
                    var param = args[i + 1];
                    noWriteVersion = param.ToLower().Equals("true");
                    Debug.Log($"-noWriteVersion : {noWriteVersion}");
                    i++;
                }
                else if (oneArg.ToLower().Equals("-android"))
                {
                    buildTarget = BuildTarget.Android;
                    Debug.Log("\"-android\" is detected, switch build target to android.");
                }
                else if (oneArg.ToLower().Equals("-iphone"))
                {
                    buildTarget = BuildTarget.iOS;
                    Debug.Log("\"-iphone\" is detected, switch build target to iphone.");
                } 
                else if (oneArg.ToLower().Equals("-ios"))
                {
                    buildTarget = BuildTarget.iOS;
                    Debug.Log("\"-ios\" is detected, switch build target to iphone.");
                }
                else if (oneArg.ToLower().Equals("-windows"))
                {
                    Debug.Log("\"-windows\" is detected, switch build target to windows.");
                    buildTarget = BuildTarget.StandaloneWindows64;
                }
                // else if (oneArg.Equals("-ditingChannel") && args.Length > i+1)
                // {
                //     channelIndex = int.Parse(args[i + 1]);
                //     Debug.Log($" -ditingChannel : {channelIndex}");
                //     i++;
                // }
            }
        }
    }
}
