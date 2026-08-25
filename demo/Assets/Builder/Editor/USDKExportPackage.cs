using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;

namespace USDK.Unity.Editor
{
    public static class USDKExportPackage
    {
        private const string ANDROID_DLL_PATH = "Assets/GPC/GPC.Base/Libs/USDK.Android.dll";
        private const string IOS_DLL_PATH = "Assets/GPC/GPC.Base/Libs/USDK.IOS.dll";
        private const string EDITOR_DLL_PATH = "Assets/GPC/GPC.Base/Libs/USDK.Editor.dll";
        private const string VERSION_FILE_PATH = "GPCSDKDemo/Assets/GPC/GPC.Base/Resources/GPCSDK/Version/GPCSDKVersion.txt";
        
        private static string unityAppVersion = "2019.4";
        private static string buildVersion;
        private static string buildId;
        private static bool isJenkins;

        public static void BuildLocal(string version, string buildId)
        {
            buildVersion = version;
            USDKExportPackage.buildId = buildId;
            Start();
        }
        
        public static void Build()
        {
            AnalysisArgs();
            
            if (string.IsNullOrEmpty(buildVersion) || string.IsNullOrEmpty(buildId))
            {
                Debug.Log($"version or buildId is null : {buildVersion} - {buildId}");
                throw new Exception($"version or buildId is null : {buildVersion} - {buildId}");
            }
            Start();
        }

        private static void Start()
        {
            //校验 PerfKeys
            // VerifyAndroidPerfKeys();
            // VerifyIOSPerfKeys();
            // VerifyEditorPerfKeys();
            
            //创建版本号文件
            CreateVersionFile(buildVersion, buildId);
            PackageUnityPackage(unityAppVersion,buildVersion);
        }

        //创建版本号文件
        private static void CreateVersionFile(string versionName, string buildId) {
            var projectRoot = Directory.GetParent(Directory.GetCurrentDirectory());
            if (projectRoot != null)
            {
                var versionFilePath = Path.Combine(projectRoot.FullName, VERSION_FILE_PATH);
                Debug.Log($"versionFilePath : {versionFilePath}");
                if (!File.Exists(versionFilePath))
                {
                    Debug.LogWarning($"VersionFilePath Not Exists");    
                    return;
                }
                Debug.Log($"versionFilePath Exists & Delete");
                File.Delete(versionFilePath);

                var fileStream = File.Create(versionFilePath);
                fileStream.Close();

                var productionVersion = new ProductionVersion(versionName, buildId);
                var version = productionVersion.GenerateVersion();
            
                File.WriteAllText(versionFilePath, version);
            }
        }
        
        /// <summary>
        /// 生成 unitypackage
        /// </summary>
        private static void PackageUnityPackage(string unityVersion, string versionName)
        {
            var configData = "";
            using (var sr = new StreamReader("./unitypackages-config.json"))
            {    
                string line;
                // 从文件读取并显示行，直到文件的末尾 
                while ((line = sr.ReadLine()) != null)
                {
                    configData += line;
                }
            }

            var jo = (JObject)JsonConvert.DeserializeObject(configData);
            if (jo != null)
            {
                var packagesData = jo["packages"]?.ToString();
                Debug.Log("packagesData : " + packagesData);
            }

            var packagesArray = (JArray)jo["packages"];

            if (packagesArray != null && packagesArray.Count > 0)
            {
                foreach (var package in packagesArray)
                {
                    var name = package["name"]?.ToString();
                    var packageName = package["packageName"]?.ToString();
                    var resourceItemsData = (JArray)package["resourceItems"];
                    JArray exportPackageOptionsData = null;
                    if (package.Value<JArray>("exportPackageOptions") != null)
                    {
                        exportPackageOptionsData = (JArray)package["exportPackageOptions"];
                    }

                    var resourceItems = new List<IResourceItem>();
                    if (resourceItemsData != null && resourceItemsData.Count > 0)
                    {
                        foreach (var itemData in resourceItemsData)
                        {
                            IResourceItem resourceItem;
                            var type = itemData["type"]?.ToString();
                            var path = itemData["path"]?.ToString();
                            if ("1".Equals(type)) {     // 1:文件夹  0:文件
                                resourceItem = new DirResourceItem(path);
                            } else {
                                resourceItem = new FileResourceItem(path);
                            }
                            resourceItems.Add(resourceItem);
                        }
                    }

                    if(resourceItems.Count == 0)
                    {
                        Debug.Log("!!!!!! Error : "+name);
                        return;
                    }

                    Debug.Log($"Exporting Resource Unity Package : {name} ...");
                    var tempVersion = versionName;
                    if (tempVersion.ToLower().StartsWith("v"))
                    {
                        tempVersion = tempVersion.Remove(0, 1);
                    }
                    if (packageName.Contains("{1}")) {
                        packageName = string.Format(CultureInfo.InvariantCulture, packageName, tempVersion, unityVersion);
                    } else {
                        packageName = string.Format(CultureInfo.InvariantCulture, packageName, tempVersion);
                    }
                    
                    var outputSubDir = GetOutputSubDir();
                    if (Directory.Exists(outputSubDir))
                    {
                        Directory.Delete(outputSubDir, true);
                    }
                    ExportResourcePackage(exportPackageOptionsData, packageName, outputSubDir, resourceItems);
                }
            }
        }
        
        /// <summary>
        /// 导出 unitypackage
        /// </summary>
        private static void ExportResourcePackage(JArray exportPackageOptionsData, string packageName, string outputSubDir, List<IResourceItem> resourceItems) {
            Debug.Log($"GetCurrentDirectory path : {Directory.GetCurrentDirectory()}");
            
            var projectRoot = Directory.GetParent(Directory.GetCurrentDirectory());
            if (projectRoot == null) return;
            projectRoot = Directory.GetParent(projectRoot.FullName);
            if (projectRoot == null) return;
            
            var outputDirectory = new DirectoryInfo(Path.Combine(projectRoot.FullName, outputSubDir));

            // Create the directory if it doesn't exist
            if (!outputDirectory.Exists)
            {
                outputDirectory.Create();
            }

            var path = Path.Combine(outputDirectory.FullName, packageName);
            Debug.Log($"ExportResourcePackage path : {path}");
            try
            {
                var files = new List<string>();
                foreach(var item in resourceItems) {
                    var resourcesPathFiles = item.GetFiles();
                    files.AddRange(resourcesPathFiles);
                }
                
                var flags = ExportPackageOptions.Default;
                if (null != exportPackageOptionsData) 
                {
                    foreach (var option in exportPackageOptionsData)
                    {
                        var optionValue = option.Value<int>();
                        switch (optionValue)
                        {
                            case 1:
                                flags |= ExportPackageOptions.Interactive;
                                break;
                            case 2:
                                flags |= ExportPackageOptions.Recurse;
                                break;
                            case 4:
                                flags |= ExportPackageOptions.IncludeDependencies;
                                break;
                            case 8:
                                flags |= ExportPackageOptions.IncludeLibraryAssets;
                                break;
                            default:
                                Debug.LogError("Unknown ExportPackageOptions : "+flags);
                                break;
                        }
                    }
                }

                if (ExportPackageOptions.Default == flags)
                {
                    flags = ExportPackageOptions.Recurse;
                }
                Debug.Log($"ExportPackageOptions : {flags}");
                AssetDatabase.ExportPackage(files.ToArray(), path, flags);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
            Debug.Log($"{packageName} - Finished Resource exporting!");
        }
        
        private static string GetOutputSubDir() {
            var outputSubDir = "compilerOutput";
            if (isJenkins)
            {
                outputSubDir = "IGGSDK-Unity/shell/compilerOutput";
            }
            return outputSubDir;
        }
        
        /// <summary>
        /// 解析参数
        /// </summary>
        private static void AnalysisArgs()
        {
            var args = Environment.GetCommandLineArgs();
            for (var i = 0; i < args.Length; i++)
            {
                if (!string.IsNullOrEmpty(args[i]))
                {
                    var oneArg = args[i];
                    Debug.Log($" ---- oneArg : {oneArg}");

                    if (oneArg.Equals("-unityVersion") && args.Length > i + 1)
                    {
                        unityAppVersion = args[i + 1];
                        i++;
                    }
                    else if (oneArg.Equals("-buildVersion") && args.Length > i + 1)
                    {
                        buildVersion = args[i + 1];
                        i++;
                    }
                    else if (oneArg.Equals("-buildId") && args.Length > i + 1)
                    {
                        buildId = args[i + 1];
                        i++;
                    }
                    else if (oneArg.ToLower().Equals("-jenkins"))
                    {
                        isJenkins = true;
                    }
                }
            }
        }
        
        //=========================================================================================================================
        private static void VerifyAndroidPerfKeys()
        {
            var assembly = Assembly.LoadFile(ANDROID_DLL_PATH);
            VerifyPerfKeys(assembly, "GPC.Core.Constants.PersistentPiecesKeys");
            VerifyPerfKeys(assembly, "GPC.Modules.PersistentPiecesKeys");
        }
        
        // private static void VerifyIOSPerfKeys()
        // {
        //     var assembly = Assembly.LoadFile(IOS_DLL_PATH);
        //     VerifyPerfKeys(assembly, "GPC.Core.Constants.PersistentPiecesKeys");
        //     VerifyPerfKeys(assembly, "GPC.Modules.PersistentPiecesKeys");
        // }
        //
        // private static void VerifyEditorPerfKeys()
        // {
        //     var assembly = Assembly.LoadFile(EDITOR_DLL_PATH);
        //     VerifyPerfKeys(assembly, "GPC.Core.Constants.PersistentPiecesKeys");
        //     VerifyPerfKeys(assembly, "GPC.Modules.PersistentPiecesKeys");
        //     CheckEditorCaseImpl(assembly);
        // }
        
        private static void VerifyPerfKeys(Assembly assembly, string typeFullName)
        {
            var type = assembly.GetType(typeFullName);
            var typeFields = type.GetFields();
            if (IsRepetition(typeFields))
            {
                Debug.Log($"Fields has repetitive word : {typeFullName}");
                throw new Exception($"Fields has repetitive word : {typeFullName}");
            }
        }

        private static bool IsRepetition(IReadOnlyList<FieldInfo> fieldInfos)
        {
            if (fieldInfos == null || fieldInfos.Count == 0)
            {
                return false;
            }

            var len = fieldInfos.Count;
            for (var i = 0; i < len - 1; i++)
            {
                for (var j = i+1; j < len; j++)
                {
                    var left = fieldInfos[i].GetValue(null);
                    var right = fieldInfos[j].GetValue(null);
                    Debug.Log($"left:{left} - right:{right}");
                    if (StringEquals((string) left, (string) right))
                    {
                        return true;
                    }
                }
            }
            return false;
        }
        
        private static bool StringEquals(string txtLeft, string txtRight)
        {
            if (txtLeft != null)
            {
                return txtLeft.Equals(txtRight);
            }
            return txtRight == null;
        }

/*        
        /// <summary>
        /// 检测 Virtualizer 中是否都实现了 Realization 中的用例。
        /// </summary>
        /// <param name="assembly"></param>
        /// <exception cref="RuntimeException"></exception>
        private static void CheckEditorCaseImpl(Assembly assembly)
        {
            var allTypes = assembly.GetTypes();
            foreach (var type in allTypes)
            {
                Debug.Log($"type name:{type.Name}");
                if (type.Name.Contains("Virtualizer"))
                {
                    Debug.Log($"type name : {type.Name} Contains Virtualizer");
                    if (type.FullName != null)
                    {
                        var realizationFullName = type.FullName.Replace("Virtualizer", "Realization");
                        var realizationType = assembly.GetType(realizationFullName);
                        Debug.Log($"realizationType name:{realizationType.Name}");
                        if (IsFinishCaseImpl(realizationType, type))
                        {
                            Debug.Log("code ok."); 
                        }
                        else
                        {
                            throw new RuntimeException("case has changed, you has not done!! please check");
                        }
                    }
                }
            }
        }
        
        /// <summary>
        /// 判断 Virtualizer 中是否都实现了 Realization 中的用例。
        /// </summary>
        /// <param name="realizationType"></param>
        /// <param name="virtualizerType"></param>
        /// <returns></returns>
        private static bool IsFinishCaseImpl(MemberInfo realizationType, Type virtualizerType)
        {
            var caseNames = GetRealizationCaseNames(realizationType);
            var implCount = 0;
            foreach (var caseName in caseNames)
            {
                foreach (var caseImplName in GetVirtualizerCaseImplNames(virtualizerType))
                {
                    if (StringEquals(caseName, caseImplName))
                    {
                        implCount++;
                        break;
                    }
                }
            }
            return implCount == caseNames.Length;
        }
        
        /// <summary>
        /// 获取 Realization 中定义的用例列表
        /// </summary>
        /// <param name="realizationType"></param>
        /// 
        /// <returns></returns>
        private static string[] GetRealizationCaseNames(MemberInfo realizationType)
        {
            string[] caseNames = {};
            var attrs = realizationType.GetCustomAttributes();
            foreach (var attr in attrs)
            {
                Debug.Log("realization Attribute on Realization: " + attr.GetType().Name);
                Debug.Log("realization Attribute on Realization: " + attr.GetType().AssemblyQualifiedName);
                if (attr.GetType().Name.Equals("WindowsMockCaseAttribute"))
                {
                    Debug.Log("realization Attribute on Realization: " + typeof(WindowsMockCaseAttribute).AssemblyQualifiedName);
                    caseNames = ((WindowsMockCaseAttribute) attr).GetCaseNames();
                    Debug.Log( $"caseNames.Length : {caseNames.Length}");
                    foreach (var caseName in caseNames)
                    {
                        Debug.Log("realization Attribute info: " + caseName);
                    }
                }
                else
                {
                    Debug.Log("attr is not WindowsCaseAttribute" );
                }
            }
            return caseNames;
        }

        /// <summary>
        /// 获取 Virtualizer 中实现的用例列表
        /// </summary>
        /// <param name="virtualizerType"></param>
        /// <returns></returns>
        private static List<string> GetVirtualizerCaseImplNames(Type virtualizerType)
        {
            var caseImplNames = new List<string>();
            var methods = virtualizerType.GetMethods();
            foreach (var method in methods)
            {
                var virtualizerMethodsAttrs = method.GetCustomAttributes();
        
                foreach (var virtualizerMethodsAttr in virtualizerMethodsAttrs)
                {
                    if (virtualizerMethodsAttr is WindowsCaseImplAttribute attribute)
                    {
                        var caseImplName = attribute.GetCaseName();
                        Debug.Log("realization Attribute info: " + caseImplName);
                        caseImplNames.Add(caseImplName);
                    }          
                }
            }
        
            return caseImplNames;
        }
*/
    }
}
