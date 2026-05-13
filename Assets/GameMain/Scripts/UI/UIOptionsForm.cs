using GPC.Framework;
using GPC.Modules.AgreementSigning.VO;
using GPC.Modules.PlayerRelationship;
using GPC.Modules.PlayerRelationship.VO;
using GPC.Modules.Survey;
using GPC.Modules.WebView;
using GPC.Modules.WebView.GameWebView;
using UnityEngine;
using UnityEngine.UI;
using UnityGameFramework.Runtime;
using GameFramework.Localization;

namespace Flower
{
    public class UIOptionsForm : UGuiFormEx
    {
        [System.Serializable]
        public class ToggleLanguage
        {
            public Language language;
            public Toggle toggle;
        }


        public Slider masterVolumeSlider;
        public Slider sFXVolumeSlider;
        public Slider musicVolumeSlider;

        public ToggleLanguage[] languageToggle;

        public Button backButton;
        public Button accountButton;
        public Button agreementButton;
        public Button privateAgreeButton;
        public Button appRatingAgreeButton;
        public Button surveyButton;
        public Button relationshipButton;

        public GameObject tipsGO;
        public Button confirmButton;
        public Button cancelButton;

        private Language currentLanguage;
        private Language selectLanguage;

        protected override void OnInit(object userData)
        {
            base.OnInit(userData);

            backButton.onClick.AddListener(OnBackButtonClick);
            accountButton.onClick.AddListener(OnAccountButtonClick);
            agreementButton.onClick.AddListener(OnAgreementButtonClick);
            privateAgreeButton.onClick.AddListener(OnPrivacyPolicyButtonClick);
            appRatingAgreeButton.onClick.AddListener(OnAppRatingButtonClick);
            surveyButton.onClick.AddListener(OnSurveyButtonClick);
            relationshipButton.onClick.AddListener(OnRelationshipButtonClick);

            masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeSliderChange);
            sFXVolumeSlider.onValueChanged.AddListener(OnSFXVolumeSliderChange);
            musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeSliderChange);

            foreach (var item in languageToggle)
            {
                item.toggle.onValueChanged.AddListener((isOn) => OnLanguageToggleChange(isOn, item.language));
            }

            confirmButton.onClick.AddListener(OnConfirmButtonClick);
            cancelButton.onClick.AddListener(OnCancelButtonClick);
        }

        protected override void OnOpen(object userData)
        {
            base.OnOpen(userData);

            masterVolumeSlider.value = GameEntry.Sound.GetVolume("Music");
            sFXVolumeSlider.value = GameEntry.Sound.GetVolume("SFX");
            musicVolumeSlider.value = GameEntry.Sound.GetVolume("SFX/UI");

            currentLanguage = (Language)GameEntry.Setting.GetInt(Constant.Setting.Language, (int)Language.English);
            selectLanguage = currentLanguage;

            foreach (var item in languageToggle)
            {
                item.toggle.isOn = item.language == currentLanguage;
            }

            tipsGO.SetActive(false);

            // 协议按钮文案由 SDK 控制，文案为空时隐藏按钮
            var agreementText = Kungfu.ShareInstance
                .GetPreparedAgreementSigningUIV2()
                .GetAgreementsEntranceInSettingButtonText();
            if (string.IsNullOrEmpty(agreementText))
            {
                agreementButton.gameObject.SetActive(false);
            }
            else
            {
                agreementButton.gameObject.SetActive(true);
                agreementButton.GetComponentInChildren<Text>().text = agreementText;
            }
        }

        protected override void OnClose(bool isShutdown, object userData)
        {
            base.OnClose(isShutdown, userData);
        }

        private void OnBackButtonClick()
        {
            GameEntry.Sound.PlaySound(EnumSound.ui_sound_back);
            Close();
        }

        private void OnAccountButtonClick()
        {
            Kungfu.ShareInstance.GetPreparedAccountUI().ShowProfileManagementPanel();
        }

        private void OnAgreementButtonClick()
        {
            Kungfu.ShareInstance.GetPreparedAgreementSigningUIV2().ShowAssignedAgreements(
                new USDKShowAssignedAgreementsCallbackImpl(
                    inSetting => { },
                    (error, inSetting, agree, disagree) => { }
                )
            );
        }

        private void OnPrivacyPolicyButtonClick()
        {
            var agreement = Kungfu.ShareInstance.GetPreparedAgreementSigningUIV2().RestoreAgreement(GPCAgreementType.PrivacyPolicy);

            if (agreement == null || string.IsNullOrEmpty(agreement.URL))
                return;

            var webView = GPCWebViewKit.GetPreparedWebViewModule().CreateWebView(null, GPCWebViewNavigationBarStyle.Top);
            webView.ShowBackButton = true;
            webView.ShowCloseButton = true;
            webView.ShowNavigationBar = true;
            webView.LoadUrl(agreement.URL);
        }

        private void OnAppRatingButtonClick()
        {
            Kungfu.ShareInstance.PrepareBravoAppRatingUI(prepareError =>
            {
                var appRatingUI = Kungfu.ShareInstance.GetPreparedAppRatingUI();
                appRatingUI.SetAppRatingUiActionDelegate(new USDKAppRatingUIActionDelegateImpl());
                appRatingUI.RequestReview((error, status) =>
                {
                    Debug.Log($"RequestReview callback, error: {error.GetReadableUniqueCode()}, status: {status}");
                });
            });
        }

        private void OnSurveyButtonClick()
        {
            // surveyKey 由运营通过阿波罗后台提供
            const string surveyKey = "YOUR_SURVEY_KEY";
            Kungfu.ShareInstance.GetPreparedSurvey().Show(surveyKey, false, true, result =>
            {
                if (result == GPCSurveyResult.Complete)
                {
                    // 玩家完成问卷，如有奖励在此发放
                }
                else if (result == GPCSurveyResult.NextTime)
                {
                    // 玩家选择「下次再说」，再次触发时机由游戏控制
                }
                else if (result == GPCSurveyResult.Quit)
                {
                    // 玩家中途退出，再次触发时机由游戏控制
                }
                else if (result == GPCSurveyResult.Error)
                {
                    Debug.LogError("打开问卷失败，获取 SSO token 失败");
                }
            });
        }

        private void OnRelationshipButtonClick()
        {
            var panel = PlayerRelationshipCache.Panel;
            if (panel == null) return;

            Kungfu.ShareInstance.GetPlayerRelationshipUI()
                .ShowPlayerRelationshipPanel((GPCPlayerRelationshipPanel)panel, () =>
                {
                    PlayerRelationshipCache.Panel = null;
                });
        }

        private void OnMasterVolumeSliderChange(float value)
        {
            GameEntry.Sound.SetVolume("Music", value);
        }

        private void OnSFXVolumeSliderChange(float value)
        {
            GameEntry.Sound.SetVolume("SFX", value);
        }

        private void OnMusicVolumeSliderChange(float value)
        {
            GameEntry.Sound.SetVolume("SFX/UI", value);
        }


        private void OnLanguageToggleChange(bool isOn, Language language)
        {
            if (!isOn)
                return;

            selectLanguage = language;
            tipsGO.SetActive(language != currentLanguage);
        }

        private void OnConfirmButtonClick()
        {
            GameEntry.Setting.SetInt(Constant.Setting.Language, (int)selectLanguage);
            GameEntry.Setting.Save();

            GameEntry.Sound.PlaySound(EnumSound.ui_sound_forward);
            UnityGameFramework.Runtime.GameEntry.Shutdown(ShutdownType.Restart);
        }

        private void OnCancelButtonClick()
        {
            GameEntry.Sound.PlaySound(EnumSound.ui_sound_back);
            CancelLanguageChange();
            tipsGO.SetActive(false);
        }

        private void CancelLanguageChange()
        {
            foreach (var item in languageToggle)
            {
                item.toggle.isOn = item.language == currentLanguage;
            }

            selectLanguage = currentLanguage;
        }

    }
}


