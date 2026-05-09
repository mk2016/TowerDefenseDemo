using GPC.Base.Foundation.UI.Framework;
using GPC.Core.Configuration;
using GPC.Core.Error;
using GPC.Framework.Listener;
using GPC.Modules.Account.Delegate;
using GPC.Modules.Account.GooglePGS.Process;
using GPC.Modules.Account.VO;
using GPC.Modules.ClientPerformanceDiagnosis;
using GPC.Modules.Operations;
using GPC.Modules.RemoteNotification;
using GPC.Modules.UIModule.VO;
using GPC.Modules.WebView;
using GPC.Modules.WebView.WebViewFactory;
using GPC.Modules.UniWebView.WebViewFactory;
#if UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN || UNITY_EDITOR_OSX
using GPC.Modules.ZFBrowser.WebViewFactory;
#endif
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Flower
{
    /// <summary>
    /// LunchGame 场景入口，负责 USDK 初始化流程，完成后进入 GameStart 场景。
    ///
    /// 初始化流程：
    ///   PreInit → SetSubmoduleDelegate → SetSessionErrorListener
    ///   → InitializeSDKAndUI → AgreementSigningCheck
    ///   → LoadAppConf → QuickLogin → Startup → 进入 GameStart
    /// </summary>
    public class LunchGameBootstrap : MonoBehaviour, GPCResumeGooglePGSResultListener
    {
        [SerializeField] private Slider progressSlider;
        [SerializeField] private Text progressText;
        [SerializeField] private Text statusText;

        /// <summary>
        /// 游戏的 Game ID，请替换为实际值。
        /// 可在阿波罗后台查到，通常形如 "40001xxxxxx"。
        /// </summary>
        private const string GameId = "40001902021";

        /// <summary>
        /// Google PGS Web 客户端 ID，从 Google Play Console → 游戏服务 → 关联的应用 中获取。
        /// 形如 "1234567890-xxxx.apps.googleusercontent.com"
        /// </summary>
        private const string GooglePGSWebClientId = "YOUR_GOOGLE_PGS_WEB_CLIENT_ID";

        private void Start()
        {
            SetProgress(0f, "初始化 SDK...");
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
            // Facebook SDK 需要提前初始化（异步），在其他模块初始化前调用
            GPCFacebookLoginUtils.Init();
#endif
            InitUSdk();
        }

        // ─────────────────────────────────────────────
        //  Step 1: PreInit + SetSubmoduleDelegate + SetSessionErrorListener
        // ─────────────────────────────────────────────
        private void InitUSdk()
        {
            // 创建配置，传入 GameId 和 GameDelegate 实现
            var provider = new GPCConfigurationProvider(GameId, new USDKGameDelegateImpl());
#if UNITY_ANDROID && !UNITY_EDITOR
            // Google PGS：WebClientId 通过 provider 传入，SDK 内部使用
            provider.GooglePGSWebClientId = GooglePGSWebClientId;
            provider.EnableQuickLoginWithGooglePGS = true;
#endif

            // 预初始化：向 SDK 注册配置
            KungfuInstance.PreInit(provider);

            // 子模块初始化回调：在 Kungfu 实例就绪后，尽早初始化各子模块
            KungfuInstance.Get().InitializeSubModuleDelegate(() =>
            {
                // CPD 诊断模块（必接）
                GPCClientPerformanceDiagnosisKit.PrepareClientPerformanceDiagnosis(null);
                // 推送模块（必接）
                GPCPushNotificationKit.Prepare();
                // Operations 模块（必接）
                GPCOperationsKit.Prepare();
                // WebView 模块（必接）
                GPCWebViewKit.Prepare(delegate { });
            });

            // 会话错误监听：登录过期、账号封禁时触发
            KungfuInstance.Get().SetSessionErrorListener(new USDKSessionErrorUIListenerImpl());

            // Step 2: 初始化 Kungfu + UI
            InitializeSDKAndUI();
        }

        // ─────────────────────────────────────────────
        //  Step 2: InitializeSDKAndUI
        // ─────────────────────────────────────────────
        private void InitializeSDKAndUI()
        {
            SetProgress(0.1f, "初始化 SDK UI...");
            StartCoroutine(LoadUSDKUISceneThenInitialize());
        }

        private IEnumerator LoadUSDKUISceneThenInitialize()
        {
            // Additive 加载持久化 USDKUI 场景，使 USDK UI 根节点在整个游戏生命周期内保持存活
            var op = SceneManager.LoadSceneAsync("USDKUI", LoadSceneMode.Additive);
            yield return op;

            KungfuInstance.Get().Initialize(error =>
            {
                var uiRoot = USDKUIScene.Instance.UICanvas.gameObject;
                var resourceProvider = new GPCDefaultThemeProviderFromResource(
                    GPCThemeStyle.SlateGrey,
                    false   // 横屏：false；竖屏：true
                );
                KungfuInstance.Get().PrepareBravoUIModuleFromResource(resourceProvider, "", uiRoot);

                // WebView factory 注册：移动端用 UniWebView，Windows/Editor 用 ZFBrowser
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
                GPCWebViewFactory.SetWebViewFactory(new UniWebViewFactoryImpl());
#else
                GPCWebViewFactory.SetWebViewFactory(new ZFBrowserWebViewFactoryImpl());
#endif

                GPCClientPerformanceDiagnosisKit.GetPreparedClientPerformanceDiagnosis().GameLaunchDiagnosis().Start();

                CheckAgreements();
            });
        }

        // ─────────────────────────────────────────────
        //  Step 3: 协议检查
        // ─────────────────────────────────────────────
        private void CheckAgreements()
        {
            SetProgress(0.2f, "检查协议...");

            KungfuInstance.Get().PrepareBravoAgreementSigningUIV2(error =>
            {
                KungfuInstance.Get().GetPreparedAgreementSigningUIV2()
                    .CheckAgreementsPendingSigning(null, new USDKAgreementSigningCallbackImpl(
                        // 协议展示时（含 Peapod SDK 广告授权处理时机）
                        (status, agree, disagree) =>
                        {
                             /* 接入 PeapodSDK 时在此处理广告授权 */
                        },
                        // 协议完成（签署完成 或 之前已签署）→ 加载 AppConf
                        (err, status, agree, disagree) => LoadAppConf()
                    ));
            }, null);
        }

        // ─────────────────────────────────────────────
        //  Step 4: 加载 AppConf 主配置
        // ─────────────────────────────────────────────
        private void LoadAppConf()
        {
            SetProgress(0.4f, "加载游戏配置...");

            var appConfUI = KungfuInstance.Get().GetPreparedBravoAppConfUI();
            appConfUI.ShowGamePanel(
                "server_config",    // 主配置文件名，请与阿波罗后台保持一致
                (conf, time, error) =>
                {
                    // AppConf 加载完毕回调（展示公告前触发，可在此处理审核版本特殊逻辑）
                },
                VersionCompare,
                (conf, time, error) =>
                {
                    // 公告面板流程结束 → 进入快速登录
                    DoQuickLogin();
                }
            );
        }

        // ─────────────────────────────────────────────
        //  Step 5: QuickLogin 快速登录
        // ─────────────────────────────────────────────
        private void DoQuickLogin()
        {
            SetProgress(0.6f, "自动登录...");

            // 账号 UI 模块须在 QuickLogin 之前准备好（QuickLogin 失败时账号 UI 也需可用）
            var profilesProvider = new GPCLoginTypeProfilesProvider();
            profilesProvider.Add(GPCLoginType.GPCAccount, new GPCAccountProfileDelegateImpl());
            profilesProvider.Add(GPCLoginType.Guest, new GPCDeviceAccountProfileDelegateImpl());
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
            profilesProvider.Add(GPCLoginType.GooglePlus, new GPCGoogleAccountProfileMobileImpl());
            profilesProvider.Add(GPCLoginType.Facebook, new GPCFacebookAccountProfileMobileImpl());
#else
            profilesProvider.Add(GPCLoginType.GooglePlus, new GPCGoogleAccountProfileWindowsImpl(
                "YOUR_GOOGLE_CLIENT_ID.apps.googleusercontent.com",
                "YOUR_GOOGLE_CLIENT_SECRET"
            ));
            profilesProvider.Add(GPCLoginType.Facebook, new GPCFacebookAccountProfileWindowsImpl(
                "YOUR_FACEBOOK_APP_ID",
                "YOUR_FACEBOOK_REDIRECT_URI"
            ));
#endif
#if UNITY_IOS && !UNITY_EDITOR
            profilesProvider.Add(GPCLoginType.Apple, new GPCAppleIDAccountProfileDelegateImpl());
            profilesProvider.Add(GPCLoginType.GameCenter, new GPCGameCenterAccountProfileDelegateImpl());
#endif
#if UNITY_ANDROID && !UNITY_EDITOR
            profilesProvider.Add(GPCLoginType.GooglePGS, new GPCGooglePGSAccountProfileDelegateImpl());
#endif

            KungfuInstance.Get().PrepareBravoAccountUI(profilesProvider, error =>
            {
                var accountUI = KungfuInstance.Get().GetPreparedAccountUI();
                accountUI.SetDidSetupUIListener(new USDKAccountDidSetupUIListenerImpl());
                var accountManagerUIlistener = new USDKAccountManagerUIListenerImpl();
                accountUI.SetAccountManagerUIListener(accountManagerUIlistener);
                accountUI.SetAccountOptionalListener(accountManagerUIlistener);
            });

            KungfuInstance.Get().QuickLogin(new USDKQuickLoginListenerUIImpl(
                session =>
                {
                    SetProgress(0.8f, "启动游戏服务...");
                    KungfuInstance.Get().Startup();
                    OnInitComplete();
                },
                error =>
                {
                    // 登录失败由 SDK UI 处理弹窗，游戏无需额外处理
                }
            ));
        }

        // ─────────────────────────────────────────────
        //  Step 6: 初始化完成，进入 GameStart 场景
        // ─────────────────────────────────────────────
        private void OnInitComplete()
        {
            GPCClientPerformanceDiagnosisKit.GetPreparedClientPerformanceDiagnosis().GameLaunchDiagnosis().End();

            SetProgress(1f, "加载完成！");
            SceneManager.LoadScene("GameStart");
        }

        // ─────────────────────────────────────────────
        //  辅助方法
        // ─────────────────────────────────────────────

        /// <summary>
        /// 版本比较：返回 true 表示当前版本旧于 AppConf 中的版本（需要更新）。
        /// 游戏需根据自己的版本号格式实现此方法。
        /// </summary>
        private bool VersionCompare(string appConfVersion)
        {
            return string.Compare(Application.version, appConfVersion,
                System.StringComparison.Ordinal) < 0;
        }

        private void SetProgress(float progress, string status)
        {
            if (progressSlider != null) progressSlider.value = progress;
            if (progressText != null) progressText.text = Mathf.FloorToInt(progress * 100f) + "%";
            if (statusText != null) statusText.text = status;
        }

        // ─────────────────────────────────────────────
        //  Google PGS：App 从后台恢复时续签 PGS 登录
        // ─────────────────────────────────────────────
#if UNITY_ANDROID && !UNITY_EDITOR
        private void OnApplicationPause(bool pauseStatus)
        {
            if (!pauseStatus)
                KungfuInstance.Get().ResumeGooglePGS(this);
        }
#endif

        // GPCResumeGooglePGSResultListener 接口实现
        public void OnResumed() { }
        public void OnFail(GPCError ex) { }
        public void OnTipFoFail(GPCError ex, GPCPGSProcess process) { }
        public void OnUIAction(GPCPGSProcess process) { }
        public void OnActionBound(string boundUserId, GPCPGSProcess process, GPCPGSProcess skipResumePGSProcess) { }
        public void OnActionUnbound(GPCPGSProcess process, GPCPGSProcess skipResumePGSProcess) { }
    }
}
