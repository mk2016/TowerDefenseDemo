using GPC.Framework.Listener;
using GPC.Framework.VO;
using GPC.Modules.AppConf.VO;

public delegate void USDKAppConfListenerDelegate(bool success, GPCPrimaryAppConf appConf, GPCEasternStandardTime serverTime);

public class USDKAppConfListenerImpl : GPCAppConfListener
{
    private readonly USDKAppConfListenerDelegate appConfListenerDelegate;

    public USDKAppConfListenerImpl(USDKAppConfListenerDelegate appConfListenerDelegate)
    {
        this.appConfListenerDelegate = appConfListenerDelegate;
    }

    public void OnInitialized(GPCPrimaryAppConf primaryConfig, GPCEasternStandardTime serverTime)
    {
        appConfListenerDelegate?.Invoke(true, primaryConfig, serverTime);
    }

    public void OnFailback(GPCPrimaryAppConfBackup primaryConfigBackup, GPCEasternStandardTime serverTime)
    {
        appConfListenerDelegate?.Invoke(false, primaryConfigBackup?.appconf, serverTime);
    }
}
