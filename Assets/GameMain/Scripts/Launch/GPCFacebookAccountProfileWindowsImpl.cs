using GPC.Modules.Account.Delegate;

namespace Flower
{
    /// <summary>
    /// Facebook 登录代理实现 — Windows/Editor 平台（OAuth 2.0 Web 授权流程）。
    ///
    /// 请将构造参数替换为 Facebook 开发者后台的凭据：
    ///   AppId       → Facebook App ID
    ///   RedirectURI → OAuth 重定向 URI（需在 Facebook 后台配置）
    /// </summary>
    public class GPCFacebookAccountProfileWindowsImpl : GPCFacebookProfileDelegateImpl
    {
        private readonly string appId;
        private readonly string redirectURI;

        public GPCFacebookAccountProfileWindowsImpl(string appId, string redirectURI)
        {
            this.appId = appId;
            this.redirectURI = redirectURI;
        }

        public override string ThirdPlatformAppId() => appId;
        public override string ThirdPlatformRedirectURI() => redirectURI;
    }
}
