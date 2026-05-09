using GPC.Modules.Account.Delegate;

namespace Flower
{
    /// <summary>
    /// Google 登录代理实现 — Windows/Editor 平台（OAuth 2.0 Web 授权流程）。
    ///
    /// 请将构造参数替换为 Google Cloud Console 中创建的 OAuth 2.0 客户端凭据：
    ///   AppId  → 客户端 ID（形如 "xxxxx.apps.googleusercontent.com"）
    ///   Secret → 客户端密钥
    /// </summary>
    public class GPCGoogleAccountProfileWindowsImpl : GPCGoogleProfileDelegateImpl
    {
        private readonly string appId;
        private readonly string secret;

        public GPCGoogleAccountProfileWindowsImpl(string appId, string secret)
        {
            this.appId = appId;
            this.secret = secret;
        }

        public override string ThirdPlatformAppId() => appId;
        public override string ThirdPlatformSecret() => secret;
    }
}
