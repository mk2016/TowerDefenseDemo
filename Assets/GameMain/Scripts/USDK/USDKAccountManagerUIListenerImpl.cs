using GPC.Core.Error;
using GPC.Modules.Account;
using GPC.Modules.Account.Guideline.LoginScene;
using GPC.Modules.Account.UI.Delegate;
using GPC.Modules.Account.VO;
using GPC.Modules.RealNameVerification.VO;

public class USDKAccountManagerUIListenerImpl : GPCAccountManagerUIListener, GPCAccountUIOptionalListener
{
    #region GPCAccountManagerUIListener

    // 账号切换/重新登录成功 → 游戏在此重载主场景
    public void OnLoggedIn(GPCSession session, ScenarioOnLogin scenarioOnLogin)
    {
        // TODO: 重载游戏主场景
    }

    // 实名认证状态更新
    public void OnRealNameVerificationStateUpdated(GPCRealNameVerificationState state) { }

    #endregion

    #region GPCAccountUIOptionalListener

    // 切换/重登失败（错误码 910/911 已由 SessionErrorListener 统一处理，此处无需重复）
    public void OnLoginFailed(GPCError error, ScenarioOnLogin scenarioOnLogin) { }

    // 第三方账号绑定成功
    public void OnBinded(GPCLoginType loginType) { }

    // 第三方账号绑定失败
    public void OnBindingFailed(GPCLoginType loginType) { }

    #endregion
}