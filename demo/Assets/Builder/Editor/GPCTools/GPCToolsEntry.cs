using System;
using Diting.Integration;
using Diting.Utils;
using GPC.Base.Foundation.Helper;
using UnityEditor;
using UnityEngine;

namespace USDK.Unity.Editor.IGGTools
{
    public static class GPCToolsEntry
    {
        private const string MENU_ROOT = "GPCTools";

        [MenuItem(MENU_ROOT+"/ExportUnityPackage")]
        private static void ExportUnityPackage()
        {
            // var path = "GPC/GPC.Base/Resources/GPCSDK/Version/GPCSDKVersion.txt";
            USDKExportPackage.BuildLocal("0.21.0", "600");
        }
        
        [MenuItem(MENU_ROOT+"/RefreshAssets")]
        private static void RefreshAssets()
        {
            AssetDatabase.Refresh();
        }
        
        [MenuItem(MENU_ROOT+"/Diting Preprocess Build/Android")]
        private static void DitingPreprocessBuildAndroid()
        {
            DTPreprocessBuilder.PreprocessBuild(BuildTarget.Android);
        }

        [MenuItem(MENU_ROOT + "/Date Api Test")]
        private static void DateApiTest()
        {
            {
                var dateTime = DateTimeOffset.Now;
                
                Debug.Log($"GetTimeStampFromDateTimeOffset 1 :{DateTimeHelper.GetTimeStampFromDateTimeOffset(dateTime)}.");
                
                var startTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1)); // 当地时区
                var timeStamp = (long)(dateTime - startTime).TotalSeconds; // 相差秒数
                Debug.Log($"GetTimeStampFromDateTimeOffset 2 :{timeStamp}.");    
            }
            {
                var dateTime = DateTime.Now;
                
                Debug.Log($"GetTimeStampFromDate 1 :{DateTimeHelper.GetTimeStampFromDate(dateTime)}.");
                
                var startTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1)); // 当地时区
                var timeStamp = (long)(dateTime - startTime).TotalSeconds; // 相差秒数
                Debug.Log($"GetTimeStampFromDate 2 :{timeStamp}.");    

            }
            {
                Debug.Log($"GetNowTimeStamp 1 :{DateTimeHelper.GetNowTimeStamp()}.");    

                var timeSpan = DateTime.Now.ToUniversalTime() - new DateTime(1970, 1, 1, 0, 0, 0);
                Debug.Log($"GetNowTimeStamp 2 :{(long)timeSpan.TotalSeconds}.");    

                var startTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1)); // 当地时区
                var timeStamp = (long)(DateTime.Now - startTime).TotalSeconds; // 相差秒数
                Debug.Log($"GetNowTimeStamp 3 :{timeStamp}.");    
            }
            {
                var timeStamp = DateTimeHelper.GetNowTimeStamp();
                
                var dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(timeStamp);
                var dt1 = dateTimeOffset.LocalDateTime;
                Debug.Log($"GetDateTimeFromTimeStamp 1 :{dt1}.");    

                var startTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1)); // 当地时区
                var dt2 = startTime.AddSeconds(timeStamp);
                Debug.Log($"GetDateTimeFromTimeStamp 2 :{dt2}.");    
            }
        }

        [MenuItem(MENU_ROOT + "/DT Version Test")]
        private static void DTUSDKVersionTest()
        {
            PrintVersion("v0.21.0+45", "0.21.0+45");
            PrintVersion("v0.21.0.su.1+45", "0.21.0-su1+45");
            PrintVersion("v0.21.0.su11+45", "0.21.0-su11+45");
            PrintVersion("v0.21.0.su.1201+45", "0.21.0-su1201+45");
            PrintVersion("v0.21.0.su1201+45", "0.21.0-su1201+45");
            PrintVersion("v0.21.0-su-1201+45", "0.21.0-su1201+45");
            PrintVersion("v0.21.0-su.12-beta+45", "0.21.0-su12-beta+45");
            PrintVersion("v0.21.0-su.1201-beta+45","0.21.0-su1201-beta+45");
            PrintVersion("v0.21.0-su.1201-beta.1+45", "0.21.0-su1201-beta.1+45");
            PrintVersion("v0.21.0-su.1201-alpha.a1c.1+45", "0.21.0-su1201-alpha.a1c.1+45");
            PrintVersion("v0.21.0-su.1201-alpha.a1c.1+45", "0.21.0-su1201-alpha.a1c.1+45");
        }

        private static void PrintVersion(string version, string expect)
        {
            var ver = new DTSDKVersionInfo(version);
            Debug.Log($"{version} - {ver.GenerateVersion()} - {ver.GenerateVersion().Equals(expect)}");
        }
        
    }
}