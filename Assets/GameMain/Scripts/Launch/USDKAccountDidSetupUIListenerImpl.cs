using GPC.Modules.Account.UI;
using GPC.Modules.Account.UI.Manager;

namespace Flower
{
    /// <summary>
    /// 账号管理面板初始化完成监听器。
    /// 在面板展示前，控制功能按钮的显示/隐藏。
    /// </summary>
    public class USDKAccountDidSetupUIListenerImpl : GPCDidSetupAccountUIListener
    {
        public override void DidSetupUI(GPCBravoProfileManagerPanelBehaviour panel)
        {
            // 隐藏登录类型图标（默认不显示）
            panel.SetHideBindingTypeIcon(true);

            // 显示已登录设备管理按钮
            panel.SetIsShowAccountSecurity(true);

            // 显示账号删除按钮
            panel.SetIsShowClosingAccount(true);
        }
    }
}
