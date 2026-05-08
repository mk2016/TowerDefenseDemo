using System;
using System.Collections.Generic;
using GPC.Core.Error;
using GPC.Modules.AgreementSigning.Delegate;
using GPC.Modules.AgreementSigning.VO;

namespace Flower
{
    /// <summary>
    /// 查看已签署协议的回调实现。
    ///
    ///   OnShowAssignedAgreements — 协议列表面板展示时触发
    ///   OnSigningFinished        — 玩家在面板内重新签署（如欧盟协议更新）完成时触发
    /// </summary>
    public class USDKShowAssignedAgreementsCallbackImpl : GPCShowAssignedAgreementsCallback
    {
        private readonly Action<GPCAgreementSigningInSetting> onShow;
        private readonly Action<GPCError, GPCAgreementSigningInSetting, List<string>, List<string>> onSigningFinished;

        public USDKShowAssignedAgreementsCallbackImpl(
            Action<GPCAgreementSigningInSetting> onShow,
            Action<GPCError, GPCAgreementSigningInSetting, List<string>, List<string>> onSigningFinished)
        {
            this.onShow = onShow;
            this.onSigningFinished = onSigningFinished;
        }

        public void OnShowAssignedAgreements(GPCAgreementSigningInSetting inSetting)
        {
            onShow?.Invoke(inSetting);
        }

        public void OnSigningFinished(GPCError error, GPCAgreementSigningInSetting inSetting, List<string> agree, List<string> disagree)
        {
            onSigningFinished?.Invoke(error, inSetting, agree, disagree);
        }
    }
}