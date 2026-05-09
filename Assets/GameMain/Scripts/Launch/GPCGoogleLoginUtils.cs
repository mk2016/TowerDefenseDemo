#if UNITY_ANDROID && !UNITY_EDITOR
using System;
using GPC.Framework;
using GPC.Modules.ClientPerformanceDiagnosis;
using GPC.Modules.ClientPerformanceDiagnosis.SceneDiagnosis;
using UnityEngine;
#endif

namespace Flower
{
    /// <summary>
    /// Google Play 登录工具类（参考 jingwei GPCGoogleLoginUtils）。
    /// </summary>
    public class GPCGoogleLoginUtils
    {
        private const string TAG = "GPCGoogleLoginUtils";

        public delegate void GoogleTokenListener(int activityResultCode, string token);

        private static GPCGoogleLoginUtils instance;

        public static GPCGoogleLoginUtils ShareInstance()
        {
            if (instance == null)
                instance = new GPCGoogleLoginUtils();
            return instance;
        }

#if UNITY_ANDROID && !UNITY_EDITOR

        private readonly AndroidJavaClass mGPCGooglePlayLoginUtils;

        private GPCGoogleLoginUtils()
        {
            mGPCGooglePlayLoginUtils = new AndroidJavaClass("com.gpc.sdk.unity.GPCGooglePlayLoginUtils");
        }

        /// <summary>获取 Google 账号 token（新接口）</summary>
        public void FetchGooglePlayToken(GoogleTokenListener listener)
        {
            var metric = new CPDThirdPartyMetric(CPDThirdPartyScene.Google);
            mGPCGooglePlayLoginUtils.CallStatic("fetchGoogleToken", new AndroidGoogleTokenListener(listener, metric));
        }

        /// <summary>获取 Google 账号 token（旧接口）</summary>
        public void FetchGooglePlayTokenLegacy(GoogleTokenListener listener)
        {
            var metric = new CPDThirdPartyMetric(CPDThirdPartyScene.Google);
            mGPCGooglePlayLoginUtils.CallStatic("fetchGoogleTokenLegacy", new AndroidGoogleTokenListener(listener, metric));
        }

        public class AndroidGoogleTokenListener : AndroidJavaProxy
        {
            private readonly GoogleTokenListener tokenListener;
            private readonly CPDThirdPartyMetric cpdMetric;

            public AndroidGoogleTokenListener(GoogleTokenListener callback, CPDThirdPartyMetric metric)
                : base("com.gpc.sdk.unity.GPCGooglePlayLoginUtils$GoogleAccountTokenListener")
            {
                tokenListener = callback;
                cpdMetric = metric;
            }

            void onComplete(int activityResultCode, string token)
            {
                if (tokenListener == null) return;
                try
                {
                    cpdMetric.Message = activityResultCode.ToString();
                    cpdMetric.Category = activityResultCode == 0 ? CPDGeneralCategory.GeneralCancel :
                        string.IsNullOrEmpty(token) ? CPDGeneralCategory.GeneralFailed :
                        CPDGeneralCategory.GeneralSuccess;

                    if (cpdMetric.Category != CPDGeneralCategory.GeneralSuccess)
                        GPCClientPerformanceDiagnosisKit.GetPreparedClientPerformanceDiagnosis()
                            .GameSceneDiagnosis().Send(cpdMetric);

                    Kungfu.ShareInstance.RunInMainThread(() => tokenListener(activityResultCode, token));
                }
                catch (Exception e)
                {
                    Debug.LogError($"[{TAG}] AndroidGoogleTokenListener onComplete exception: {e.Message}");
                    Kungfu.ShareInstance.RunInMainThread(() => tokenListener(activityResultCode, token));
                }
            }
        }

#else

        private const int RESULT_OK = -1;

        private GPCGoogleLoginUtils() { }

        /// <summary>Editor/非 Android 下直接返回空 token（不走实际登录流程）</summary>
        public void FetchGooglePlayToken(GoogleTokenListener listener)
        {
            listener(RESULT_OK, "");
        }

        public void FetchGooglePlayTokenLegacy(GoogleTokenListener listener)
        {
            listener(RESULT_OK, "");
        }

#endif
    }
}
