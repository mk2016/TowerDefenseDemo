using System;
using System.Collections.Generic;
using GPC.Core.Error;
using GPC.Framework.VO;
using GPC.Modules.AgreementSigning.Delegate;
using GPC.Modules.AgreementSigning.VO;

public class USDKAgreementSigningCallbackImpl : GPCAgreementSigningCallbackV2
{
    private readonly Action<GPCAgreementSigningStatus, List<string>, List<string>> onShow;
    private readonly Action onContinue;

    public USDKAgreementSigningCallbackImpl(
        Action<GPCAgreementSigningStatus, List<string>, List<string>> onShow,
        Action onContinue)
    {
        this.onShow = onShow;
        this.onContinue = onContinue;
    }

    // 协议 UI 展示时 → 处理广告 SDK 授权（接入 PeapodSDK 时必须在此调用）
    public void OnShowAgreementsToSign(GPCAgreementSigningStatus status,
        List<string> agree, List<string> disagree)
        => onShow?.Invoke(status, agree, disagree);

    // 签署完成 → 继续 AppConf 流程
    public void OnSigningFinished(GPCError error, GPCAgreementSigningStatus status,
        List<string> agree, List<string> disagree)
        => onContinue?.Invoke();

    // 之前已签署 → 继续 AppConf 流程
    public void OnSignedInThePast(GPCError error, GPCAgreementSigningStatus status,
        List<string> agree, List<string> disagree)
        => onContinue?.Invoke();
}