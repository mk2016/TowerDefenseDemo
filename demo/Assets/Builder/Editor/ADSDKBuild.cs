using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace USDK.Unity.Editor
{
    internal static class ADSDKBuild
    {
        private const string VERSION_FILE_PATH = "IGGSDK-Unity-Demo-2019/Assets/ADSDK/Resources/ADSDkVersion.txt";
        private const string ADSDK_PATH = "Assets/ADSDK/";
        
        private const string APPSFLYER_SDK_PATH = "Assets/AppsFlyer/";
        
        private const string FACEBOOK_SDK_PATH = "Assets/FacebookSDK/";
        
        private const string FIREBASE_SDK_EDITOR_DEFAULT_RESOURCES_PATH = "Assets/Editor Default Resources/";
        private const string FIREBASE_SDK_PATH = "Assets/Firebase/";
        private const string FIREBASE_SDK_PARSE_PATH = "Assets/Parse/";
        private const string FIREBASE_SDK_PLUGINS_PATH = "Assets/Plugins/Android/Firebase/";
        
        private static bool IsJenkins()
        {
            var args = System.Environment.GetCommandLineArgs();
            foreach (var oneArg in args)
            {
                if (!string.IsNullOrEmpty(oneArg))
                {
                    if (oneArg.ToLower().Equals("-jenkins"))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Exporting the *.unityPackage for Asset store
        /// </summary>
        /// <returns></returns>
        public static void ExportPackage()
        {
            var args = System.Environment.GetCommandLineArgs();
            foreach (var arg in args)
            {
                System.Console.WriteLine("arg:" + arg);
            }
            Debug.Log("Exporting Facebook Unity Package...");

            var projectRoot = Directory.GetParent(Directory.GetCurrentDirectory());

            var versionFilePath = Path.Combine(projectRoot.FullName, VERSION_FILE_PATH);
            Debug.Log($"versionFilePath:{versionFilePath}");
            if (File.Exists(versionFilePath))
            {
                Debug.Log($"versionFilePath Exists");
                File.Delete(versionFilePath);
            }

            var fileStream = File.Create(versionFilePath);
            fileStream.Close();
            
            var productionVersion = new ProductionVersion(args[11], args[12]);
            var version = productionVersion.GenerateVersion();
            
            File.WriteAllText(versionFilePath, version);
            
            var outputSubDir = "compilerOutput";
            if (IsJenkins())
            {
                outputSubDir = "IGGSDK-Unity/shell/compilerOutput";
            }
            
            var outputDirectory = new DirectoryInfo(Path.Combine(projectRoot.FullName, outputSubDir));

            // Create the directory if it doesn't exist
            if (!outputDirectory.Exists)
            {
                outputDirectory.Create();
            }

            string[] adSDKResourcePaths = {ADSDK_PATH};
            ExportPackage("ADSDK", args[11], outputDirectory, adSDKResourcePaths);
            
            var appsflyerSDKResourcePaths = new[] {APPSFLYER_SDK_PATH};
            ExportPackage("AppsflyerSDK", "6.0.7", outputDirectory, appsflyerSDKResourcePaths);
            
            var facebookSDKResourcePaths = new[] {FACEBOOK_SDK_PATH};
            ExportPackage("FacebookSDK", "8.1.0", outputDirectory, facebookSDKResourcePaths);
            
            var firebaseSDKResourcePaths = new[] {FIREBASE_SDK_EDITOR_DEFAULT_RESOURCES_PATH, FIREBASE_SDK_PATH, FIREBASE_SDK_PARSE_PATH, FIREBASE_SDK_PLUGINS_PATH};
            ExportPackage("FirebaseSDK", "6.16.1", outputDirectory, firebaseSDKResourcePaths);

            Debug.Log("Finished exporting!");
        }


        private static void ExportPackage(string packageName, string version, DirectoryInfo outputDirectory, string[] resourcePaths)
        {
            var fullPackageName = string.Format(CultureInfo.InvariantCulture, "{0}-{1}.unitypackage", packageName, version);
            
            var path = Path.Combine(outputDirectory.FullName, fullPackageName);
            Debug.Log($"{packageName} path:{path}");
            if (resourcePaths != null && resourcePaths.Length > 0)
            {
                var files = new List<string>();
                foreach (var resourcePath in resourcePaths)
                {
                    var resourceFiles = Directory.GetFiles(resourcePath, "*.*", SearchOption.AllDirectories);
                    if (resourceFiles.Length > 0)
                    {
                        files.AddRange(resourceFiles); 
                    }
                }

                if (files.Count > 0)
                {
                    AssetDatabase.ExportPackage(files.ToArray(), path, ExportPackageOptions.IncludeDependencies | ExportPackageOptions.Recurse);
                }
            }
        }
    }
}
