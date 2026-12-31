#if UNITY_EDITOR
using System.IO;
using OreMiningGame;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace OreMiningGame.Editor
{
    public static class OreMiningSceneBuilderEditor
    {
        private const string GeneratedFolder = "Assets/GeneratedOreMining";
        private const string ScenesFolder = "Assets/Scenes";

        [MenuItem("Tools/Ore Mining/Build 4 Separate Scenes")]
        public static void BuildFourSeparateScenes()
        {
            EnsureFolder("Assets", "GeneratedOreMining");
            EnsureFolder("Assets", "Scenes");

            Sprite oreSprite = CreateCircleSprite(
                Path.Combine(GeneratedFolder, "OreHexSprite.png"),
                128,
                fillAlpha: 1f,
                borderOnly: false,
                sides: 7);

            Sprite ringSprite = CreateCircleSprite(
                Path.Combine(GeneratedFolder, "RangeRingSprite.png"),
                256,
                fillAlpha: 0.14f,
                borderOnly: true,
                sides: 64);

            TMP_FontAsset font = TMP_Settings.defaultFontAsset;

            string titlePath = Path.Combine(ScenesFolder, $"{OreMiningSceneNames.Title}.unity").Replace('\\', '/');
            string gamePath = Path.Combine(ScenesFolder, $"{OreMiningSceneNames.Game}.unity").Replace('\\', '/');
            string resultPath = Path.Combine(ScenesFolder, $"{OreMiningSceneNames.Result}.unity").Replace('\\', '/');
            string shopPath = Path.Combine(ScenesFolder, $"{OreMiningSceneNames.Shop}.unity").Replace('\\', '/');

            BuildTitleScene(titlePath, font);
            BuildGameScene(gamePath, font, oreSprite, ringSprite);
            BuildResultScene(resultPath, font);
            BuildShopScene(shopPath, font);

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(titlePath, true),
                new EditorBuildSettingsScene(gamePath, true),
                new EditorBuildSettingsScene(resultPath, true),
                new EditorBuildSettingsScene(shopPath, true)
            };

            EditorSceneManager.OpenScene(titlePath, OpenSceneMode.Single);
            AssetDatabase.SaveAssets();
            Debug.Log("[OreMining] 4개 씬(TitleScene, GameScene, ResultScene, ShopScene) 생성 및 Build Settings 등록 완료.");
        }

        private static void BuildTitleScene(string scenePath, TMP_FontAsset font)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SetupCameraAndEventSystem(new Color(0.09f, 0.10f, 0.14f, 1f));
            GameObject canvasGo = CreateCanvas("TitleCanvas");

            TitleSceneController ctrl = canvasGo.AddComponent<TitleSceneController>();

            GameObject titlePanel = CreatePanel("TitlePanel", canvasGo.transform, new Color(0.08f, 0.09f, 0.12f, 0.92f));
            CreateTmpText("TitleText", titlePanel.transform, font, "광석 채굴 게임", 64, FontStyles.Bold,
                new Vector2(0f, 150f), new Vector2(820f, 100f), Color.white);
            ctrl.startButton = CreateTmpButton("StartButton", titlePanel.transform, font, "Start",
                new Vector2(0f, 10f), new Vector2(360f, 82f), new Color(0.20f, 0.66f, 0.42f));
            ctrl.openSettingsButton = CreateTmpButton("SettingsButton", titlePanel.transform, font, "설정",
                new Vector2(0f, -95f), new Vector2(360f, 76f), new Color(0.28f, 0.36f, 0.52f));
            ctrl.titlePanel = titlePanel;

            GameObject settingsPanel = CreatePanel("SettingsPanel", canvasGo.transform, new Color(0.08f, 0.09f, 0.13f, 0.95f));
            CreateTmpText("SettingsTitle", settingsPanel.transform, font, "설정", 52, FontStyles.Bold,
                new Vector2(0f, 220f), new Vector2(600f, 80f), Color.white);
            CreateTmpText("VolumeLabel", settingsPanel.transform, font, "마스터 볼륨", 30, FontStyles.Normal,
                new Vector2(-180f, 100f), new Vector2(280f, 50f), Color.white);
            ctrl.volumeSlider = CreateSlider("VolumeSlider", settingsPanel.transform, new Vector2(80f, 100f), new Vector2(300f, 34f));
            ctrl.volumeValueText = CreateTmpText("VolumeValueText", settingsPanel.transform, font, "80%", 28, FontStyles.Normal,
                new Vector2(290f, 100f), new Vector2(110f, 50f), Color.white);
            ctrl.rangeRingToggle = CreateToggle("RangeRingToggle", settingsPanel.transform, font, "곡괭이 범위 원 표시",
                new Vector2(0f, 15f), new Vector2(460f, 52f));
            ctrl.screenShakeToggle = CreateToggle("ScreenShakeToggle", settingsPanel.transform, font, "타격 화면 흔들림",
                new Vector2(0f, -60f), new Vector2(460f, 52f));
            ctrl.closeSettingsButton = CreateTmpButton("CloseSettingsButton", settingsPanel.transform, font, "타이틀로 돌아가기",
                new Vector2(0f, -175f), new Vector2(380f, 74f), new Color(0.32f, 0.38f, 0.48f));
            settingsPanel.SetActive(false);
            ctrl.settingsPanel = settingsPanel;

            EditorSceneManager.SaveScene(scene, scenePath);
        }

        private static void BuildGameScene(string scenePath, TMP_FontAsset font, Sprite oreSprite, Sprite ringSprite)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Camera mainCam = SetupCameraAndEventSystem(new Color(0.11f, 0.12f, 0.15f, 1f));

            GameObject root = new GameObject("GameSceneRoot");
            GameObject oreField = new GameObject("OreField");
            oreField.transform.SetParent(root.transform, false);

            GameObject ringGo = new GameObject("PickaxeRangeIndicator");
            ringGo.transform.SetParent(root.transform, false);
            SpriteRenderer ringSr = ringGo.AddComponent<SpriteRenderer>();
            ringSr.sprite = ringSprite;
            ringSr.color = new Color(0.35f, 0.85f, 1f, 0.78f);
            ringSr.sortingOrder = 5;
            ringGo.SetActive(false);

            GameObject inputGo = new GameObject("MiningInputController");
            inputGo.transform.SetParent(root.transform, false);
            MiningInputController inputCtrl = inputGo.AddComponent<MiningInputController>();
            inputCtrl.targetCamera = mainCam;

            GameObject controllerGo = new GameObject("GameSceneController");
            controllerGo.transform.SetParent(root.transform, false);
            GameSceneController ctrl = controllerGo.AddComponent<GameSceneController>();
            ctrl.inputController = inputCtrl;
            ctrl.oreFieldRoot = oreField.transform;
            ctrl.oreSprite = oreSprite;
            ctrl.rangeIndicatorRenderer = ringSr;
            ctrl.mainCamera = mainCam;
            ctrl.targetOreCount = 14;
            ctrl.fieldHalfSize = new Vector2(6.5f, 3.1f);
            ctrl.fieldCenter = new Vector2(0f, -0.35f);
            ctrl.minOreSpacing = 1.4f;

            GameObject canvasGo = CreateCanvas("GameHudCanvas");
            ctrl.timerText = CreateTmpText("TimerText", canvasGo.transform, font, "남은 시간 : 20.0초", 34, FontStyles.Bold,
                new Vector2(-560f, 470f), new Vector2(480f, 56f), new Color(1f, 0.88f, 0.36f));
            ctrl.hudGoldText = CreateTmpText("HudGoldText", canvasGo.transform, font, "보유 골드 : 0 G", 30, FontStyles.Normal,
                new Vector2(460f, 470f), new Vector2(680f, 56f), Color.white);
            ctrl.hudOreSummaryText = CreateTmpText("HudOreSummaryText", canvasGo.transform, font, "석탄 0  |  철 0  |  금광석 0", 28, FontStyles.Normal,
                new Vector2(0f, 470f), new Vector2(540f, 50f), new Color(0.84f, 0.90f, 0.98f));
            ctrl.hudPickaxeStatsText = CreateTmpText("HudPickaxeStatsText", canvasGo.transform, font, "공격력 10  |  범위 1.25  |  시간 20초", 26, FontStyles.Normal,
                new Vector2(0f, -475f), new Vector2(780f, 48f), new Color(0.75f, 0.92f, 0.98f));

            EditorSceneManager.SaveScene(scene, scenePath);
        }

        private static void BuildResultScene(string scenePath, TMP_FontAsset font)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SetupCameraAndEventSystem(new Color(0.08f, 0.10f, 0.14f, 1f));
            GameObject canvasGo = CreateCanvas("ResultCanvas");

            ResultSceneController ctrl = canvasGo.AddComponent<ResultSceneController>();
            GameObject panel = CreatePanel("ResultPanel", canvasGo.transform, new Color(0.08f, 0.10f, 0.14f, 0.94f));

            CreateTmpText("ResultTitle", panel.transform, font, "채굴 결과", 54, FontStyles.Bold,
                new Vector2(0f, 240f), new Vector2(600f, 80f), Color.white);
            ctrl.resultCoalText = CreateTmpText("ResultCoalText", panel.transform, font, "석탄 획득 : 0개", 32, FontStyles.Normal,
                new Vector2(0f, 130f), new Vector2(600f, 52f), Color.white);
            ctrl.resultIronText = CreateTmpText("ResultIronText", panel.transform, font, "철광석 획득 : 0개", 32, FontStyles.Normal,
                new Vector2(0f, 70f), new Vector2(600f, 52f), Color.white);
            ctrl.resultGoldOreText = CreateTmpText("ResultGoldOreText", panel.transform, font, "금광석 획득 : 0개", 32, FontStyles.Normal,
                new Vector2(0f, 10f), new Vector2(600f, 52f), Color.white);
            ctrl.resultEarnedGoldText = CreateTmpText("ResultEarnedGoldText", panel.transform, font, "라운드 획득 골드 : +0 G", 34, FontStyles.Bold,
                new Vector2(0f, -65f), new Vector2(640f, 56f), new Color(1f, 0.85f, 0.28f));
            ctrl.resultTotalGoldText = CreateTmpText("ResultTotalGoldText", panel.transform, font, "총 보유 골드 : 0 G", 30, FontStyles.Normal,
                new Vector2(0f, -125f), new Vector2(640f, 50f), new Color(0.84f, 0.95f, 0.84f));

            ctrl.openShopButton = CreateTmpButton("OpenShopButton", panel.transform, font, "상점 이동",
                new Vector2(-340f, -230f), new Vector2(290f, 76f), new Color(0.24f, 0.54f, 0.82f));
            ctrl.retryGameButton = CreateTmpButton("RetryGameButton", panel.transform, font, "다시 채굴",
                new Vector2(0f, -230f), new Vector2(290f, 76f), new Color(0.20f, 0.66f, 0.42f));
            ctrl.backToTitleButton = CreateTmpButton("BackToTitleButton", panel.transform, font, "타이틀",
                new Vector2(340f, -230f), new Vector2(290f, 76f), new Color(0.32f, 0.38f, 0.48f));

            EditorSceneManager.SaveScene(scene, scenePath);
        }

        private static void BuildShopScene(string scenePath, TMP_FontAsset font)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            SetupCameraAndEventSystem(new Color(0.08f, 0.09f, 0.13f, 1f));
            GameObject canvasGo = CreateCanvas("ShopCanvas");

            ShopSceneController ctrl = canvasGo.AddComponent<ShopSceneController>();
            GameObject panel = CreatePanel("ShopPanel", canvasGo.transform, new Color(0.08f, 0.09f, 0.13f, 0.95f));

            CreateTmpText("ShopTitle", panel.transform, font, "곡괭이 상점", 54, FontStyles.Bold,
                new Vector2(0f, 280f), new Vector2(620f, 80f), Color.white);
            ctrl.shopGoldText = CreateTmpText("ShopGoldText", panel.transform, font, "보유 골드 : 0 G", 34, FontStyles.Bold,
                new Vector2(0f, 200f), new Vector2(620f, 54f), new Color(1f, 0.85f, 0.28f));

            ctrl.durationUpgradeText = CreateTmpText("DurationUpgradeText", panel.transform, font, "광질 시간 추가", 26, FontStyles.Normal,
                new Vector2(-170f, 95f), new Vector2(560f, 84f), Color.white);
            ctrl.buyDurationButton = CreateTmpButton("BuyDurationButton", panel.transform, font, "강화",
                new Vector2(280f, 95f), new Vector2(210f, 68f), new Color(0.22f, 0.62f, 0.44f));

            ctrl.powerUpgradeText = CreateTmpText("PowerUpgradeText", panel.transform, font, "곡괭이 공격력 증가", 26, FontStyles.Normal,
                new Vector2(-170f, -15f), new Vector2(560f, 84f), Color.white);
            ctrl.buyPowerButton = CreateTmpButton("BuyPowerButton", panel.transform, font, "강화",
                new Vector2(280f, -15f), new Vector2(210f, 68f), new Color(0.80f, 0.46f, 0.18f));

            ctrl.rangeUpgradeText = CreateTmpText("RangeUpgradeText", panel.transform, font, "곡괭이 범위 증가", 26, FontStyles.Normal,
                new Vector2(-170f, -125f), new Vector2(560f, 84f), Color.white);
            ctrl.buyRangeButton = CreateTmpButton("BuyRangeButton", panel.transform, font, "강화",
                new Vector2(280f, -125f), new Vector2(210f, 68f), new Color(0.24f, 0.54f, 0.82f));

            ctrl.nextRoundButton = CreateTmpButton("NextRoundButton", panel.transform, font, "다음 채굴 시작",
                new Vector2(-180f, -255f), new Vector2(320f, 76f), new Color(0.20f, 0.66f, 0.42f));
            ctrl.backToTitleButton = CreateTmpButton("BackToTitleButton", panel.transform, font, "타이틀",
                new Vector2(180f, -255f), new Vector2(280f, 76f), new Color(0.32f, 0.38f, 0.48f));

            EditorSceneManager.SaveScene(scene, scenePath);
        }

        private static Camera SetupCameraAndEventSystem(Color backgroundColor)
        {
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            Camera cam = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
            cam.orthographic = true;
            cam.orthographicSize = 5.4f;
            cam.backgroundColor = backgroundColor;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.transform.position = new Vector3(0f, 0f, -10f);

            GameObject esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<InputSystemUIInputModule>();
            return cam;
        }

        private static GameObject CreateCanvas(string name)
        {
            GameObject canvasGo = new GameObject(name);
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();
            return canvasGo;
        }

        private static void EnsureFolder(string parent, string child)
        {
            string full = $"{parent}/{child}";
            if (!AssetDatabase.IsValidFolder(full))
            {
                AssetDatabase.CreateFolder(parent, child);
            }
        }

        private static Sprite CreateCircleSprite(string assetPath, int size, float fillAlpha, bool borderOnly, int sides)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float half = (size - 1) * 0.5f;
            float maxR = half * 0.92f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - half;
                    float dy = y - half;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float angle = Mathf.Atan2(dy, dx);
                    float polyScale = sides >= 32 ? 1f : (0.88f + 0.12f * Mathf.Cos(angle * sides));
                    float r = maxR * polyScale;

                    if (borderOnly)
                    {
                        if (dist <= r && dist >= r - 6f)
                        {
                            tex.SetPixel(x, y, Color.white);
                        }
                        else if (dist < r - 6f)
                        {
                            tex.SetPixel(x, y, new Color(1f, 1f, 1f, fillAlpha));
                        }
                        else
                        {
                            tex.SetPixel(x, y, Color.clear);
                        }
                    }
                    else
                    {
                        tex.SetPixel(x, y, dist <= r ? new Color(1f, 1f, 1f, fillAlpha) : Color.clear);
                    }
                }
            }

            tex.Apply();
            File.WriteAllBytes(assetPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spritePixelsPerUnit = 100f;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        private static void StretchFull(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static GameObject CreatePanel(string name, Transform parent, Color bgColor)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            StretchFull(go.GetComponent<RectTransform>());
            go.GetComponent<Image>().color = bgColor;
            return go;
        }

        private static TextMeshProUGUI CreateTmpText(
            string name,
            Transform parent,
            TMP_FontAsset font,
            string text,
            float fontSize,
            FontStyles style,
            Vector2 anchoredPos,
            Vector2 sizeDelta,
            Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = sizeDelta;

            TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
            if (font != null)
            {
                tmp.font = font;
            }
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.fontStyle = style;
            tmp.color = color;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.raycastTarget = false;
            return tmp;
        }

        private static Button CreateTmpButton(
            string name,
            Transform parent,
            TMP_FontAsset font,
            string label,
            Vector2 anchoredPos,
            Vector2 sizeDelta,
            Color bgColor)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = sizeDelta;

            Image img = go.GetComponent<Image>();
            img.color = bgColor;

            Button btn = go.GetComponent<Button>();
            btn.targetGraphic = img;

            TextMeshProUGUI tmp = CreateTmpText("Label", go.transform, font, label, 30, FontStyles.Bold,
                Vector2.zero, sizeDelta, Color.white);
            StretchFull(tmp.rectTransform);
            return btn;
        }

        private static Slider CreateSlider(string name, Transform parent, Vector2 anchoredPos, Vector2 sizeDelta)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Slider));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = sizeDelta;

            GameObject bg = new GameObject("Background", typeof(RectTransform), typeof(Image));
            bg.transform.SetParent(go.transform, false);
            StretchFull(bg.GetComponent<RectTransform>());
            bg.GetComponent<Image>().color = new Color(0.22f, 0.25f, 0.32f);

            GameObject fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(go.transform, false);
            StretchFull(fillArea.GetComponent<RectTransform>());

            GameObject fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fill.transform.SetParent(fillArea.transform, false);
            StretchFull(fill.GetComponent<RectTransform>());
            fill.GetComponent<Image>().color = new Color(0.26f, 0.68f, 0.46f);

            GameObject handle = new GameObject("Handle", typeof(RectTransform), typeof(Image));
            handle.transform.SetParent(go.transform, false);
            RectTransform handleRect = handle.GetComponent<RectTransform>();
            handleRect.sizeDelta = new Vector2(28f, 44f);
            handle.GetComponent<Image>().color = Color.white;

            Slider slider = go.GetComponent<Slider>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 0.8f;
            slider.fillRect = fill.GetComponent<RectTransform>();
            slider.handleRect = handleRect;
            slider.targetGraphic = handle.GetComponent<Image>();
            return slider;
        }

        private static Toggle CreateToggle(string name, Transform parent, TMP_FontAsset font, string label, Vector2 anchoredPos, Vector2 sizeDelta)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Toggle));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = sizeDelta;

            GameObject box = new GameObject("Background", typeof(RectTransform), typeof(Image));
            box.transform.SetParent(go.transform, false);
            RectTransform boxRect = box.GetComponent<RectTransform>();
            boxRect.anchoredPosition = new Vector2(-180f, 0f);
            boxRect.sizeDelta = new Vector2(36f, 36f);
            box.GetComponent<Image>().color = new Color(0.25f, 0.28f, 0.36f);

            GameObject check = new GameObject("Checkmark", typeof(RectTransform), typeof(Image));
            check.transform.SetParent(box.transform, false);
            RectTransform checkRect = check.GetComponent<RectTransform>();
            checkRect.sizeDelta = new Vector2(22f, 22f);
            check.GetComponent<Image>().color = new Color(0.28f, 0.80f, 0.52f);

            TextMeshProUGUI tmp = CreateTmpText("Label", go.transform, font, label, 28, FontStyles.Normal,
                new Vector2(35f, 0f), new Vector2(360f, 46f), Color.white);
            tmp.alignment = TextAlignmentOptions.Left;

            Toggle toggle = go.GetComponent<Toggle>();
            toggle.targetGraphic = box.GetComponent<Image>();
            toggle.graphic = check.GetComponent<Image>();
            toggle.isOn = true;
            return toggle;
        }
    }
}
#endif
