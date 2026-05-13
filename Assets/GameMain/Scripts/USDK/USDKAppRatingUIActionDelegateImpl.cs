using GPC.Modules.AppRating.UI;

namespace Flower
{
    public class USDKAppRatingUIActionDelegateImpl : GPCAppRatingUIActionDelegate
    {
        // 玩家点击「喜欢」后触发，可在此上报埋点
        public void OnLike() { }

        // 玩家点击「不喜欢」后触发，可在此上报埋点
        public void OnDislike() { }

        // 玩家确认前往应用商店评分时触发
        public void OnInStoreRating() { }

        // 玩家成功提交反馈后触发
        public void OnFeedbackSubmitted() { }

        // 玩家反馈提交失败后触发
        public void OnFeedbackSubmittingFailed() { }
    }
}