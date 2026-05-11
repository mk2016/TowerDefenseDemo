using System;
using GPC.Core.Error;
using GPC.Framework.Delegate;
using GPC.Modules.Account;
using GPC.Modules.Account.Delegate;

public class USDKQuickLoginListenerUIImpl : GPCStartQuickLoginUIListener
{
    private readonly Action<GPCSession> onLoggedIn;
    private readonly Action<GPCError> onError;

    public USDKQuickLoginListenerUIImpl(Action<GPCSession> onLoggedIn, Action<GPCError> onError)
    {
        this.onLoggedIn = onLoggedIn;
        this.onError = onError;
    }

    public void OnLoggedIn(GPCSession session) => onLoggedIn?.Invoke(session);

    // 传 null 使用 SDK 默认失败弹窗行为（退出/重试）
    public void OnError(GPCError error, GPCShowLoginFailureAlertAction showLoginFailureAlertAction)
    {
        showLoginFailureAlertAction?.Invoke(error, null, null);
        onError?.Invoke(error);
    }
}