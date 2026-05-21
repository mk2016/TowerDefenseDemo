using GPC.Base.Foundation.UI.Framework;
using GPC.Core;
using GPC.Core.Configuration;
using GPC.Framework;
using GPC.Modules.Account.Delegate;
using GPC.Modules.Account.VO;
using GPC.Modules.ClientPerformanceDiagnosis;
using GPC.Modules.Operations;
using GPC.Modules.RemoteNotification;
using GPC.Modules.UIModule.VO;
using GPC.Modules.WebView;
using GPC.Modules.WebView.WebViewFactory;
#if !(UNITY_ANDROID || UNITY_IOS) || UNITY_EDITOR
using GPC.Modules.ZFBrowser.WebViewFactory;
#endif
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace Flower
{
    public class LunchGameBootstrap : MonoBehaviour
    {
        [SerializeField] private Slider progressSlider;
        [SerializeField] private Text progressText;
        [SerializeField] private Text statusText;

        // ⚠️ 替换为实际 Game ID（在阿波罗后台查询）
        private const string GameId = "40001902021";

        private void Start()
        {
            StartCoroutine(LoadUSDKUISceneThenInitialize());
        }

        private System.Collections.IEnumerator LoadUSDKUISceneThenInitialize()
        {
            SetProgress(0f, "初始化游戏...");
            yield return SceneManager.LoadSceneAsync("USDKUI", LoadSceneMode.Additive);
            InitUSdk();
        }

        private void InitUSdk()
        {
            PeapodSDKHelper.InitPeapodSDK(GameId);

            // Step 1: PreInit
            var provider = new GPCConfigurationProvider(GameId, new USDKGameDelegateImpl());

            GPCSDKRunningTimeConfig.ENABLE_LOG = true;
            Kungfu.ShareInstance.Init(provider);

            // Step 2: 子模块初始化回调
            Kungfu.ShareInstance.InitializeSubModuleDelegate(() =>
            {
                GPCClientPerformanceDiagnosisKit.PrepareClientPerformanceDiagnosis(null);
                GPCPushNotificationKit.Prepare();
                GPCOperationsKit.Prepare();
                GPCWebViewKit.Prepare(delegate { });
            });

            // Step 3: 会话错误监听
            Kungfu.ShareInstance.SetSessionErrorListener(new USDKSessionErrorListenerImpl());

            // Step 4: Initialize + UI
            SetProgress(0.2f, "加载配置文件...");
            Kungfu.ShareInstance.Initialize(error =>
            {
                var uiRoot = USDKUIScene.Instance.UICanvas.gameObject;
                var resourceProvider = new GPCDefaultThemeProviderFromResource(
                    GPCThemeStyle.SlateGrey,
                    false  // 横屏 false，竖屏 true
                );
                Kungfu.ShareInstance.PrepareBravoUIModuleFromResource(resourceProvider, "", uiRoot);

#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
                GPCWebViewFactory.SetWebViewFactory(new UniWebViewFactoryImpl());
#else
                GPCWebViewFactory.SetWebViewFactory(new ZFBrowserWebViewFactoryImpl());
#endif

                GPCClientPerformanceDiagnosisKit.GetPreparedClientPerformanceDiagnosis().GameLaunchDiagnosis().Start();

                SetProgress(0.4f, "检查资源更新...");
                CheckAgreements();
            });
        }

        private void CheckAgreements()
        {
            Kungfu.ShareInstance.PrepareBravoAgreementSigningUIV2(error =>
            {
                Kungfu.ShareInstance.GetPreparedAgreementSigningUIV2()
                    .CheckAgreementsPendingSigning(null, new USDKAgreementSigningCallbackImpl(
                        (status, agree, disagree) => { PeapodSDKHelper.SetGPCUserConsent(status?.UserRegion, agree, disagree); },
                        () => LoadAppConf()
                    ));
            }, null);
        }

        private void LoadAppConf()
        {
            // ⚠️ "server_config" 需与阿波罗后台配置的主配置文件名一致
            SetProgress(0.6f, "下载游戏资源...");
            Kungfu.ShareInstance.LoadAppConf("server_config_v3", new USDKAppConfListenerImpl(                                                                                                                                   
                (success, appConf, serverTime) =>                                                                                                                                                                            
                {                                                                                                                                                                                                          
                    // TODO: 根据 appConf 数据判断是否处于维护状态，自行实现维护面板展示逻辑                                                                                                                               
                    DoQuickLogin();                                                                                                                                                                                          
                }                                                                                                                                                                                                            
            ));    
        }

        private void DoQuickLogin()
        {
            SetProgress(0.8f, "自动登录...");

            var profilesProvider = new GPCLoginTypeProfilesProvider();
            profilesProvider.Add(GPCLoginType.GPCAccount, new GPCAccountProfileDelegateImpl());
            profilesProvider.Add(GPCLoginType.Guest, new GPCDeviceAccountProfileDelegateImpl());
#if UNITY_IOS && !UNITY_EDITOR
            profilesProvider.Add(GPCLoginType.Apple, new GPCAppleIDAccountProfileDelegateImpl());
#endif
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
            profilesProvider.Add(GPCLoginType.GooglePlus, new GPCGoogleAccountProfileMobileImpl());
#else
            profilesProvider.Add(GPCLoginType.GooglePlus, new GPCGoogleAccountProfileWindowsImpl(
                "YOUR_CLIENT_ID.apps.googleusercontent.com",
                "YOUR_CLIENT_SECRET"
            ));
#endif
            Kungfu.ShareInstance.PrepareBravoAccountUI(profilesProvider, null);

            var accountUI = Kungfu.ShareInstance.GetPreparedAccountUI();
            accountUI.SetDidSetupUIListener(new USDKAccountDidSetupUIListenerImpl());
            accountUI.SetAccountManagerUIListener(new USDKAccountManagerUIListenerImpl());
            accountUI.SetAccountOptionalListener(new USDKAccountManagerUIListenerImpl());

            Kungfu.ShareInstance.QuickLogin(new USDKQuickLoginListenerUIImpl(
                session =>
                {
                    SetProgress(1f, "加载完成！");
                    PeapodSDKHelper.SendGeneralEvents(session);
                    Kungfu.ShareInstance.Startup();
                    PeapodSDKHelper.TrackUninstall();
                    GPCClientPerformanceDiagnosisKit.GetPreparedClientPerformanceDiagnosis().GameLaunchDiagnosis().End();
                    SceneManager.LoadScene("GameStart");
                },
                error => { /* 登录失败由 SDK UI 弹窗处理 */ }
            ));
        }

        private bool VersionCompare(string appConfVersion)
        {
            return string.Compare(Application.version, appConfVersion, System.StringComparison.Ordinal) < 0;
        }

        private void SetProgress(float value, string status)
        {
            if (progressSlider != null) progressSlider.value = value;
            if (progressText != null) progressText.text = Mathf.FloorToInt(value * 100f) + "%";
            if (statusText != null) statusText.text = status;
        }
    }
}
