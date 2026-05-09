using GPC.Core.Error;
using GPC.Modules.Account;
using GPC.Modules.Account.Guideline.LoginScene;
using GPC.Modules.Account.UI.Delegate;
using GPC.Modules.Account.VO;
using GPC.Modules.RealNameVerification.VO;
using UnityGameFramework.Runtime;

namespace Flower
{
    /// <summary>
    /// 账号管理 UI 监听器（UI 组件接入方式）。
    /// 实现 GPCAccountManagerUIListener（登录/切换结果）和 GPCAccountUIOptionalListener（绑定结果）。
    /// </summary>
    public class USDKAccountManagerUIListenerImpl : GPCAccountManagerUIListener, GPCAccountUIOptionalListener
    {
        #region GPCAccountManagerUIListener

        /// <summary>
        /// 账号切换/重新登录成功。
        /// 游戏在此处理重新进入游戏逻辑，例如重载游戏主场景。
        /// </summary>
        public void OnLoggedIn(GPCSession session, ScenarioOnLogin scenarioOnLogin)
        {
            // 账号切换/重新登录成功：通过 GameFramework 重启，确保 GF 组件正确销毁后重新初始化
            UnityGameFramework.Runtime.GameEntry.Shutdown(ShutdownType.Restart);
        }

        /// <summary>
        /// 实名认证状态更新。
        /// </summary>
        public void OnRealNameVerificationStateUpdated(GPCRealNameVerificationState state)
        {
        }

        #endregion

        #region GPCAccountUIOptionalListener

        /// <summary>
        /// 账号切换/重新登录失败。
        /// 错误码 910/911 由 SDK SessionErrorListener 统一处理，无需在此重复处理。
        /// </summary>
        public void OnLoginFailed(GPCError error, ScenarioOnLogin scenarioOnLogin)
        {
        }

        /// <summary>
        /// 第三方账号绑定成功。
        /// </summary>
        public void OnBinded(GPCLoginType loginType)
        {
        }

        /// <summary>
        /// 第三方账号绑定失败。
        /// </summary>
        public void OnBindingFailed(GPCLoginType loginType)
        {
        }

        #endregion
    }
}
