using GPC.Core.Error;
using GPC.Core.UI;
using GPC.Foundation.Wrappers.Helpers;
using GPC.Framework.Listener;
using GPC.Framework.VO;
using GPC.Modules.Account;
using GPC.Modules.Account.Delegate;

public class USDKSessionErrorListenerImpl : GPCGlobalSessionErrorUIListener
{
    public void OnSessionInvalidated(GPCError error, GPCSession previousSession,
        GPCUIGeneralAction showNotice)
    {
        showNotice?.Invoke();
    }

    public void OnBanned(GPCSession previousSession, GPCUIGeneralAction showNotice,
        ScenarioOnBanned scenario, string bannedUserId)
    {
        if (scenario == ScenarioOnBanned.General)
        {
            showNotice?.Invoke(() => ApplicationHelper.Quit());
        }
    }
}
