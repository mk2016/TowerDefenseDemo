using GPC.Modules.Account.Delegate;
using GPC.Modules.Account.VO;

namespace Flower
{
    /// <summary>
    /// Facebook 登录代理实现 — 移动端 Android/iOS。
    /// 使用 GPCFacebookLoginUtils 调用 Facebook Unity SDK 登录。
    /// 依赖：Facebook Unity SDK（Facebook.Unity）
    /// </summary>
    public class GPCFacebookAccountProfileMobileImpl : GPCThirdAccountProfileDelegate
    {
        public void Get(GPCThirdAccountProfileResultDelegate resultDelegate)
        {
            GPCFacebookLoginUtils.Login((result, token, idToken) =>
            {
                if (result == GPCThirdPartyAccountProfileResult.Success && !string.IsNullOrEmpty(token))
                {
                    var profile = new GPCFacebookAccountAuthorizationProfileV2();
                    profile.SetToken(token);
                    profile.SetIDToken(idToken);
                    resultDelegate(result, profile);
                }
                else
                {
                    resultDelegate(result, null);
                }
            });
        }
    }
}