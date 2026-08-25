using System.Collections.Generic;
using System.Security.Cryptography;
using GPC.Base.Foundation.UI.Framework;
using GPC.Core.Configuration;
using GPC.Core.Error;
using GPC.Core.UI;
using GPC.Core.VO;
using GPC.Framework;
using GPC.Framework.Delegate;
using GPC.Framework.Listener;
using GPC.Framework.VO;
using GPC.Modules.Account;
using GPC.Modules.Account.Delegate;
using GPC.Modules.AgreementSigning;
using GPC.Modules.AgreementSigning.VO;
using GPC.Modules.AppConf.VO;
using GPC.Modules.Operations;
using GPC.Modules.Payment.VO;
using GPC.Modules.UIModule.VO;
using GPC.Modules.WebView;
using GPC.Modules.WebView.WebViewFactory;
using GPC.Modules.ZFBrowser.WebViewFactory;
using UnityEngine;

namespace IGG.Game.Managers.NativePlatform
{
    /// <summary>
    /// 游戏启动流程的封装（初始化IGGSDK->加载AppConf->自动登录->初始化支付->获取当前账号信息）
    /// 0.20.1-su.8010 到 0.20.1-su.8011 对旧版本sdk初始化进行了修改
    /// </summary>
    public class IGGSdkLogin : GPCGameDelegate, GPCAppConfListener, GPCGlobalSessionErrorUIListener,
                               GPCStartQuickLoginUIListener, GPCLoadResultListener
    {
        private bool m_initPay;
        private UseAppCfgType m_usAppCfgType;
        private GPCAgreementSigningV2 m_gpcAgreementSigningV2Implementation;
        
        /// <summary>
        /// 新的 SDK 初始化接口调用 -> Check 协议 -> AppConfig 加载 -> QuickLogin -> 协议签署 -> Startup
        /// </summary>
        /// <param name="gameId"></param>
        public void InitSdk()
        {
            var gameId = "41000102021";
            var provider = new GPCConfigurationProvider(gameId, this); //GPCConfigurationProvider.Default(gameId, this);
       
            KungfuInstance.SetConfigurationProvider(provider);
            KungfuInstance.Get().InitializeSubModuleDelegate(() =>
            {
                // webview
                GPCWebViewKit.Prepare(() =>
                {
                    Debug.Log("WebViewKit Prepare callback");
                });
                // ops模块
                GPCOperationsKit.Prepare();
            });
            // 设置会话错误监听（session过期、无效、封号等错误）。
            KungfuInstance.Get().SetSessionErrorListener(this);
    
            KungfuInstance.Get().Initialize(delegate(GPCError error)
            {
                GPCWebViewFactory.SetWebViewFactory(new ZFBrowserWebViewFactoryImpl());
                InitResource();
                
                KungfuInstance.Get().LoadAppConf("server_config", this);
            });
        }

        private static void InitResource()
        {
            var sdkUiRoot = GameObject.Find($"RootCanvas/GPCRoot");
            if (sdkUiRoot != null )
            {
                Object.DontDestroyOnLoad(sdkUiRoot);
                var resourceProvider = new GPCDefaultThemeProviderFromResource(GPCThemeStyle.YellowG, false);
                KungfuInstance.Get().PrepareBravoUIModuleFromResource(resourceProvider, "", sdkUiRoot);
            }
            else
            {
                Debug.LogError("sdkUiRoot == null");
            }
        }
        
        /// <summary>
        /// 主配置加载成功
        /// </summary>
        /// <param name="primaryConfig"></param>
        /// <param name="serverTime">
        /// 服务端时间（UTC -5），是从appconf中取得
        /// serverTime.Timestamp: 服务端时间的时间戳值
        /// serverTime.Data: 返回 UTC-5 的服务端时间对象（类型为 Date）
        /// serverTime.StringValue: 对 UTC-5 的服务端时间对象（类型为 Date）格式化为字符串值（格式为：yyyy-MM-dd HH:mm:ss）
        /// </param>
        public void OnInitialized(GPCPrimaryAppConf primaryConfig, GPCEasternStandardTime serverTime)
        {
            // 使用到账号 UI 组件，再获取到 appconfig 之后，必须要先初始化 账号 UI 组件。
            NotifyAppConfLoadedAndQuickLogin(primaryConfig, UseAppCfgType.New);
        }
        
        /// <summary>
        /// 主配置加载失败
        /// <param name="primaryConfig">缓存的主配置，有可能为空，当不为空的时候
        /// ，研发可以根据IGGAppConfBackup.backupsTimeStamp时间（上次缓存时间戳）来决定要不要使用该缓存的主配置进游戏</param>
        ///
        /// <param name="clientDatetime">设备本地时间（UTC -5），因为这边返回的appconf是缓存的，所以没办法返回服务端时间，只能返回当前设备的时间</param>
        /// </summary>
        public void OnFailback(GPCPrimaryAppConfBackup primaryConfig, GPCEasternStandardTime clientDatetime)
        {
            Debug.LogError($"OnFailback");
            NotifyAppConfLoadedAndQuickLogin(primaryConfig.appconf, UseAppCfgType.Cache);
        }
        
        /// <summary>
        /// appconfig加载成功之后，执行QuickLogin（自动登录）
        /// </summary>
        /// <param name="primaryConfig"></param>
        /// <param name="useAppType"></param>
        private void NotifyAppConfLoadedAndQuickLogin(GPCPrimaryAppConf primaryConfig, UseAppCfgType useAppType)
        {
            //默认设备登录
            KungfuInstance.Get().QuickLogin(this);
        }
        
        #region IGGGameDelegate
        /// <summary>
        /// 获取角色信息
        /// </summary>
        /// <returns></returns>
        public GPCGameCharacter GetGameCharacter()
        {
            string id = "testId";
            var character = new GPCGameCharacter(id);
            character.SetCharName("");
            return character;
        }

        /// <summary>
        /// 获取当前游戏服数据
        /// </summary>
        /// <returns></returns>
        public GPCGameServer GetGameServer()
        {
            var kid = 1;
            var serverInfo = new GPCGameServer(kid);
            serverInfo.SetServerId(kid);
            return serverInfo;
        }
        #endregion

        #region GPCGlobalSessionErrorUIListener
        /// <summary>
        /// session 过期
        /// </summary>
        public void OnSessionInvalidated(GPCError error, GPCSession previousSession, GPCUIGeneralAction showReLoginPanel)
        {
        }

        public void OnBanned(GPCSession previousSession, 
                             GPCUIGeneralAction showNotice,
                             ScenarioOnBanned scenario, 
                             string bannedUserID)
        {
        }

        #endregion
        
        #region GPCStartQuickLoginUIListener

        public void OnLoggedIn(GPCSession session)
        {
            OpenWebView();
        }
        
        public void OnError(GPCError error, GPCShowLoginFailureAlertAction iggShowLoginFailureAlertAction)
        {
            OpenWebView();
        }
        #endregion

        #region IGGInitializationListener
        

        enum UseAppCfgType
        {
            New,
            Cache,
            Backup
        }
        #endregion

        #region IGGLoadResultListener

        // 0.16移除 OnProductsInitialLoadingFailed

        /// <summary>
        /// 点卡加载完成(可能成功，可能失败，看products是不是空值)
        /// </summary>
        /// <param name="products"></param>
        public void OnProductsLoaded(List<GPCGameItem> products)
        {
           
        }
        
        #endregion
 
        
        public void OpenWebView()
        {
            Debug.Log("OpenWebView");
            var url = "https://www.baidu.com";
            var webView = GPCWebViewKit.GetPreparedWebViewModule().CreateWebView(null);
            webView?.LoadUrl(url);
        }
    }

 
}