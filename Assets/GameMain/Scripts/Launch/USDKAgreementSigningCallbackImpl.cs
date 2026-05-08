using System;
using System.Collections.Generic;
using GPC.Core.Error;
using GPC.Modules.AgreementSigning.Delegate;
using GPC.Modules.AgreementSigning.VO;

namespace Flower
{
    /// <summary>
    /// 协议签署回调实现（V2 UI 组件接入方式）。
    ///
    /// 三个回调说明：
    ///   OnShowAgreementsToSign  — 协议 UI 展示时触发（此时初始化广告 SDK / PeapodSDK）
    ///   OnSigningFinished       — 玩家刚完成签署时触发
    ///   OnSignedInThePast       — 玩家之前已签署（或出错当作已签署处理）时触发
    ///
    /// OnSigningFinished 和 OnSignedInThePast 都表示"协议已处理完毕"，
    /// 两者都应继续加载 AppConf 流程。
    /// </summary>
    public class USDKAgreementSigningCallbackImpl : GPCAgreementSigningCallbackV2
    {
        private readonly Action<GPCAgreementSigningStatus, List<string>, List<string>> onShow;
        private readonly Action<GPCError, GPCAgreementSigningStatus, List<string>, List<string>> onContinue;

        public USDKAgreementSigningCallbackImpl(Action<GPCAgreementSigningStatus, List<string>, List<string>> onShow, 
            Action<GPCError, GPCAgreementSigningStatus, List<string>, List<string>> onContinue)
        {
            this.onShow = onShow;
            this.onContinue = onContinue;
        }

        public void OnShowAgreementsToSign(GPCAgreementSigningStatus status, List<string> agree, List<string> disagree)
        {
            onShow?.Invoke(status, agree, disagree);
        }

        public void OnSigningFinished(GPCError error, GPCAgreementSigningStatus status, List<string> agree, List<string> disagree)
        {
            onContinue?.Invoke(error, status, agree, disagree);
        }

        public void OnSignedInThePast(GPCError error, GPCAgreementSigningStatus status, List<string> agree, List<string> disagree)
        {
            onContinue?.Invoke(error, status, agree, disagree);
        }
    }
}
