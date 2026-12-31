using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace OreMiningGame
{
    public class ShopSceneController : MonoBehaviour
    {
        [Header("Shop Texts & Upgrade Buttons")]
        public TextMeshProUGUI shopGoldText;
        public TextMeshProUGUI durationUpgradeText;
        public Button buyDurationButton;
        public TextMeshProUGUI powerUpgradeText;
        public Button buyPowerButton;
        public TextMeshProUGUI rangeUpgradeText;
        public Button buyRangeButton;

        [Header("Navigation Buttons")]
        public Button nextRoundButton;
        public Button backToTitleButton;

        private void Awake()
        {
            if (buyDurationButton != null)
            {
                buyDurationButton.onClick.AddListener(BuyDurationUpgrade);
            }
            if (buyPowerButton != null)
            {
                buyPowerButton.onClick.AddListener(BuyPowerUpgrade);
            }
            if (buyRangeButton != null)
            {
                buyRangeButton.onClick.AddListener(BuyRangeUpgrade);
            }
            if (nextRoundButton != null)
            {
                nextRoundButton.onClick.AddListener(() => OreMiningSessionState.LoadScene(OreMiningSceneNames.Game));
            }
            if (backToTitleButton != null)
            {
                backToTitleButton.onClick.AddListener(() => OreMiningSessionState.LoadScene(OreMiningSceneNames.Title));
            }
        }

        private void Start()
        {
            OreMiningSessionState.ApplyAudioSettings();
            RefreshUI();
        }

        private void BuyDurationUpgrade()
        {
            PlayerUpgradeData upgrades = OreMiningSessionState.Upgrades;
            int cost = upgrades.DurationCost;
            if (upgrades.totalGold < cost)
            {
                return;
            }
            upgrades.totalGold -= cost;
            upgrades.durationLevel++;
            RefreshUI();
        }

        private void BuyPowerUpgrade()
        {
            PlayerUpgradeData upgrades = OreMiningSessionState.Upgrades;
            int cost = upgrades.PowerCost;
            if (upgrades.totalGold < cost)
            {
                return;
            }
            upgrades.totalGold -= cost;
            upgrades.powerLevel++;
            RefreshUI();
        }

        private void BuyRangeUpgrade()
        {
            PlayerUpgradeData upgrades = OreMiningSessionState.Upgrades;
            int cost = upgrades.RangeCost;
            if (upgrades.totalGold < cost)
            {
                return;
            }
            upgrades.totalGold -= cost;
            upgrades.rangeLevel++;
            RefreshUI();
        }

        private void RefreshUI()
        {
            PlayerUpgradeData upgrades = OreMiningSessionState.Upgrades;

            if (shopGoldText != null)
            {
                shopGoldText.text = $"보유 골드 : {upgrades.totalGold} G";
            }
            if (durationUpgradeText != null)
            {
                durationUpgradeText.text =
                    $"광질 시간 추가 Lv.{upgrades.durationLevel}\n현재 {upgrades.CurrentDuration:0}초 -> {upgrades.CurrentDuration + upgrades.durationStepSeconds:0}초 (비용 {upgrades.DurationCost} G)";
            }
            if (buyDurationButton != null)
            {
                buyDurationButton.interactable = upgrades.totalGold >= upgrades.DurationCost;
            }

            if (powerUpgradeText != null)
            {
                powerUpgradeText.text =
                    $"곡괭이 공격력 증가 Lv.{upgrades.powerLevel}\n현재 {upgrades.CurrentPower:0} -> {upgrades.CurrentPower + upgrades.powerStep:0} (비용 {upgrades.PowerCost} G)";
            }
            if (buyPowerButton != null)
            {
                buyPowerButton.interactable = upgrades.totalGold >= upgrades.PowerCost;
            }

            if (rangeUpgradeText != null)
            {
                rangeUpgradeText.text =
                    $"곡괭이 범위 증가 Lv.{upgrades.rangeLevel}\n현재 {upgrades.CurrentRange:0.00} -> {upgrades.CurrentRange + upgrades.rangeStep:0.00} (비용 {upgrades.RangeCost} G)";
            }
            if (buyRangeButton != null)
            {
                buyRangeButton.interactable = upgrades.totalGold >= upgrades.RangeCost;
            }
        }
    }
}
