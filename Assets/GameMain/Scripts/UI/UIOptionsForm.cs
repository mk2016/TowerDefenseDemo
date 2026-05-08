using System.Collections;
using System.Collections.Generic;
using GPC.Framework;
using GPC.Modules.AgreementSigning.VO;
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

        public GameObject tipsGO;
        public Button confirmButton;
        public Button cancelButton;
        public Button accountButton;
        public Button agreementButton;
        public Button privacyPolicyButton;

        private Language currentLanguage;
        private Language selectLanguage;

        protected override void OnInit(object userData)
        {
            base.OnInit(userData);

            backButton.onClick.AddListener(OnBackButtonClick);

            masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeSliderChange);
            sFXVolumeSlider.onValueChanged.AddListener(OnSFXVolumeSliderChange);
            musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeSliderChange);

            foreach (var item in languageToggle)
            {
                item.toggle.onValueChanged.AddListener((isOn) => OnLanguageToggleChange(isOn, item.language));
            }

            confirmButton.onClick.AddListener(OnConfirmButtonClick);
            cancelButton.onClick.AddListener(OnCancelButtonClick);
            accountButton.onClick.AddListener(OnAccountButtonClick);
            agreementButton.onClick.AddListener(OnAgreementButtonClick);
            privacyPolicyButton.onClick.AddListener(OnPrivacyPolicyButtonClick);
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

            // 协议按钮：从 SDK 获取多语言文案；文案为空时隐藏按钮
            var agreementText = KungfuInstance.Get().GetPreparedAgreementSigningUIV2().GetAgreementsEntranceInSettingButtonText();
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

        private void OnAccountButtonClick()
        {
            KungfuInstance.Get().GetPreparedAccountUI().ShowProfileManagementPanel();
        }

        private void OnAgreementButtonClick()
        {
            KungfuInstance.Get().GetPreparedAgreementSigningUIV2().ShowAssignedAgreements(
                new USDKShowAssignedAgreementsCallbackImpl(
                    inSetting =>
                    {
                        // 协议列表面板展示时触发
                    },
                    (error, inSetting, agree, disagree) =>
                    {
                        // 玩家在面板内重新签署完成（如欧盟协议更新），可在此处理业务逻辑
                    }
                )
            );
        }

        private void OnPrivacyPolicyButtonClick()
        {
            var agreement = KungfuInstance.Get().GetPreparedAgreementSigningUIV2().RestoreAgreement(GPCAgreementType.PrivacyPolicy);

            if (agreement == null || string.IsNullOrEmpty(agreement.URL))
                return;

            var webView = GPCWebViewKit.GetPreparedWebViewModule().CreateWebView(null, GPCWebViewNavigationBarStyle.Top);
            webView.ShowBackButton = true;
            webView.ShowCloseButton = true;
            webView.ShowNavigationBar = true;
            webView.LoadUrl(agreement.URL);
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


