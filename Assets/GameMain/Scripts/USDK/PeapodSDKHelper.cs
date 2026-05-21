using System.Collections.Generic;
using GPC.Modules.Account;
using GPC.Peapod.Module.Base;
using GPC.Modules.Account.VO;

namespace Flower
{
    public static class PeapodSDKHelper
    {
        // AppsFlyer DevKey 从 Apollo 资源 ID:42 获取，Apple ID 从 Apollo 资源 ID:25 获取
        private const string AppsFlyerDevKey = "WEYqZmRBi6ZmFww2esj28Y";
        private const string AppleId = "1566707397";

        public static void InitPeapodSDK(string gameId)
        {
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
            PeapodSDK.GeneralEventSender.SetIsDebug(true); // 正式发包时改为 false

            PeapodSDK.GeneralEventSender.UnInitialize();

            // PeapodSDK.GeneralEventSender.AttachVendor(new GPCADVendorAppsflyer()());
            // PeapodSDK.GeneralEventSender.AttachVendor(new GPCADVendorFirebase());
            //
            // // AppsFlyer DevKey 从 Apollo 资源 ID:42 获取，Apple ID 从 Apollo 资源 ID:25 获取
            // var appsflyer = new GPCADVendorAppsflyer(AppsFlyerDevKey, AppleId);
            // PeapodSDK.GeneralEventSender.AttachVendor(appsflyer);

            // 设置最低上报系统版本
            PeapodSDK.GeneralEventSender.ExposeFromiOSVersion(10);
            PeapodSDK.GeneralEventSender.ExposeFromAndroidVersion(6);

            PeapodSDK.GeneralEventSender.Initialize(gameId);
#endif
        }

        public static void SetGPCUserConsent(string userRegion, List<string> agree, List<string> disagree)
        {
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
            PeapodSDK.GeneralEventSender.SetGPCUserConsent(userRegion, agree, disagree);
#endif
        }

        public static void SendGeneralEvents(GPCSession session)
        {
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
            var player = new GPCPlayer(session.GetUserId());
            PeapodSDK.GeneralEventSender.SendGeneralEvents(
                player,
                loginType: session.GetLoginType().Name,
                isNewestUser: session.IsAccountNewlyCreated());
#endif
        }

        public static void TrackUninstall()
        {
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
            PeapodSDK.GeneralEventSender.TrackUninstall();
#endif
        }
    }
}
