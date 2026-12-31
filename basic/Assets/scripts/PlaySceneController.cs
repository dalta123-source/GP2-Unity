using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MiningForge
{
    public sealed class PlaySceneController : MonoBehaviour
    {
        [Header("Session Design Values")]
        [SerializeField] private float baseDurationSeconds = 45f;
        [SerializeField] private float bonusSecondsPerLevel = 8f;
        [SerializeField] private int baseOreHp = 3;
        [SerializeField] private int coalMineOreHp = 5;
        [SerializeField, Range(0f, 1f)] private float gemDropChanceInCoalMine = 0.28f;

        [Header("Header UI")]
        [SerializeField] private TMP_Text zoneTitleText;
        [SerializeField] private TMP_Text timerText;
        [SerializeField] private TMP_Text statusText;
        [SerializeField] private TMP_Text logText;

        [Header("Zone Buttons (동굴 -> 탄광 -> 대장간)")]
        [SerializeField] private Button caveZoneButton;
        [SerializeField] private Button coalMineZoneButton;
        [SerializeField] private Button forgeZoneButton;
        [SerializeField] private Button finishRunButton;

        [Header("Forge Crafting & Selling Buttons")]
        [SerializeField] private GameObject forgePanel;
        [SerializeField] private Button craftCopperDaggerButton;
        [SerializeField] private Button craftIronBladeButton;
        [SerializeField] private Button craftGemRingButton;
        [SerializeField] private Button craftRoyalAmuletButton;
        [SerializeField] private Button sellAllCraftedButton;

        private InputAction _mineClickAction;
        private PlayZone _currentZone = PlayZone.Cave;
        private float _remainingTime;
        private int _currentVeinHp;

        private void Awake()
        {
            MiningForgeBootstrap.EnsureInitialized();

            _mineClickAction = new InputAction(
                name: "MineLeftClick",
                type: InputActionType.Button,
                binding: "<Mouse>/leftButton");
            _mineClickAction.performed += OnMineLeftClickPerformed;

            if (caveZoneButton != null) caveZoneButton.onClick.AddListener(() => SwitchZone(PlayZone.Cave));
            if (coalMineZoneButton != null) coalMineZoneButton.onClick.AddListener(() => SwitchZone(PlayZone.CoalMine));
            if (forgeZoneButton != null) forgeZoneButton.onClick.AddListener(() => SwitchZone(PlayZone.Forge));
            if (finishRunButton != null) finishRunButton.onClick.AddListener(GoToResultScene);

            if (craftCopperDaggerButton != null) craftCopperDaggerButton.onClick.AddListener(() => TryCraftRecipe("copper_dagger"));
            if (craftIronBladeButton != null) craftIronBladeButton.onClick.AddListener(() => TryCraftRecipe("iron_blade"));
            if (craftGemRingButton != null) craftGemRingButton.onClick.AddListener(() => TryCraftRecipe("gem_ring"));
            if (craftRoyalAmuletButton != null) craftRoyalAmuletButton.onClick.AddListener(() => TryCraftRecipe("royal_amulet"));
            if (sellAllCraftedButton != null) sellAllCraftedButton.onClick.AddListener(SellCraftedInForge);

            _remainingTime = baseDurationSeconds + (MiningForgeBootstrap.TimeUpgradeLevel - 1) * bonusSecondsPerLevel;
            SwitchZone(PlayZone.Cave);
            SetLog("화면 빈 곳을 좌클릭해 광석을 캐세요. 동굴 -> 탄광 -> 대장간 순서로 이동할 수 있습니다.");
        }

        private void OnEnable()
        {
            _mineClickAction?.Enable();
        }

        private void OnDisable()
        {
            _mineClickAction?.Disable();
        }

        private void OnDestroy()
        {
            if (_mineClickAction != null)
            {
                _mineClickAction.performed -= OnMineLeftClickPerformed;
                _mineClickAction.Dispose();
                _mineClickAction = null;
            }
        }

        private void Update()
        {
            _remainingTime -= Time.deltaTime;
            if (_remainingTime <= 0f)
            {
                _remainingTime = 0f;
                GoToResultScene();
                return;
            }

            if (timerText != null)
            {
                timerText.text = $"남은 시간: {_remainingTime:F1}초";
            }
        }

        private void OnMineLeftClickPerformed(InputAction.CallbackContext context)
        {
            if (_currentZone == PlayZone.Forge)
            {
                return;
            }

            // UI 버튼 위 클릭은 채굴 입력으로 처리하지 않음
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            int power = MiningForgeBootstrap.PickaxeLevel;
            _currentVeinHp -= power;
            if (_currentVeinHp > 0)
            {
                SetLog($"곡괭이 타격! (-{power}) 남은 광맥 내구도: {_currentVeinHp}");
                RefreshUI();
                return;
            }

            OreKind dropped = RollZoneOre(_currentZone);
            int amount = 1 + (MiningForgeBootstrap.MultiDropLevel - 1);
            MiningForgeBootstrap.RegisterMineHit(dropped, amount);
            ResetVeinHp();
            SetLog($"[{MiningForgeBootstrap.GetZoneKoreanName(_currentZone)}] {MiningForgeBootstrap.GetOreKoreanName(dropped)} x{amount} 획득!");
            RefreshUI();
        }

        private OreKind RollZoneOre(PlayZone zone)
        {
            float roll = Random.value;
            if (zone == PlayZone.Cave)
            {
                return roll < 0.55f ? OreKind.Stone : OreKind.Copper;
            }

            if (roll < gemDropChanceInCoalMine)
            {
                return OreKind.Gem;
            }

            return roll < 0.65f ? OreKind.Coal : OreKind.Iron;
        }

        private void SwitchZone(PlayZone nextZone)
        {
            _currentZone = nextZone;
            ResetVeinHp();
            if (forgePanel != null)
            {
                forgePanel.SetActive(_currentZone == PlayZone.Forge);
            }

            SetLog($"구역 이동: {MiningForgeBootstrap.GetZoneKoreanName(_currentZone)}");
            RefreshUI();
        }

        private void ResetVeinHp()
        {
            _currentVeinHp = _currentZone == PlayZone.CoalMine ? coalMineOreHp : baseOreHp;
        }

        private void TryCraftRecipe(string recipeId)
        {
            CraftRecipe recipe = MiningForgeBootstrap.FindRecipe(recipeId);
            if (recipe == null)
            {
                return;
            }

            if (!MiningForgeBootstrap.IsRecipeUnlocked(recipeId))
            {
                SetLog($"{recipe.DisplayName} 레시피가 잠겨 있습니다. 상점에서 구매하세요.");
                return;
            }

            if (MiningForgeBootstrap.TryCraft(recipeId))
            {
                string typeLabel = recipe.Kind == CraftKind.Weapon ? "무기" : "장신구";
                SetLog($"[{typeLabel} 제작] {recipe.DisplayName} 1개 완성! (판매가 {recipe.SellPrice} G)");
            }
            else
            {
                SetLog($"재료 부족: {MiningForgeBootstrap.GetOreKoreanName(recipe.PrimaryOre)} {recipe.PrimaryCost}, {MiningForgeBootstrap.GetOreKoreanName(recipe.SecondaryOre)} {recipe.SecondaryCost}");
            }

            RefreshUI();
        }

        private void SellCraftedInForge()
        {
            int gained = MiningForgeBootstrap.SellAllCrafted();
            SetLog(gained > 0 ? $"제작품 일괄 판매 완료! +{gained} G" : "판매할 무기/장신구가 없습니다.");
            RefreshUI();
        }

        private void GoToResultScene()
        {
            SceneManager.LoadScene(MiningForgeBootstrap.ResultSceneName);
        }

        private void RefreshUI()
        {
            if (zoneTitleText != null)
            {
                zoneTitleText.text = $"현재 구역: {MiningForgeBootstrap.GetZoneKoreanName(_currentZone)} (동굴 - 탄광 - 대장간)";
            }

            if (statusText != null)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine($"보유 골드: {MiningForgeBootstrap.Gold} G | 광맥 HP: {_currentVeinHp} | 곡괭이 공격력: {MiningForgeBootstrap.PickaxeLevel}");
                sb.AppendLine(
                    $"돌: {MiningForgeBootstrap.GetOreCount(OreKind.Stone)}  " +
                    $"구리: {MiningForgeBootstrap.GetOreCount(OreKind.Copper)}  " +
                    $"석탄: {MiningForgeBootstrap.GetOreCount(OreKind.Coal)}  " +
                    $"철광석: {MiningForgeBootstrap.GetOreCount(OreKind.Iron)}  " +
                    $"보석: {MiningForgeBootstrap.GetOreCount(OreKind.Gem)}");
                sb.Append(
                    $"보유 제작품 - 단검:{MiningForgeBootstrap.GetCraftedCount("copper_dagger")} " +
                    $"장검:{MiningForgeBootstrap.GetCraftedCount("iron_blade")} " +
                    $"반지:{MiningForgeBootstrap.GetCraftedCount("gem_ring")} " +
                    $"목걸이:{MiningForgeBootstrap.GetCraftedCount("royal_amulet")}");
                statusText.text = sb.ToString();
            }
        }

        private void SetLog(string message)
        {
            if (logText != null)
            {
                logText.text = message;
            }
        }
    }
}
