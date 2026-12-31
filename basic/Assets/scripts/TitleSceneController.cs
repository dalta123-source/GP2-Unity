using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace OreMiningGame
{
    public class TitleSceneController : MonoBehaviour
    {
        [Header("Panels")]
        public GameObject titlePanel;
        public GameObject settingsPanel;

        [Header("Title Buttons")]
        public Button startButton;
        public Button openSettingsButton;

        [Header("Settings Controls")]
        public Slider volumeSlider;
        public TextMeshProUGUI volumeValueText;
        public Toggle rangeRingToggle;
        public Toggle screenShakeToggle;
        public Button closeSettingsButton;

        private void Awake()
        {
            if (startButton != null)
            {
                startButton.onClick.AddListener(HandleStartClicked);
            }
            if (openSettingsButton != null)
            {
                openSettingsButton.onClick.AddListener(OpenSettings);
            }
            if (closeSettingsButton != null)
            {
                closeSettingsButton.onClick.AddListener(CloseSettings);
            }
            if (volumeSlider != null)
            {
                volumeSlider.onValueChanged.AddListener(HandleVolumeChanged);
            }
            if (rangeRingToggle != null)
            {
                rangeRingToggle.onValueChanged.AddListener(HandleRangeRingChanged);
            }
            if (screenShakeToggle != null)
            {
                screenShakeToggle.onValueChanged.AddListener(HandleScreenShakeChanged);
            }
        }

        private void Start()
        {
            OreMiningSessionState.ApplyAudioSettings();
            SyncSettingsUI();
            if (titlePanel != null) titlePanel.SetActive(true);
            if (settingsPanel != null) settingsPanel.SetActive(false);
        }

        private void HandleStartClicked()
        {
            OreMiningSessionState.LoadScene(OreMiningSceneNames.Game);
        }

        private void OpenSettings()
        {
            SyncSettingsUI();
            if (titlePanel != null) titlePanel.SetActive(false);
            if (settingsPanel != null) settingsPanel.SetActive(true);
        }

        private void CloseSettings()
        {
            if (settingsPanel != null) settingsPanel.SetActive(false);
            if (titlePanel != null) titlePanel.SetActive(true);
        }

        private void HandleVolumeChanged(float value)
        {
            OreMiningSessionState.Settings.masterVolume = Mathf.Clamp01(value);
            OreMiningSessionState.ApplyAudioSettings();
            SyncSettingsUI();
        }

        private void HandleRangeRingChanged(bool isOn)
        {
            OreMiningSessionState.Settings.showHitRangeCircle = isOn;
            SyncSettingsUI();
        }

        private void HandleScreenShakeChanged(bool isOn)
        {
            OreMiningSessionState.Settings.screenShake = isOn;
            SyncSettingsUI();
        }

        private void SyncSettingsUI()
        {
            GameSettingsData settings = OreMiningSessionState.Settings;
            if (volumeSlider != null)
            {
                volumeSlider.SetValueWithoutNotify(settings.masterVolume);
            }
            if (volumeValueText != null)
            {
                volumeValueText.text = $"{Mathf.RoundToInt(settings.masterVolume * 100f)}%";
            }
            if (rangeRingToggle != null)
            {
                rangeRingToggle.SetIsOnWithoutNotify(settings.showHitRangeCircle);
            }
            if (screenShakeToggle != null)
            {
                screenShakeToggle.SetIsOnWithoutNotify(settings.screenShake);
            }
        }
    }
}
