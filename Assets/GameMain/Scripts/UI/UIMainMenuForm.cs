using GPC.Modules.Operations;
using GPC.Modules.PlayerRelationship.VO;
using UnityEngine.UI;
using UnityGameFramework.Runtime;

namespace Flower
{
    public class UIMainMenuForm : UGuiFormEx
    {
        public Button levelSelectButton;
        public Button optionButton;
        public Button quitButton;

        protected override void OnInit(object userData)
        {
            base.OnInit(userData);

            levelSelectButton.onClick.AddListener(OnLevelSelectButtonClick);
            optionButton.onClick.AddListener(OnOptionButtonClick);
            quitButton.onClick.AddListener(OnQuitButtonClick);
        }

        protected override void OnOpen(object userData)
        {
            base.OnOpen(userData);

            // 注册 NoticeHub 监听，缓存玩家关系管理弹窗数据
            GPCOperationsKit.Get().GetNoticeHub().InitUserNoticeRefreshListener((error, isCache, userNoticeResult) =>
            {
                // 有错误或为缓存数据时不处理，玩家关系管理必须使用线上数据
                if (!error.IsSuccess() || isCache) return;

                var scene = userNoticeResult.GetUserNoticeByScene("player_relationship");
                if (scene == null) return;

                var panel = GPCPlayerRelationshipPanel.CreateFromRawNotice(scene.Raw);
                if (panel == null) return;

                PlayerRelationshipCache.Panel = panel;
            });

            GPCOperationsKit.Get().GetNoticeHub().TriggerUserNoticeRefresh();
        }

        protected override void OnClose(bool isShutdown, object userData)
        {
            base.OnClose(isShutdown, userData);
        }

        private void OnLevelSelectButtonClick()
        {
            GameEntry.Sound.PlaySound(EnumSound.ui_sound_forward);
            GameEntry.UI.OpenUIForm(EnumUIForm.UILevelSelectForm);
        }

        private void OnOptionButtonClick()
        {
            GameEntry.Sound.PlaySound(EnumSound.ui_sound_forward);
            GameEntry.UI.OpenUIForm(EnumUIForm.UIOptionsForm);
        }

        private void OnQuitButtonClick()
        {
            UnityGameFramework.Runtime.GameEntry.Shutdown(ShutdownType.Quit);
        }

    }
}


