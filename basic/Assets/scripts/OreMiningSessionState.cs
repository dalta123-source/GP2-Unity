using UnityEngine;
using UnityEngine.SceneManagement;

namespace OreMiningGame
{
    public static class OreMiningSceneNames
    {
        public const string Title = "TitleScene";
        public const string Game = "GameScene";
        public const string Result = "ResultScene";
        public const string Shop = "ShopScene";
    }

    public static class OreMiningSessionState
    {
        public static GameSettingsData Settings { get; } = new GameSettingsData();
        public static PlayerUpgradeData Upgrades { get; } = new PlayerUpgradeData();
        public static RoundHarvestResult LastResult { get; } = new RoundHarvestResult();

        public static void ApplyAudioSettings()
        {
            AudioListener.volume = Mathf.Clamp01(Settings.masterVolume);
        }

        public static void LoadScene(string sceneName)
        {
            ApplyAudioSettings();
            SceneManager.LoadScene(sceneName);
        }
    }
}
