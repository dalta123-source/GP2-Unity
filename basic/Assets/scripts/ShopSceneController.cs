using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MiningForge
{
    public sealed class ShopSceneController : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TMP_Text shopStatusText;
        [SerializeField] private TMP_Text feedbackText;

        [Header("Sell & Tool Upgrade Buttons")]
        [SerializeField] private Button sellAllButton;
        [SerializeField] private Button upgradePickaxeButton;
        [SerializeField] private Button upgradeTimeButton;
        [SerializeField] private Button upgradeMultiDropButton;

        [Header("Recipe Unlock Buttons")]
        [SerializeField] private Button unlockIronBladeButton;
        [SerializeField] private Button unlockGemRingButton;
        [SerializeField] private Button unlockRoyalAmuletButton;

        [Header("Navigation Buttons")]
        [SerializeField] private Button playAgainButton;
        [SerializeField] private Button backToTitleButton;

        private void Awake()
        {
            MiningForgeBootstrap.EnsureInitialized();

            if (sellAllButton != null) sellAllButton.onClick.AddListener(HandleSellAll);
            if (upgradePickaxeButton != null) upgradePickaxeButton.onClick.AddListener(HandleUpgradePickaxe);
            if (upgradeTimeButton != null) upgradeTimeButton.onClick.AddListener(HandleUpgradeTime);
            if (upgradeMultiDropButton != null) upgradeMultiDropButton.onClick.AddListener(HandleUpgradeMultiDrop);

            if (unlockIronBladeButton != null) unlockIronBladeButton.onClick.AddListener(() => HandleUnlockRecipe("iron_blade"));
            if (unlockGemRingButton != null) unlockGemRingButton.onClick.AddListener(() => HandleUnlockRecipe("gem_ring"));
            if (unlockRoyalAmuletButton != null) unlockRoyalAmuletButton.onClick.AddListener(() => HandleUnlockRecipe("royal_amulet"));

            if (playAgainButton != null)
            {
                playAgainButton.onClick.AddListener(() =>
                {
                    MiningForgeBootstrap.BeginNewSession();
                    SceneManager.LoadScene(MiningForgeBootstrap.PlaySceneName);
                });
            }

            if (backToTitleButton != null) backToTitleButton.onClick.AddListener(() => SceneManager.LoadScene(MiningForgeBootstrap.TitleSceneName));
            RefreshShop();
        }

        private void HandleSellAll()
        {
            int gained = MiningForgeBootstrap.SellAllCrafted();
            SetFeedback(gained > 0 ? $"제작품 판매 완료! +{gained} G" : "판매할 제작품이 없습니다.");
            RefreshShop();
        }

        private void HandleUpgradePickaxe()
        {
            bool ok = MiningForgeBootstrap.TryUpgradePickaxe();
            SetFeedback(ok ? $"곡괭이 강화 완료! Lv.{MiningForgeBootstrap.PickaxeLevel}" : "골드가 부족합니다.");
            RefreshShop();
        }

        private void HandleUpgradeTime()
        {
            bool ok = MiningForgeBootstrap.TryUpgradeTime();
            SetFeedback(ok ? $"채굴 시간 연장 완료! Lv.{MiningForgeBootstrap.TimeUpgradeLevel}" : "골드가 부족합니다.");
            RefreshShop();
        }

        private void HandleUpgradeMultiDrop()
        {
            bool ok = MiningForgeBootstrap.TryUpgradeMultiDrop();
            SetFeedback(ok ? $"추가 채굴 강화 완료! Lv.{MiningForgeBootstrap.MultiDropLevel}" : "골드가 부족합니다.");
            RefreshShop();
        }

        private void HandleUnlockRecipe(string recipeId)
        {
            CraftRecipe recipe = MiningForgeBootstrap.FindRecipe(recipeId);
            if (recipe == null)
            {
                return;
            }

            if (MiningForgeBootstrap.IsRecipeUnlocked(recipeId))
            {
                SetFeedback($"{recipe.DisplayName} 레시피는 이미 해금되어 있습니다.");
                return;
            }

            bool ok = MiningForgeBootstrap.TryUnlockRecipe(recipeId);
            SetFeedback(ok ? $"레시피 구매 완료: {recipe.DisplayName}" : $"골드 부족 (필요: {recipe.UnlockPrice} G)");
            RefreshShop();
        }

        private void RefreshShop()
        {
            if (shopStatusText == null)
            {
                return;
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"보유 골드: {MiningForgeBootstrap.Gold} G");
            sb.AppendLine(
                $"도구 강화 - 곡괭이 Lv.{MiningForgeBootstrap.PickaxeLevel} ({MiningForgeBootstrap.GetPickaxeUpgradeCost()} G) | " +
                $"시간 Lv.{MiningForgeBootstrap.TimeUpgradeLevel} ({MiningForgeBootstrap.GetTimeUpgradeCost()} G) | " +
                $"추가채굴 Lv.{MiningForgeBootstrap.MultiDropLevel} ({MiningForgeBootstrap.GetMultiDropUpgradeCost()} G)");
            sb.Append(
                $"레시피 - 강철 장검:{(MiningForgeBootstrap.IsRecipeUnlocked("iron_blade") ? "해금" : "120G")} | " +
                $"보석 반지:{(MiningForgeBootstrap.IsRecipeUnlocked("gem_ring") ? "해금" : "90G")} | " +
                $"심연 목걸이:{(MiningForgeBootstrap.IsRecipeUnlocked("royal_amulet") ? "해금" : "240G")}");
            shopStatusText.text = sb.ToString();
        }

        private void SetFeedback(string message)
        {
            if (feedbackText != null)
            {
                feedbackText.text = message;
            }
        }
    }
}
