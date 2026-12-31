using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace OreMiningGame
{
    public class ResultSceneController : MonoBehaviour
    {
        [Header("Result Texts (TMP)")]
        public TextMeshProUGUI resultCoalText;
        public TextMeshProUGUI resultIronText;
        public TextMeshProUGUI resultGoldOreText;
        public TextMeshProUGUI resultEarnedGoldText;
        public TextMeshProUGUI resultTotalGoldText;

        [Header("Buttons")]
        public Button openShopButton;
        public Button retryGameButton;
        public Button backToTitleButton;

        private void Awake()
        {
            if (openShopButton != null)
            {
                openShopButton.onClick.AddListener(() => OreMiningSessionState.LoadScene(OreMiningSceneNames.Shop));
            }
            if (retryGameButton != null)
            {
                retryGameButton.onClick.AddListener(() => OreMiningSessionState.LoadScene(OreMiningSceneNames.Game));
            }
            if (backToTitleButton != null)
            {
                backToTitleButton.onClick.AddListener(() => OreMiningSessionState.LoadScene(OreMiningSceneNames.Title));
            }
        }

        private void Start()
        {
            OreMiningSessionState.ApplyAudioSettings();
            RoundHarvestResult result = OreMiningSessionState.LastResult;
            PlayerUpgradeData upgrades = OreMiningSessionState.Upgrades;

            if (resultCoalText != null) resultCoalText.text = $"석탄 획득 : {result.coalCount}개";
            if (resultIronText != null) resultIronText.text = $"철광석 획득 : {result.ironCount}개";
            if (resultGoldOreText != null) resultGoldOreText.text = $"금광석 획득 : {result.goldOreCount}개";
            if (resultEarnedGoldText != null) resultEarnedGoldText.text = $"라운드 획득 골드 : +{result.earnedGold} G";
            if (resultTotalGoldText != null) resultTotalGoldText.text = $"총 보유 골드 : {upgrades.totalGold} G";
        }
    }
}
