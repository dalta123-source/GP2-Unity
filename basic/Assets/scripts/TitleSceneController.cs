using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MiningForge
{
    public enum OreKind
    {
        Stone = 0,
        Copper = 1,
        Coal = 2,
        Iron = 3,
        Gem = 4
    }

    public enum PlayZone
    {
        Cave = 0,
        CoalMine = 1,
        Forge = 2
    }

    public enum CraftKind
    {
        Weapon = 0,
        Accessory = 1
    }

    [Serializable]
    public sealed class CraftRecipe
    {
        public string Id;
        public string DisplayName;
        public CraftKind Kind;
        public OreKind PrimaryOre;
        public int PrimaryCost;
        public OreKind SecondaryOre;
        public int SecondaryCost;
        public int SellPrice;
        public int UnlockPrice;
        public bool DefaultUnlocked;

        public CraftRecipe(
            string id,
            string displayName,
            CraftKind kind,
            OreKind primaryOre,
            int primaryCost,
            OreKind secondaryOre,
            int secondaryCost,
            int sellPrice,
            int unlockPrice,
            bool defaultUnlocked)
        {
            Id = id;
            DisplayName = displayName;
            Kind = kind;
            PrimaryOre = primaryOre;
            PrimaryCost = primaryCost;
            SecondaryOre = secondaryOre;
            SecondaryCost = secondaryCost;
            SellPrice = sellPrice;
            UnlockPrice = unlockPrice;
            DefaultUnlocked = defaultUnlocked;
        }
    }

    public static class MiningForgeBootstrap
    {
        public const string TitleSceneName = "TitleScene";
        public const string PlaySceneName = "PlayScene";
        public const string ResultSceneName = "ResultScene";
        public const string ShopSceneName = "ShopScene";

        private const string SaveKeyPrefix = "MiningForge_v1_";

        public static readonly CraftRecipe[] Recipes =
        {
            new CraftRecipe("copper_dagger", "구리 단검", CraftKind.Weapon, OreKind.Copper, 3, OreKind.Stone, 2, 45, 0, true),
            new CraftRecipe("iron_blade", "강철 장검", CraftKind.Weapon, OreKind.Iron, 3, OreKind.Coal, 2, 130, 120, false),
            new CraftRecipe("gem_ring", "보석 반지", CraftKind.Accessory, OreKind.Gem, 1, OreKind.Copper, 2, 110, 90, false),
            new CraftRecipe("royal_amulet", "심연 목걸이", CraftKind.Accessory, OreKind.Gem, 2, OreKind.Iron, 3, 280, 240, false)
        };

        // Persistent state (saved across restarts)
        public static int Gold { get; private set; }
        public static int PickaxeLevel { get; private set; } = 1;
        public static int TimeUpgradeLevel { get; private set; } = 1;
        public static int MultiDropLevel { get; private set; } = 1;

        private static readonly Dictionary<OreKind, int> OreStock = new Dictionary<OreKind, int>();
        private static readonly Dictionary<string, int> CraftedStock = new Dictionary<string, int>();
        private static readonly HashSet<string> UnlockedRecipes = new HashSet<string>();

        // Current session state (reset at each PlayScene start)
        public static readonly Dictionary<OreKind, int> SessionMinedOres = new Dictionary<OreKind, int>();
        public static int SessionCraftedCount { get; private set; }
        public static int SessionEarnedGold { get; private set; }
        public static int SessionClicks { get; private set; }

        private static bool _initialized;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void EnsureInitialized()
        {
            if (_initialized)
            {
                return;
            }

            _initialized = true;
            foreach (OreKind kind in Enum.GetValues(typeof(OreKind)))
            {
                OreStock[kind] = 0;
                SessionMinedOres[kind] = 0;
            }

            foreach (CraftRecipe recipe in Recipes)
            {
                CraftedStock[recipe.Id] = 0;
                if (recipe.DefaultUnlocked)
                {
                    UnlockedRecipes.Add(recipe.Id);
                }
            }

            LoadPersistent();
        }

        public static void BeginNewSession()
        {
            EnsureInitialized();
            foreach (OreKind kind in Enum.GetValues(typeof(OreKind)))
            {
                SessionMinedOres[kind] = 0;
            }

            SessionCraftedCount = 0;
            SessionEarnedGold = 0;
            SessionClicks = 0;
        }

        public static void RegisterMineHit(OreKind kind, int amount)
        {
            EnsureInitialized();
            int safeAmount = Mathf.Max(1, amount);
            OreStock[kind] += safeAmount;
            SessionMinedOres[kind] += safeAmount;
            SessionClicks++;
            SavePersistent();
        }

        public static int GetOreCount(OreKind kind)
        {
            EnsureInitialized();
            return OreStock.TryGetValue(kind, out int count) ? count : 0;
        }

        public static int GetCraftedCount(string recipeId)
        {
            EnsureInitialized();
            return CraftedStock.TryGetValue(recipeId, out int count) ? count : 0;
        }

        public static bool IsRecipeUnlocked(string recipeId)
        {
            EnsureInitialized();
            return UnlockedRecipes.Contains(recipeId);
        }

        public static bool TryUnlockRecipe(string recipeId)
        {
            EnsureInitialized();
            CraftRecipe recipe = FindRecipe(recipeId);
            if (recipe == null || UnlockedRecipes.Contains(recipe.Id) || Gold < recipe.UnlockPrice)
            {
                return false;
            }

            Gold -= recipe.UnlockPrice;
            UnlockedRecipes.Add(recipe.Id);
            SavePersistent();
            return true;
        }

        public static bool TryCraft(string recipeId)
        {
            EnsureInitialized();
            CraftRecipe recipe = FindRecipe(recipeId);
            if (recipe == null || !UnlockedRecipes.Contains(recipe.Id))
            {
                return false;
            }

            if (OreStock[recipe.PrimaryOre] < recipe.PrimaryCost ||
                OreStock[recipe.SecondaryOre] < recipe.SecondaryCost)
            {
                return false;
            }

            OreStock[recipe.PrimaryOre] -= recipe.PrimaryCost;
            OreStock[recipe.SecondaryOre] -= recipe.SecondaryCost;
            CraftedStock[recipe.Id] += 1;
            SessionCraftedCount += 1;
            SavePersistent();
            return true;
        }

        public static int SellAllCrafted()
        {
            EnsureInitialized();
            int gained = 0;
            foreach (CraftRecipe recipe in Recipes)
            {
                int qty = CraftedStock[recipe.Id];
                if (qty > 0)
                {
                    gained += qty * recipe.SellPrice;
                    CraftedStock[recipe.Id] = 0;
                }
            }

            if (gained > 0)
            {
                Gold += gained;
                SessionEarnedGold += gained;
                SavePersistent();
            }

            return gained;
        }

        public static int GetPickaxeUpgradeCost() => 50 * PickaxeLevel;
        public static int GetTimeUpgradeCost() => 60 * TimeUpgradeLevel;
        public static int GetMultiDropUpgradeCost() => 80 * MultiDropLevel;

        public static bool TryUpgradePickaxe()
        {
            EnsureInitialized();
            int cost = GetPickaxeUpgradeCost();
            if (Gold < cost)
            {
                return false;
            }

            Gold -= cost;
            PickaxeLevel++;
            SavePersistent();
            return true;
        }

        public static bool TryUpgradeTime()
        {
            EnsureInitialized();
            int cost = GetTimeUpgradeCost();
            if (Gold < cost)
            {
                return false;
            }

            Gold -= cost;
            TimeUpgradeLevel++;
            SavePersistent();
            return true;
        }

        public static bool TryUpgradeMultiDrop()
        {
            EnsureInitialized();
            int cost = GetMultiDropUpgradeCost();
            if (Gold < cost)
            {
                return false;
            }

            Gold -= cost;
            MultiDropLevel++;
            SavePersistent();
            return true;
        }

        public static CraftRecipe FindRecipe(string recipeId)
        {
            foreach (CraftRecipe recipe in Recipes)
            {
                if (recipe.Id == recipeId)
                {
                    return recipe;
                }
            }

            return null;
        }

        public static string GetOreKoreanName(OreKind kind)
        {
            switch (kind)
            {
                case OreKind.Stone: return "돌";
                case OreKind.Copper: return "구리";
                case OreKind.Coal: return "석탄";
                case OreKind.Iron: return "철광석";
                case OreKind.Gem: return "보석";
                default: return kind.ToString();
            }
        }

        public static string GetZoneKoreanName(PlayZone zone)
        {
            switch (zone)
            {
                case PlayZone.Cave: return "동굴";
                case PlayZone.CoalMine: return "탄광";
                case PlayZone.Forge: return "대장간";
                default: return zone.ToString();
            }
        }

        public static void ResetAllProgress()
        {
            PlayerPrefs.DeleteKey(SaveKeyPrefix + "Gold");
            PlayerPrefs.DeleteKey(SaveKeyPrefix + "Pickaxe");
            PlayerPrefs.DeleteKey(SaveKeyPrefix + "Time");
            PlayerPrefs.DeleteKey(SaveKeyPrefix + "Multi");
            foreach (OreKind kind in Enum.GetValues(typeof(OreKind)))
            {
                PlayerPrefs.DeleteKey(SaveKeyPrefix + "Ore_" + (int)kind);
            }

            foreach (CraftRecipe recipe in Recipes)
            {
                PlayerPrefs.DeleteKey(SaveKeyPrefix + "Craft_" + recipe.Id);
                PlayerPrefs.DeleteKey(SaveKeyPrefix + "Unlock_" + recipe.Id);
            }

            PlayerPrefs.Save();
            _initialized = false;
            Gold = 0;
            PickaxeLevel = 1;
            TimeUpgradeLevel = 1;
            MultiDropLevel = 1;
            UnlockedRecipes.Clear();
            EnsureInitialized();
        }

        private static void SavePersistent()
        {
            PlayerPrefs.SetInt(SaveKeyPrefix + "Gold", Gold);
            PlayerPrefs.SetInt(SaveKeyPrefix + "Pickaxe", PickaxeLevel);
            PlayerPrefs.SetInt(SaveKeyPrefix + "Time", TimeUpgradeLevel);
            PlayerPrefs.SetInt(SaveKeyPrefix + "Multi", MultiDropLevel);

            foreach (OreKind kind in Enum.GetValues(typeof(OreKind)))
            {
                PlayerPrefs.SetInt(SaveKeyPrefix + "Ore_" + (int)kind, OreStock[kind]);
            }

            foreach (CraftRecipe recipe in Recipes)
            {
                PlayerPrefs.SetInt(SaveKeyPrefix + "Craft_" + recipe.Id, CraftedStock[recipe.Id]);
                PlayerPrefs.SetInt(SaveKeyPrefix + "Unlock_" + recipe.Id, UnlockedRecipes.Contains(recipe.Id) ? 1 : 0);
            }

            PlayerPrefs.Save();
        }

        private static void LoadPersistent()
        {
            Gold = PlayerPrefs.GetInt(SaveKeyPrefix + "Gold", 0);
            PickaxeLevel = Mathf.Max(1, PlayerPrefs.GetInt(SaveKeyPrefix + "Pickaxe", 1));
            TimeUpgradeLevel = Mathf.Max(1, PlayerPrefs.GetInt(SaveKeyPrefix + "Time", 1));
            MultiDropLevel = Mathf.Max(1, PlayerPrefs.GetInt(SaveKeyPrefix + "Multi", 1));

            foreach (OreKind kind in Enum.GetValues(typeof(OreKind)))
            {
                OreStock[kind] = Mathf.Max(0, PlayerPrefs.GetInt(SaveKeyPrefix + "Ore_" + (int)kind, 0));
            }

            foreach (CraftRecipe recipe in Recipes)
            {
                CraftedStock[recipe.Id] = Mathf.Max(0, PlayerPrefs.GetInt(SaveKeyPrefix + "Craft_" + recipe.Id, 0));
                int unlocked = PlayerPrefs.GetInt(SaveKeyPrefix + "Unlock_" + recipe.Id, recipe.DefaultUnlocked ? 1 : 0);
                if (unlocked == 1)
                {
                    UnlockedRecipes.Add(recipe.Id);
                }
            }
        }
    }

    public sealed class TitleSceneController : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TMP_Text summaryText;
        [SerializeField] private Button startButton;
        [SerializeField] private Button shopButton;
        [SerializeField] private Button resetButton;

        private void Awake()
        {
            MiningForgeBootstrap.EnsureInitialized();
            if (startButton != null)
            {
                startButton.onClick.AddListener(HandleStartClicked);
            }

            if (shopButton != null)
            {
                shopButton.onClick.AddListener(HandleShopClicked);
            }

            if (resetButton != null)
            {
                resetButton.onClick.AddListener(HandleResetClicked);
            }

            RefreshSummary();
        }

        private void OnDestroy()
        {
            if (startButton != null)
            {
                startButton.onClick.RemoveListener(HandleStartClicked);
            }

            if (shopButton != null)
            {
                shopButton.onClick.RemoveListener(HandleShopClicked);
            }

            if (resetButton != null)
            {
                resetButton.onClick.RemoveListener(HandleResetClicked);
            }
        }

        private void HandleStartClicked()
        {
            MiningForgeBootstrap.BeginNewSession();
            SceneManager.LoadScene(MiningForgeBootstrap.PlaySceneName);
        }

        private void HandleShopClicked()
        {
            SceneManager.LoadScene(MiningForgeBootstrap.ShopSceneName);
        }

        private void HandleResetClicked()
        {
            MiningForgeBootstrap.ResetAllProgress();
            RefreshSummary();
        }

        private void RefreshSummary()
        {
            if (summaryText == null)
            {
                return;
            }

            summaryText.text =
                $"보유 골드: {MiningForgeBootstrap.Gold} G\n" +
                $"곡괭이 Lv.{MiningForgeBootstrap.PickaxeLevel} | 채굴 시간 Lv.{MiningForgeBootstrap.TimeUpgradeLevel} | 추가 채굴 Lv.{MiningForgeBootstrap.MultiDropLevel}";
        }
    }
}
