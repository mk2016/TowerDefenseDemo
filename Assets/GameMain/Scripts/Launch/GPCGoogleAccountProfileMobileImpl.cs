using GPC.Modules.Account.Delegate;
using GPC.Modules.Account.VO;

namespace Flower
{
    /// <summary>
    /// Google 登录代理实现 — 移动端 Android/iOS。
    /// 使用 GPCGoogleLoginUtils 调用原生 Google Play 登录。
    /// </summary>
    public class GPCGoogleAccountProfileMobileImpl : GPCThirdAccountProfileDelegate
    {
        public void Get(GPCThirdAccountProfileResultDelegate resultDelegate)
        {
            GPCGoogleLoginUtils.ShareInstance().FetchGooglePlayToken((activityResultCode, token) =>
            {
                var profile = new GPCGoogleAccountAuthenticationProfile();
                profile.SetPlatform(GPCLoginType.GooglePlus);
                profile.SetToken(token);
                profile.SetTokenType(GPCGoogleAccountTokenType.IdToken);

                GPCThirdPartyAccountProfileResult state;
                if (activityResultCode == 0)
                    state = GPCThirdPartyAccountProfileResult.Canceled;
                else if (string.IsNullOrEmpty(token))
                    state = GPCThirdPartyAccountProfileResult.Error;
                else
                    state = GPCThirdPartyAccountProfileResult.Success;

                resultDelegate(state, profile);
            });
        }
    }
}