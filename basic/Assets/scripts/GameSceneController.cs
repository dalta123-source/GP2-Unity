using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace OreMiningGame
{
    public class GameSceneController : MonoBehaviour
    {
        [Header("Scene References")]
        public MiningInputController inputController;
        public Transform oreFieldRoot;
        public Sprite oreSprite;
        public SpriteRenderer rangeIndicatorRenderer;
        public Camera mainCamera;

        [Header("HUD Text (TMP)")]
        public TextMeshProUGUI timerText;
        public TextMeshProUGUI hudGoldText;
        public TextMeshProUGUI hudOreSummaryText;
        public TextMeshProUGUI hudPickaxeStatsText;

        [Header("Field Setup")]
        public int targetOreCount = 14;
        public Vector2 fieldHalfSize = new Vector2(6.5f, 3.1f);
        public Vector2 fieldCenter = new Vector2(0f, -0.35f);
        public float minOreSpacing = 1.4f;

        private readonly List<OreNode> activeOres = new List<OreNode>();
        private float remainingTime;
        private float shakeTimer;
        private bool roundFinished;
        private Vector3 cameraBasePos = new Vector3(0f, 0f, -10f);

        private void Awake()
        {
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
            }
            if (mainCamera != null)
            {
                cameraBasePos = mainCamera.transform.position;
            }
            if (inputController != null)
            {
                inputController.OnMineClickWorld += HandleMineClick;
            }
        }

        private void OnDestroy()
        {
            if (inputController != null)
            {
                inputController.OnMineClickWorld -= HandleMineClick;
            }
        }

        private void Start()
        {
            OreMiningSessionState.ApplyAudioSettings();
            OreMiningSessionState.LastResult.Reset();
            remainingTime = OreMiningSessionState.Upgrades.CurrentDuration;
            roundFinished = false;

            ClearOres();
            for (int i = 0; i < targetOreCount; i++)
            {
                SpawnSingleOre();
            }

            if (inputController != null)
            {
                inputController.SetMiningInputActive(true);
            }

            UpdateHud();
        }

        private void Update()
        {
            UpdateCameraShake();

            if (roundFinished)
            {
                return;
            }

            remainingTime -= Time.deltaTime;
            UpdateRangeIndicator();
            UpdateHud();

            if (remainingTime <= 0f)
            {
                roundFinished = true;
                if (inputController != null)
                {
                    inputController.SetMiningInputActive(false);
                }
                if (rangeIndicatorRenderer != null)
                {
                    rangeIndicatorRenderer.gameObject.SetActive(false);
                }
                OreMiningSessionState.LoadScene(OreMiningSceneNames.Result);
            }
        }

        private void UpdateCameraShake()
        {
            if (mainCamera == null)
            {
                return;
            }

            if (shakeTimer > 0f && OreMiningSessionState.Settings.screenShake)
            {
                shakeTimer -= Time.deltaTime;
                Vector2 offset = Random.insideUnitCircle * 0.14f;
                mainCamera.transform.position = cameraBasePos + new Vector3(offset.x, offset.y, 0f);
            }
            else if (mainCamera.transform.position != cameraBasePos)
            {
                mainCamera.transform.position = cameraBasePos;
            }
        }

        private void UpdateRangeIndicator()
        {
            if (rangeIndicatorRenderer == null || inputController == null)
            {
                return;
            }

            bool visible = !roundFinished && OreMiningSessionState.Settings.showHitRangeCircle;
            rangeIndicatorRenderer.gameObject.SetActive(visible);
            if (!visible)
            {
                return;
            }

            Vector2 worldPos = inputController.GetPointerWorldPosition();
            rangeIndicatorRenderer.transform.position = new Vector3(worldPos.x, worldPos.y, -0.5f);
            float diameter = OreMiningSessionState.Upgrades.CurrentRange * 2f;
            rangeIndicatorRenderer.transform.localScale = new Vector3(diameter, diameter, 1f);
        }

        private void UpdateHud()
        {
            PlayerUpgradeData upgrades = OreMiningSessionState.Upgrades;
            RoundHarvestResult result = OreMiningSessionState.LastResult;

            if (timerText != null)
            {
                timerText.text = $"남은 시간 : {Mathf.Max(0f, remainingTime):0.0}초";
            }
            if (hudGoldText != null)
            {
                hudGoldText.text = $"보유 골드 : {upgrades.totalGold} G (이번 라운드 +{result.earnedGold} G)";
            }
            if (hudOreSummaryText != null)
            {
                hudOreSummaryText.text = $"석탄 {result.coalCount}  |  철 {result.ironCount}  |  금광석 {result.goldOreCount}";
            }
            if (hudPickaxeStatsText != null)
            {
                hudPickaxeStatsText.text = $"공격력 {upgrades.CurrentPower:0}  |  범위 {upgrades.CurrentRange:0.00}  |  시간 {upgrades.CurrentDuration:0}초";
            }
        }

        private void HandleMineClick(Vector2 worldPos)
        {
            if (roundFinished)
            {
                return;
            }

            float range = OreMiningSessionState.Upgrades.CurrentRange;
            float damage = OreMiningSessionState.Upgrades.CurrentPower;
            bool hitAny = false;
            List<OreNode> destroyed = null;

            for (int i = 0; i < activeOres.Count; i++)
            {
                OreNode ore = activeOres[i];
                if (ore == null)
                {
                    continue;
                }

                float dist = Vector2.Distance(worldPos, ore.transform.position);
                if (dist <= range + ore.hitRadius)
                {
                    hitAny = true;
                    if (ore.ApplyDamage(damage))
                    {
                        if (destroyed == null)
                        {
                            destroyed = new List<OreNode>();
                        }
                        destroyed.Add(ore);
                    }
                }
            }

            if (hitAny && OreMiningSessionState.Settings.screenShake)
            {
                shakeTimer = 0.08f;
            }

            if (destroyed == null)
            {
                return;
            }

            for (int i = 0; i < destroyed.Count; i++)
            {
                OreNode ore = destroyed[i];
                RecordHarvest(ore);
                activeOres.Remove(ore);
                Destroy(ore.gameObject);
                SpawnSingleOre();
            }

            UpdateHud();
        }

        private void RecordHarvest(OreNode ore)
        {
            RoundHarvestResult result = OreMiningSessionState.LastResult;
            switch (ore.kind)
            {
                case OreKind.Coal:
                    result.coalCount++;
                    break;
                case OreKind.Iron:
                    result.ironCount++;
                    break;
                case OreKind.Gold:
                    result.goldOreCount++;
                    break;
            }

            result.earnedGold += ore.goldValue;
            OreMiningSessionState.Upgrades.totalGold += ore.goldValue;
        }

        private void ClearOres()
        {
            for (int i = activeOres.Count - 1; i >= 0; i--)
            {
                if (activeOres[i] != null)
                {
                    Destroy(activeOres[i].gameObject);
                }
            }
            activeOres.Clear();
        }

        private void SpawnSingleOre()
        {
            Vector2 pos = FindSpawnPosition();
            GameObject go = new GameObject("OreNode");
            if (oreFieldRoot != null)
            {
                go.transform.SetParent(oreFieldRoot, false);
            }
            go.transform.position = new Vector3(pos.x, pos.y, 0f);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = oreSprite;
            sr.sortingOrder = 2;

            OreNode node = go.AddComponent<OreNode>();
            float roll = Random.value;
            if (roll < 0.55f)
            {
                node.Configure(OreKind.Coal, 18f, 6, 0.52f, new Color(0.28f, 0.30f, 0.34f), Vector3.one * 0.92f);
            }
            else if (roll < 0.85f)
            {
                node.Configure(OreKind.Iron, 36f, 14, 0.58f, new Color(0.68f, 0.74f, 0.82f), Vector3.one * 1.05f);
            }
            else
            {
                node.Configure(OreKind.Gold, 60f, 28, 0.64f, new Color(0.98f, 0.80f, 0.22f), Vector3.one * 1.18f);
            }

            activeOres.Add(node);
        }

        private Vector2 FindSpawnPosition()
        {
            for (int attempt = 0; attempt < 25; attempt++)
            {
                Vector2 candidate = fieldCenter + new Vector2(
                    Random.Range(-fieldHalfSize.x, fieldHalfSize.x),
                    Random.Range(-fieldHalfSize.y, fieldHalfSize.y));

                bool tooClose = false;
                for (int i = 0; i < activeOres.Count; i++)
                {
                    if (activeOres[i] != null &&
                        Vector2.Distance(candidate, activeOres[i].transform.position) < minOreSpacing)
                    {
                        tooClose = true;
                        break;
                    }
                }

                if (!tooClose)
                {
                    return candidate;
                }
            }

            return fieldCenter + new Vector2(
                Random.Range(-fieldHalfSize.x, fieldHalfSize.x),
                Random.Range(-fieldHalfSize.y, fieldHalfSize.y));
        }
    }
}
