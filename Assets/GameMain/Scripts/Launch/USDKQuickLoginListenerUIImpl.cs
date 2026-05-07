using System;
using GPC.Core.Error;
using GPC.Framework.Delegate;
using GPC.Modules.Account;
using GPC.Modules.Account.Delegate;

namespace Flower
{
    /// <summary>
    /// QuickLogin 快速登录回调（UI 组件接入方式）。
    /// </summary>
    public class USDKQuickLoginListenerUIImpl : GPCStartQuickLoginUIListener
    {
        private readonly Action<GPCSession> onLoggedIn;
        private readonly Action<GPCError> onError;

        public USDKQuickLoginListenerUIImpl(Action<GPCSession> onLoggedIn, Action<GPCError> onError)
        {
            this.onLoggedIn = onLoggedIn;
            this.onError = onError;
        }

        public void OnLoggedIn(GPCSession session)
        {
            onLoggedIn?.Invoke(session);
        }

        /// <summary>
        /// 登录失败。
        /// showLoginFailureAlertAction 是 SDK 内置的失败弹窗，
        /// 传 null 表示使用默认行为（退出/重试）。
        /// </summary>
        public void OnError(GPCError error, GPCShowLoginFailureAlertAction showLoginFailureAlertAction)
        {
            showLoginFailureAlertAction?.Invoke(error, null, null);
            onError?.Invoke(error);
        }
    }
}