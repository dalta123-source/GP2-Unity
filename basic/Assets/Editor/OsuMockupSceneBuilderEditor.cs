#if UNITY_EDITOR
using System;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class OsuMockupSceneBuilderEditor
{
    private const string GeneratedFolder = "Assets/Generated/OsuMockup";
    private const string CanvasName = "OsuMockupCanvas";

    [MenuItem("Tools/Osu UI Mockup/Build Mockup Scene")]
    public static void BuildMockupScene()
    {
        EnsureFolder(GeneratedFolder);

        Sprite filledCircle = CreateOrLoadSprite("CircleFilled.png", 256, 256, DrawFilledCircle);
        Sprite ringSprite = CreateOrLoadSprite("CircleRing.png", 256, 256, DrawRing);
        Sprite capsuleSprite = CreateOrLoadSprite("CapsuleBody.png", 128, 256, DrawCapsule);
        Sprite solidSprite = CreateOrLoadSprite("WhitePixel.png", 16, 16, DrawSolid);

        GameObject existing = GameObject.Find(CanvasName);
        if (existing != null)
        {
            Undo.DestroyObjectImmediate(existing);
        }

        EnsureEventSystem();

        GameObject canvasObj = new GameObject(
            CanvasName,
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));
        Undo.RegisterCreatedObjectUndo(canvasObj, "Create Osu Mockup Canvas");

        Canvas canvas = canvasObj.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.pixelPerfect = false;
        canvas.sortingOrder = 0;

        CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        GraphicRaycaster raycaster = canvasObj.GetComponent<GraphicRaycaster>();
        raycaster.ignoreReversedGraphics = true;
        raycaster.blockingObjects = GraphicRaycaster.BlockingObjects.None;

        BuildBackground(canvasObj.transform, solidSprite);
        BuildPlayfield(canvasObj.transform, filledCircle, ringSprite, capsuleSprite);
        BuildPerformanceGauge(canvasObj.transform, solidSprite);
        BuildTopRightHud(canvasObj.transform);
        BuildLeaderboard(canvasObj.transform, solidSprite);
        BuildComboCounter(canvasObj.transform);
        BuildRightControls(canvasObj.transform, solidSprite);

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Selection.activeGameObject = canvasObj;
        Debug.Log("[OsuMockupSceneBuilderEditor] OsuMockupCanvas UI 목업 생성이 완료되었습니다.");
    }

    private static void EnsureEventSystem()
    {
        if (UnityEngine.Object.FindFirstObjectByType<EventSystem>() != null)
        {
            return;
        }

        GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem));
        Type inputSystemModule = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
        if (inputSystemModule != null)
        {
            eventSystem.AddComponent(inputSystemModule);
        }
        else
        {
            eventSystem.AddComponent<StandaloneInputModule>();
        }
        Undo.RegisterCreatedObjectUndo(eventSystem, "Create EventSystem");
    }

    private static void BuildBackground(Transform parent, Sprite solidSprite)
    {
        RectTransform bg = CreateRect("BackgroundPanel", parent);
        SetStretch(bg, 0f, 0f, 0f, 0f);
        Image img = bg.gameObject.AddComponent<Image>();
        img.sprite = solidSprite;
        img.color = Hex("#020308", 255);
        img.raycastTarget = false;
    }

    private static void BuildPlayfield(
        Transform parent,
        Sprite filledCircle,
        Sprite ringSprite,
        Sprite capsuleSprite)
    {
        RectTransform playfield = CreateRect("PlayfieldArea", parent);
        SetAnchored(playfield, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1440f, 1080f));

        Vector2[] streamPositions =
        {
            new Vector2(-380f, 195f),
            new Vector2(-285f, 275f),
            new Vector2(-180f, 320f),
            new Vector2(-75f, 305f),
            new Vector2(-5f, 225f),
            new Vector2(20f, 120f),
            new Vector2(105f, 55f)
        };

        for (int i = 0; i < streamPositions.Length; i++)
        {
            CreateHitNode(
                playfield,
                $"StreamCircle_{i + 1:00}",
                streamPositions[i],
                136f,
                Hex("#141B2D", 190),
                Hex("#FFF4D2", 240),
                string.Empty,
                false,
                filledCircle,
                ringSprite);

            CreateJudgementPopup(
                playfield,
                $"Judgement_300_{i + 1:00}",
                streamPositions[i] + new Vector2(0f, 64f),
                "300",
                Hex("#FFE28A", 255));
        }

        RectTransform sliderTrack = CreateRect("SliderTrack_01", playfield);
        SetAnchored(sliderTrack, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(32f, -210f), new Vector2(128f, 220f));
        sliderTrack.localRotation = Quaternion.Euler(0f, 0f, -12f);
        Image trackImg = sliderTrack.gameObject.AddComponent<Image>();
        trackImg.sprite = capsuleSprite;
        trackImg.type = Image.Type.Sliced;
        trackImg.color = Hex("#FFFFFF", 38);
        trackImg.raycastTarget = false;
        AddOutline(sliderTrack.gameObject, Hex("#FFFFFF", 230), new Vector2(4f, -4f));

        CreateHitNode(
            playfield,
            "HitCircle_01",
            new Vector2(40f, -280f),
            136f,
            Hex("#141B2D", 220),
            Hex("#F5A65B", 255),
            "2",
            true,
            filledCircle,
            ringSprite);

        RectTransform sliderBall = CreateRect("SliderBall_01", playfield);
        SetAnchored(sliderBall, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(225f, 165f), new Vector2(118f, 118f));
        Image ballImg = sliderBall.gameObject.AddComponent<Image>();
        ballImg.sprite = filledCircle;
        ballImg.color = Hex("#38F28B", 235);
        ballImg.raycastTarget = false;
        AddOutline(sliderBall.gameObject, Hex("#68D8FF", 240), new Vector2(4f, -4f));
    }

    private static void CreateHitNode(
        Transform parent,
        string name,
        Vector2 pos,
        float size,
        Color fillColor,
        Color ringColor,
        string numberText,
        bool withApproachCircle,
        Sprite filledCircle,
        Sprite ringSprite)
    {
        RectTransform node = CreateRect(name, parent);
        SetAnchored(node, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, new Vector2(size, size));

        Image fill = node.gameObject.AddComponent<Image>();
        fill.sprite = filledCircle;
        fill.color = fillColor;
        fill.raycastTarget = true;

        AddOutline(node.gameObject, ringColor, new Vector2(5f, -5f));

        Button btn = node.gameObject.AddComponent<Button>();
        btn.transition = Selectable.Transition.None;

        if (!string.IsNullOrEmpty(numberText))
        {
            RectTransform numRect = CreateRect("ComboNumberText", node);
            SetStretch(numRect, 0f, 0f, 0f, 0f);
            TextMeshProUGUI tmp = CreateTmp(numRect.gameObject, numberText, 54f, FontStyles.Bold, TextAlignmentOptions.Center, Color.white);
            tmp.raycastTarget = false;
        }

        if (withApproachCircle)
        {
            RectTransform approach = CreateRect("ApproachCircle", node);
            SetAnchored(approach, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(290f, 290f));
            Image ring = approach.gameObject.AddComponent<Image>();
            ring.sprite = ringSprite;
            ring.color = Hex("#FFCE54", 235);
            ring.raycastTarget = false;
        }
    }

    private static void CreateJudgementPopup(Transform parent, string name, Vector2 pos, string text, Color color)
    {
        RectTransform popup = CreateRect(name, parent);
        SetAnchored(popup, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, new Vector2(120f, 56f));
        TextMeshProUGUI tmp = CreateTmp(popup.gameObject, text, 42f, FontStyles.Bold, TextAlignmentOptions.Center, color);
        tmp.raycastTarget = false;

        CanvasGroup cg = popup.gameObject.AddComponent<CanvasGroup>();
        cg.alpha = 1f;
        cg.interactable = false;
        cg.blocksRaycasts = false;
    }

    private static void BuildPerformanceGauge(Transform parent, Sprite solidSprite)
    {
        RectTransform gaugeRect = CreateRect("PerformanceGauge", parent);
        SetAnchored(gaugeRect, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(12f, -10f), new Vector2(640f, 46f));

        Slider slider = gaugeRect.gameObject.AddComponent<Slider>();
        slider.interactable = false;
        slider.transition = Selectable.Transition.None;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 0.88f;

        RectTransform bg = CreateRect("Background", gaugeRect);
        SetStretch(bg, 0f, 0f, 0f, 0f);
        Image bgImg = bg.gameObject.AddComponent<Image>();
        bgImg.sprite = solidSprite;
        bgImg.color = Hex("#0C1322", 230);
        bgImg.raycastTarget = false;

        RectTransform fillArea = CreateRect("Fill Area", gaugeRect);
        SetStretch(fillArea, 6f, 6f, 6f, 6f);

        RectTransform fill = CreateRect("Fill", fillArea);
        SetStretch(fill, 0f, 0f, 0f, 0f);
        Image fillImg = fill.gameObject.AddComponent<Image>();
        fillImg.sprite = solidSprite;
        fillImg.color = Hex("#4CE8FF", 255);
        fillImg.raycastTarget = false;

        slider.fillRect = fill;

        RectTransform label = CreateRect("GaugeLabel", gaugeRect);
        SetAnchored(label, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(14f, -4f), new Vector2(360f, 28f));
        TextMeshProUGUI tmp = CreateTmp(label.gameObject, "PERFORMANCE GAUGE", 18f, FontStyles.Italic, TextAlignmentOptions.TopLeft, Hex("#E6FBFF", 255));
        tmp.raycastTarget = false;
    }

    private static void BuildTopRightHud(Transform parent)
    {
        RectTransform hud = CreateRect("TopRightHud", parent);
        SetAnchored(hud, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-18f, -10f), new Vector2(460f, 145f));

        VerticalLayoutGroup vlg = hud.gameObject.AddComponent<VerticalLayoutGroup>();
        vlg.childAlignment = TextAnchor.UpperRight;
        vlg.spacing = 4f;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        AddHudLine(hud, "ScoreText", "72882605", 58f, 64f, Color.white);
        AddHudLine(hud, "AccuracyText", "98.31%", 34f, 40f, Hex("#F2F6FF", 255));
        AddHudLine(hud, "ReplayBannerText", "REPLAY MODE", 18f, 26f, Hex("#D8E2F2", 255));
    }

    private static void AddHudLine(Transform parent, string name, string text, float fontSize, float height, Color color)
    {
        RectTransform rect = CreateRect(name, parent);
        LayoutElement le = rect.gameObject.AddComponent<LayoutElement>();
        le.preferredHeight = height;

        TextMeshProUGUI tmp = CreateTmp(rect.gameObject, text, fontSize, FontStyles.Italic, TextAlignmentOptions.Right, color);
        tmp.raycastTarget = false;
    }

    private static void BuildLeaderboard(Transform parent, Sprite solidSprite)
    {
        RectTransform panel = CreateRect("LeaderboardPanel", parent);
        SetAnchored(panel, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(8f, 128f), new Vector2(285f, 480f));

        VerticalLayoutGroup vlg = panel.gameObject.AddComponent<VerticalLayoutGroup>();
        vlg.childAlignment = TextAnchor.LowerLeft;
        vlg.spacing = 6f;
        vlg.padding = new RectOffset(0, 0, 0, 0);
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        string[] entries =
        {
            "mugio3\n196,758,772 (343x)",
            "Masarichan\n111,805,672 (266x)",
            "val0108\n108,965,474 (219x)",
            "Reisen Udongei...\n77,560,260 (217x)",
            "door_to_phanto...\n76,924,906 (216x)",
            "Cookiezi\n72,882,605 (2049x)"
        };
        string[] ranks = { "2", "9", "10", "11", "12", "13" };

        for (int i = 0; i < entries.Length; i++)
        {
            RectTransform card = CreateRect($"RankCard_{i + 1:00}", panel);
            LayoutElement le = card.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = 74f;

            Image cardImg = card.gameObject.AddComponent<Image>();
            cardImg.sprite = solidSprite;
            cardImg.color = (i == 2) ? Hex("#A120A6", 215) : Hex("#3F246E", 185);
            cardImg.raycastTarget = false;

            RectTransform info = CreateRect("PlayerInfoText", card);
            SetStretch(info, 12f, 56f, 10f, 8f);
            TextMeshProUGUI infoTmp = CreateTmp(info.gameObject, entries[i], 18f, FontStyles.Normal, TextAlignmentOptions.TopLeft, Color.white);
            infoTmp.raycastTarget = false;

            RectTransform rank = CreateRect("RankNumberText", card);
            SetStretch(rank, 180f, 12f, 0f, 0f);
            TextMeshProUGUI rankTmp = CreateTmp(rank.gameObject, ranks[i], 36f, FontStyles.Italic, TextAlignmentOptions.MidlineRight, Hex("#FFFFFF", 180));
            rankTmp.raycastTarget = false;
        }
    }

    private static void BuildComboCounter(Transform parent)
    {
        RectTransform combo = CreateRect("ComboCounter", parent);
        SetAnchored(combo, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(28f, 16f), new Vector2(320f, 96f));
        TextMeshProUGUI tmp = CreateTmp(combo.gameObject, "2049x", 76f, FontStyles.Italic, TextAlignmentOptions.BottomLeft, Color.white);
        tmp.raycastTarget = false;
    }

    private static void BuildRightControls(Transform parent, Sprite solidSprite)
    {
        RectTransform root = CreateRect("RightControls", parent);
        SetStretch(root, 0f, 0f, 0f, 0f);

        RectTransform replayGroup = CreateRect("ReplayButtonGroup", root);
        SetAnchored(replayGroup, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-8f, 110f), new Vector2(165f, 118f));
        VerticalLayoutGroup replayVlg = replayGroup.gameObject.AddComponent<VerticalLayoutGroup>();
        replayVlg.spacing = 6f;
        replayVlg.childAlignment = TextAnchor.MiddleRight;
        replayVlg.childControlWidth = true;
        replayVlg.childControlHeight = true;
        replayVlg.childForceExpandWidth = true;
        replayVlg.childForceExpandHeight = false;

        string[] buttonLabels = { "Discussion", "1x Playback", "End Replay" };
        foreach (string label in buttonLabels)
        {
            RectTransform btnRect = CreateRect(label.Replace(" ", "") + "Button", replayGroup);
            LayoutElement le = btnRect.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = 34f;

            Image img = btnRect.gameObject.AddComponent<Image>();
            img.sprite = solidSprite;
            img.color = Hex("#36579E", 235);

            Button btn = btnRect.gameObject.AddComponent<Button>();
            btn.transition = Selectable.Transition.ColorTint;
            btn.targetGraphic = img;

            RectTransform textRect = CreateRect("Label", btnRect);
            SetStretch(textRect, 6f, 6f, 2f, 2f);
            TextMeshProUGUI tmp = CreateTmp(textRect.gameObject, label, 16f, FontStyles.Normal, TextAlignmentOptions.Center, Color.white);
            tmp.raycastTarget = false;
        }

        RectTransform keyGroup = CreateRect("KeyOverlayGroup", root);
        SetAnchored(keyGroup, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-8f, -80f), new Vector2(58f, 220f));
        VerticalLayoutGroup keyVlg = keyGroup.gameObject.AddComponent<VerticalLayoutGroup>();
        keyVlg.spacing = 8f;
        keyVlg.childAlignment = TextAnchor.MiddleCenter;
        keyVlg.childControlWidth = true;
        keyVlg.childControlHeight = true;
        keyVlg.childForceExpandWidth = false;
        keyVlg.childForceExpandHeight = false;

        string[] keys = { "K1", "K2", "M1", "M2" };
        for (int i = 0; i < keys.Length; i++)
        {
            RectTransform keyRect = CreateRect($"Key_{keys[i]}", keyGroup);
            LayoutElement le = keyRect.gameObject.AddComponent<LayoutElement>();
            le.preferredWidth = 54f;
            le.preferredHeight = 48f;

            Image img = keyRect.gameObject.AddComponent<Image>();
            img.sprite = solidSprite;
            img.color = (i < 2) ? Hex("#FFF066", 245) : Hex("#E8EEF7", 210);
            img.raycastTarget = false;

            RectTransform labelRect = CreateRect("Label", keyRect);
            SetStretch(labelRect, 0f, 0f, 0f, 0f);
            TextMeshProUGUI tmp = CreateTmp(labelRect.gameObject, keys[i], 18f, FontStyles.Bold, TextAlignmentOptions.Center, Hex("#182032", 255));
            tmp.raycastTarget = false;
        }
    }

    private static RectTransform CreateRect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }

    private static void SetAnchored(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta)
    {
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = anchorMin;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = sizeDelta;
        rt.localScale = Vector3.one;
    }

    private static void SetStretch(RectTransform rt, float left, float right, float top, float bottom)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = new Vector2(left, bottom);
        rt.offsetMax = new Vector2(-right, -top);
        rt.localScale = Vector3.one;
    }

    private static TextMeshProUGUI CreateTmp(
        GameObject go,
        string text,
        float fontSize,
        FontStyles style,
        TextAlignmentOptions alignment,
        Color color)
    {
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.fontStyle = style;
        tmp.alignment = alignment;
        tmp.color = color;
        return tmp;
    }

    private static void AddOutline(GameObject go, Color color, Vector2 distance)
    {
        Outline outline = go.AddComponent<Outline>();
        outline.effectColor = color;
        outline.effectDistance = distance;
    }

    private static Color Hex(string hex, byte alpha)
    {
        ColorUtility.TryParseHtmlString(hex, out Color c);
        c.a = alpha / 255f;
        return c;
    }

    private static void EnsureFolder(string assetPath)
    {
        string[] parts = assetPath.Split('/');
        string current = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            string next = current + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next))
            {
                AssetDatabase.CreateFolder(current, parts[i]);
            }
            current = next;
        }
    }

    private static Sprite CreateOrLoadSprite(string fileName, int width, int height, Func<float, float, Color> pixelFunc)
    {
        string assetPath = $"{GeneratedFolder}/{fileName}";
        string fullPath = Path.Combine(Directory.GetCurrentDirectory(), assetPath);

        if (!File.Exists(fullPath))
        {
            Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            for (int y = 0; y < height; y++)
            {
                float v = (y + 0.5f) / height;
                for (int x = 0; x < width; x++)
                {
                    float u = (x + 0.5f) / width;
                    tex.SetPixel(x, y, pixelFunc(u, v));
                }
            }
            tex.Apply();
            File.WriteAllBytes(fullPath, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
        }

        TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            if (fileName == "CapsuleBody.png")
            {
                importer.spriteBorder = new Vector4(0f, 64f, 0f, 64f);
            }
            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
    }

    private static Color DrawFilledCircle(float u, float v)
    {
        float dist = Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.5f));
        float alpha = Mathf.Clamp01((0.49f - dist) / 0.015f);
        return new Color(1f, 1f, 1f, alpha);
    }

    private static Color DrawRing(float u, float v)
    {
        float dist = Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.5f));
        float outer = Mathf.Clamp01((0.49f - dist) / 0.012f);
        float inner = Mathf.Clamp01((dist - 0.43f) / 0.012f);
        return new Color(1f, 1f, 1f, outer * inner);
    }

    private static Color DrawCapsule(float u, float v)
    {
        float dx = Mathf.Abs(u - 0.5f);
        float dy = Mathf.Max(0f, Mathf.Abs(v - 0.5f) - 0.25f);
        float dist = Mathf.Sqrt(dx * dx + dy * dy);
        float alpha = Mathf.Clamp01((0.46f - dist) / 0.02f);
        return new Color(1f, 1f, 1f, alpha);
    }

    private static Color DrawSolid(float u, float v)
    {
        return Color.white;
    }
}
#endif
