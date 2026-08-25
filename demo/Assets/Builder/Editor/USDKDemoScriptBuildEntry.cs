using JetBrains.Annotations;
using USDK.Unity.Editor;

/// <summary>
/// 脚本构建， 使用到 CS 脚本的入口
/// </summary>
public static class USDKDemoScriptBuildEntry
{
    /// <summary>
    /// 导出 .unitypackage
    /// </summary>
    [UsedImplicitly]
    public static void ExportUnityPackage()
    {
        USDKExportPackage.Build();
    }
        
    [UsedImplicitly]
    public static void ExportADSDKUnityPackage()
    {
        ADSDKBuild.ExportPackage();
    }
}
