using GPC.Modules.Account.Delegate;
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
using System.Collections.Generic;
using System.Security.Cryptography;
using Facebook.Unity;
using GPC.Modules.Account.Delegate;
using GPC.Modules.ClientPerformanceDiagnosis;
using GPC.Modules.ClientPerformanceDiagnosis.SceneDiagnosis;
using UnityEngine;
#endif

namespace Flower
{
    /// <summary>
    /// Facebook 登录工具类（参考 jingwei GPCFacebookUtil）。
    /// 依赖 Facebook Unity SDK（Facebook.Unity 命名空间）。
    /// </summary>
    public static class GPCFacebookLoginUtils
    {
        private const string TAG = "GPCFacebookLoginUtils";

        public delegate void OnResultDelegate(GPCThirdPartyAccountProfileResult result, string token, string idToken);

#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR

        private static OnResultDelegate loginResultDelegate;

        /// <summary>初始化 Facebook SDK，建议在游戏启动时调用一次</summary>
        public static void Init()
        {
            if (!FB.IsInitialized)
            {
                Debug.Log($"[{TAG}] facebook Init");
                FB.Init(InitCallback, OnHideUnity);
            }
            else
            {
                FB.ActivateApp();
            }
        }

        private static void InitCallback()
        {
            if (FB.IsInitialized)
            {
                FB.ActivateApp();
                Debug.Log($"[{TAG}] facebook ActivateApp");
            }
            else
            {
                Debug.LogError($"[{TAG}] Failed to Initialize the Facebook SDK");
            }
        }

        private static void OnHideUnity(bool isGameShown)
        {
            Time.timeScale = !isGameShown ? 0 : 1;
        }

        /// <summary>执行 Facebook 登录，回调返回 (result, accessToken, idToken)</summary>
        public static void Login(OnResultDelegate resultDelegate)
        {
            loginResultDelegate = resultDelegate;
            if (!FB.IsInitialized)
            {
                Debug.LogError($"[{TAG}] Facebook SDK is not initialized!");
                return;
            }

            Debug.Log($"[{TAG}] facebook Login");
            var perms = new List<string> { "public_profile", "email" };
            if (Application.platform != RuntimePlatform.IPhonePlayer)
            {
                FB.LogInWithReadPermissions(perms, AuthCallback);
            }
            else
            {
                FB.Mobile.LoginWithTrackingPreference(LoginTracking.ENABLED, perms, GenerateRandomString(), AuthCallback);
            }
        }

        private static void AuthCallback(ILoginResult result)
        {
            var metric = new CPDThirdPartyMetric(CPDThirdPartyScene.Facebook);
            metric.Category = FB.IsLoggedIn
                ? CPDGeneralCategory.GeneralSuccess
                : result.Cancelled ? CPDGeneralCategory.GeneralCancel : CPDGeneralCategory.GeneralFailed;
            metric.Message = result.RawResult;

            if (metric.Category != CPDGeneralCategory.GeneralSuccess)
                GPCClientPerformanceDiagnosisKit.GetPreparedClientPerformanceDiagnosis().GameSceneDiagnosis().Send(metric);

            if (FB.IsLoggedIn)
            {
                if (Application.platform != RuntimePlatform.IPhonePlayer)
                {
                    var aToken = AccessToken.CurrentAccessToken;
                    Debug.Log($"[{TAG}] Facebook token: {aToken.TokenString}");
                    loginResultDelegate?.Invoke(GPCThirdPartyAccountProfileResult.Success, aToken.TokenString, "");
                }
                else
                {
                    var accessKeyToken = AccessToken.CurrentAccessToken;
                    Debug.Log($"[{TAG}] Facebook accessKeyToken: {accessKeyToken?.TokenString ?? "null"}");
                    var aToken = FB.Mobile.CurrentAuthenticationToken();
                    Debug.Log($"[{TAG}] Facebook ID token: {aToken.TokenString}");
                    loginResultDelegate?.Invoke(GPCThirdPartyAccountProfileResult.Success,
                        accessKeyToken != null ? accessKeyToken.TokenString : "",
                        aToken.TokenString);
                }
                FB.LogOut();
            }
            else
            {
                Debug.Log($"[{TAG}] User cancelled login");
                loginResultDelegate?.Invoke(
                    result.Cancelled ? GPCThirdPartyAccountProfileResult.Canceled : GPCThirdPartyAccountProfileResult.Error,
                    "", "");
            }
        }

        private static string GenerateRandomString(int length = 16)
        {
            const string allowedChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890-_.";
            using (var rng = new RNGCryptoServiceProvider())
            {
                var randomBytes = new byte[length];
                rng.GetBytes(randomBytes);
                var chars = new char[length];
                for (var i = 0; i < length; i++)
                    chars[i] = allowedChars[randomBytes[i] % allowedChars.Length];
                return new string(chars);
            }
        }

#else

        public static void Init() { }
        public static void Login(OnResultDelegate resultDelegate) { }

#endif
    }
}
