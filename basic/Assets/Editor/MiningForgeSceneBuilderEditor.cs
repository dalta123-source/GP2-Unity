#if UNITY_EDITOR
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MiningForge.EditorTools
{
    public static class MiningForgeSceneBuilderEditor
    {
        private const string ScenesFolder = "Assets/Scenes/MiningForge";

        [MenuItem("Tools/Mining Forge/Build All 4 Bootstrap Scenes")]
        public static void BuildAllScenes()
        {
            if (!Directory.Exists(ScenesFolder))
            {
                Directory.CreateDirectory(ScenesFolder);
            }

            string titlePath = Path.Combine(ScenesFolder, "TitleScene.unity").Replace("\\", "/");
            string playPath = Path.Combine(ScenesFolder, "PlayScene.unity").Replace("\\", "/");
            string resultPath = Path.Combine(ScenesFolder, "ResultScene.unity").Replace("\\", "/");
            string shopPath = Path.Combine(ScenesFolder, "ShopScene.unity").Replace("\\", "/");

            BuildTitleScene(titlePath);
            BuildPlayScene(playPath);
            BuildResultScene(resultPath);
            BuildShopScene(shopPath);

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(titlePath, true),
                new EditorBuildSettingsScene(playPath, true),
                new EditorBuildSettingsScene(resultPath, true),
                new EditorBuildSettingsScene(shopPath, true)
            };

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[MiningForge] 4개 부트스트랩 씬(Title, Play, Result, Shop) 자동 구성 완료.");
        }

        private static Canvas CreateBaseCanvasAndInputSystemEventSystem()
        {
            GameObject camObj = new GameObject("Main Camera");
            Camera cam = camObj.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.11f, 0.12f, 0.15f, 1f);
            camObj.tag = "MainCamera";

            GameObject esObj = new GameObject("EventSystem");
            esObj.AddComponent<EventSystem>();
            esObj.AddComponent<InputSystemUIInputModule>();

            GameObject canvasObj = new GameObject("Canvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            canvasObj.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        private static TMP_Text CreateTmpText(Transform parent, string name, string content, Vector2 anchoredPos, Vector2 size, float fontSize)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            TMP_Text txt = go.AddComponent<TextMeshProUGUI>();
            txt.text = content;
            txt.fontSize = fontSize;
            txt.alignment = TextAlignmentOptions.Center;
            txt.color = Color.white;
            return txt;
        }

        private static Button CreateTmpButton(Transform parent, string name, string label, Vector2 anchoredPos, Vector2 size)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            Image img = go.AddComponent<Image>();
            img.color = new Color(0.24f, 0.32f, 0.44f, 1f);
            Button btn = go.AddComponent<Button>();
            CreateTmpText(go.transform, "Label", label, Vector2.zero, size, 24f);
            return btn;
        }

        private static void BuildTitleScene(string path)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Canvas canvas = CreateBaseCanvasAndInputSystemEventSystem();

            CreateTmpText(canvas.transform, "TitleHeader", "광맥 & 대장간 (동굴 - 탄광 - 대장간)", new Vector2(0f, 260f), new Vector2(1100f, 90f), 46f);
            TMP_Text summary = CreateTmpText(canvas.transform, "SummaryText", "", new Vector2(0f, 130f), new Vector2(960f, 110f), 28f);
            Button startBtn = CreateTmpButton(canvas.transform, "StartButton", "게임 시작 (Play)", new Vector2(0f, -10f), new Vector2(360f, 75f));
            Button shopBtn = CreateTmpButton(canvas.transform, "ShopButton", "상점 이동 (Shop)", new Vector2(0f, -105f), new Vector2(360f, 75f));
            Button resetBtn = CreateTmpButton(canvas.transform, "ResetButton", "저장 데이터 초기화", new Vector2(0f, -200f), new Vector2(360f, 65f));

            GameObject ctrlObj = new GameObject("TitleSceneController");
            TitleSceneController ctrl = ctrlObj.AddComponent<TitleSceneController>();
            SerializedObject so = new SerializedObject(ctrl);
            so.FindProperty("summaryText").objectReferenceValue = summary;
            so.FindProperty("startButton").objectReferenceValue = startBtn;
            so.FindProperty("shopButton").objectReferenceValue = shopBtn;
            so.FindProperty("resetButton").objectReferenceValue = resetBtn;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, path);
        }

        private static void BuildPlayScene(string path)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Canvas canvas = CreateBaseCanvasAndInputSystemEventSystem();

            TMP_Text zoneTitle = CreateTmpText(canvas.transform, "ZoneTitleText", "", new Vector2(0f, 430f), new Vector2(1200f, 60f), 34f);
            TMP_Text timer = CreateTmpText(canvas.transform, "TimerText", "남은 시간: 45.0초", new Vector2(0f, 370f), new Vector2(600f, 50f), 28f);
            TMP_Text status = CreateTmpText(canvas.transform, "StatusText", "", new Vector2(0f, 250f), new Vector2(1300f, 150f), 25f);
            TMP_Text log = CreateTmpText(canvas.transform, "LogText", "", new Vector2(0f, -410f), new Vector2(1300f, 70f), 24f);

            Button caveBtn = CreateTmpButton(canvas.transform, "CaveButton", "1. 동굴", new Vector2(-390f, 95f), new Vector2(220f, 65f));
            Button coalBtn = CreateTmpButton(canvas.transform, "CoalMineButton", "2. 탄광", new Vector2(-130f, 95f), new Vector2(220f, 65f));
            Button forgeBtn = CreateTmpButton(canvas.transform, "ForgeButton", "3. 대장간", new Vector2(130f, 95f), new Vector2(220f, 65f));
            Button finishBtn = CreateTmpButton(canvas.transform, "FinishButton", "결과 보기", new Vector2(390f, 95f), new Vector2(220f, 65f));

            GameObject forgePanel = new GameObject("ForgePanel");
            forgePanel.transform.SetParent(canvas.transform, false);
            RectTransform fpRt = forgePanel.AddComponent<RectTransform>();
            fpRt.anchoredPosition = new Vector2(0f, -155f);
            fpRt.sizeDelta = new Vector2(1100f, 320f);

            Button daggerBtn = CreateTmpButton(forgePanel.transform, "CraftCopperDagger", "구리 단검 제작", new Vector2(-280f, 80f), new Vector2(320f, 65f));
            Button bladeBtn = CreateTmpButton(forgePanel.transform, "CraftIronBlade", "강철 장검 제작", new Vector2(280f, 80f), new Vector2(320f, 65f));
            Button ringBtn = CreateTmpButton(forgePanel.transform, "CraftGemRing", "보석 반지 제작", new Vector2(-280f, -5f), new Vector2(320f, 65f));
            Button amuletBtn = CreateTmpButton(forgePanel.transform, "CraftRoyalAmulet", "심연 목걸이 제작", new Vector2(280f, -5f), new Vector2(320f, 65f));
            Button sellBtn = CreateTmpButton(forgePanel.transform, "SellAllCrafted", "제작한 무기/장신구 일괄 판매", new Vector2(0f, -100f), new Vector2(520f, 70f));

            GameObject ctrlObj = new GameObject("PlaySceneController");
            PlaySceneController ctrl = ctrlObj.AddComponent<PlaySceneController>();
            SerializedObject so = new SerializedObject(ctrl);
            so.FindProperty("zoneTitleText").objectReferenceValue = zoneTitle;
            so.FindProperty("timerText").objectReferenceValue = timer;
            so.FindProperty("statusText").objectReferenceValue = status;
            so.FindProperty("logText").objectReferenceValue = log;
            so.FindProperty("caveZoneButton").objectReferenceValue = caveBtn;
            so.FindProperty("coalMineZoneButton").objectReferenceValue = coalBtn;
            so.FindProperty("forgeZoneButton").objectReferenceValue = forgeBtn;
            so.FindProperty("finishRunButton").objectReferenceValue = finishBtn;
            so.FindProperty("forgePanel").objectReferenceValue = forgePanel;
            so.FindProperty("craftCopperDaggerButton").objectReferenceValue = daggerBtn;
            so.FindProperty("craftIronBladeButton").objectReferenceValue = bladeBtn;
            so.FindProperty("craftGemRingButton").objectReferenceValue = ringBtn;
            so.FindProperty("craftRoyalAmuletButton").objectReferenceValue = amuletBtn;
            so.FindProperty("sellAllCraftedButton").objectReferenceValue = sellBtn;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, path);
        }

        private static void BuildResultScene(string path)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Canvas canvas = CreateBaseCanvasAndInputSystemEventSystem();

            CreateTmpText(canvas.transform, "ResultHeader", "탐사 결과", new Vector2(0f, 300f), new Vector2(800f, 80f), 44f);
            TMP_Text body = CreateTmpText(canvas.transform, "ResultBodyText", "", new Vector2(0f, 90f), new Vector2(1200f, 260f), 28f);
            Button shopBtn = CreateTmpButton(canvas.transform, "GoShopButton", "상점으로 이동", new Vector2(-260f, -160f), new Vector2(280f, 70f));
            Button replayBtn = CreateTmpButton(canvas.transform, "ReplayButton", "다시 채굴하기", new Vector2(40f, -160f), new Vector2(280f, 70f));
            Button titleBtn = CreateTmpButton(canvas.transform, "TitleButton", "타이틀로", new Vector2(340f, -160f), new Vector2(240f, 70f));

            GameObject ctrlObj = new GameObject("ResultSceneController");
            ResultSceneController ctrl = ctrlObj.AddComponent<ResultSceneController>();
            SerializedObject so = new SerializedObject(ctrl);
            so.FindProperty("resultBodyText").objectReferenceValue = body;
            so.FindProperty("goShopButton").objectReferenceValue = shopBtn;
            so.FindProperty("replayButton").objectReferenceValue = replayBtn;
            so.FindProperty("titleButton").objectReferenceValue = titleBtn;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, path);
        }

        private static void BuildShopScene(string path)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Canvas canvas = CreateBaseCanvasAndInputSystemEventSystem();

            CreateTmpText(canvas.transform, "ShopHeader", "도구 & 레시피 상점", new Vector2(0f, 410f), new Vector2(900f, 70f), 42f);
            TMP_Text status = CreateTmpText(canvas.transform, "ShopStatusText", "", new Vector2(0f, 275f), new Vector2(1300f, 160f), 25f);
            TMP_Text feedback = CreateTmpText(canvas.transform, "FeedbackText", "", new Vector2(0f, -400f), new Vector2(1100f, 60f), 24f);

            Button sellBtn = CreateTmpButton(canvas.transform, "SellAllButton", "제작품 일괄 판매", new Vector2(0f, 120f), new Vector2(420f, 65f));
            Button pickBtn = CreateTmpButton(canvas.transform, "UpgradePickaxeButton", "곡괭이 공격력 강화", new Vector2(-340f, 25f), new Vector2(310f, 65f));
            Button timeBtn = CreateTmpButton(canvas.transform, "UpgradeTimeButton", "채굴 시간 연장 강화", new Vector2(0f, 25f), new Vector2(310f, 65f));
            Button multiBtn = CreateTmpButton(canvas.transform, "UpgradeMultiDropButton", "추가 광석 채굴 강화", new Vector2(340f, 25f), new Vector2(310f, 65f));

            Button ironRecipeBtn = CreateTmpButton(canvas.transform, "UnlockIronBlade", "레시피: 강철 장검 (120G)", new Vector2(-340f, -80f), new Vector2(310f, 65f));
            Button ringRecipeBtn = CreateTmpButton(canvas.transform, "UnlockGemRing", "레시피: 보석 반지 (90G)", new Vector2(0f, -80f), new Vector2(310f, 65f));
            Button amuletRecipeBtn = CreateTmpButton(canvas.transform, "UnlockRoyalAmulet", "레시피: 심연 목걸이 (240G)", new Vector2(340f, -80f), new Vector2(310f, 65f));

            Button playBtn = CreateTmpButton(canvas.transform, "PlayAgainButton", "광산으로 출발", new Vector2(-190f, -230f), new Vector2(310f, 70f));
            Button titleBtn = CreateTmpButton(canvas.transform, "BackToTitleButton", "타이틀로 돌아가기", new Vector2(190f, -230f), new Vector2(310f, 70f));

            GameObject ctrlObj = new GameObject("ShopSceneController");
            ShopSceneController ctrl = ctrlObj.AddComponent<ShopSceneController>();
            SerializedObject so = new SerializedObject(ctrl);
            so.FindProperty("shopStatusText").objectReferenceValue = status;
            so.FindProperty("feedbackText").objectReferenceValue = feedback;
            so.FindProperty("sellAllButton").objectReferenceValue = sellBtn;
            so.FindProperty("upgradePickaxeButton").objectReferenceValue = pickBtn;
            so.FindProperty("upgradeTimeButton").objectReferenceValue = timeBtn;
            so.FindProperty("upgradeMultiDropButton").objectReferenceValue = multiBtn;
            so.FindProperty("unlockIronBladeButton").objectReferenceValue = ironRecipeBtn;
            so.FindProperty("unlockGemRingButton").objectReferenceValue = ringRecipeBtn;
            so.FindProperty("unlockRoyalAmuletButton").objectReferenceValue = amuletRecipeBtn;
            so.FindProperty("playAgainButton").objectReferenceValue = playBtn;
            so.FindProperty("backToTitleButton").objectReferenceValue = titleBtn;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, path);
        }
    }
}
#endif
