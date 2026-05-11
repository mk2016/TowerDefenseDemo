using GPC.Modules.Account.UI;
using GPC.Modules.Account.UI.Manager;

public class USDKAccountDidSetupUIListenerImpl : GPCDidSetupAccountUIListener
{
    public override void DidSetupUI(GPCBravoProfileManagerPanelBehaviour panel)
    {
        panel.SetHideBindingTypeIcon(true);
        panel.SetIsShowAccountSecurity(true);
        panel.SetIsShowClosingAccount(true);
    }
}
