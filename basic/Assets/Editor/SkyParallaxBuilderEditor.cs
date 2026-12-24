using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public static class SkyParallaxBuilderEditor
{
    private const string LayerFar = "Far Background";
    private const string LayerBg = "Background";
    private const string LayerMid = "Midground";
    private const string LayerPlay = "Playfield";
    private const string LayerFore = "Foreground";

    private static readonly string[] RequiredSortingLayers =
    {
        LayerFar,
        LayerBg,
        LayerMid,
        LayerPlay,
        LayerFore
    };

    private struct PrimitiveSpec
    {
        public string name;
        public PrimitiveType primitive;
        public Vector3 localPosition;
        public float rotZ;
        public Vector3 localScale;
        public string hexColor;
        public float alpha;
        public int orderInLayer;

        public PrimitiveSpec(
            string name,
            PrimitiveType primitive,
            Vector3 localPosition,
            float rotZ,
            Vector3 localScale,
            string hexColor,
            float alpha,
            int orderInLayer)
        {
            this.name = name;
            this.primitive = primitive;
            this.localPosition = localPosition;
            this.rotZ = rotZ;
            this.localScale = localScale;
            this.hexColor = hexColor;
            this.alpha = alpha;
            this.orderInLayer = orderInLayer;
        }
    }

    private static Sprite squareSprite;
    private static Sprite circleSprite;
    private static Sprite capsuleSprite;

    [MenuItem("Tools/2D Jet/Create 5-Layer Sky Parallax")]
    public static void CreateSkyParallax()
    {
        EnsureSortingLayers(RequiredSortingLayers);
        LoadBuiltinSprites();

        GameObject existing = GameObject.Find("SkyParallaxRoot");
        if (existing != null)
        {
            Undo.DestroyObjectImmediate(existing);
        }

        GameObject root = new GameObject("SkyParallaxRoot");
        Undo.RegisterCreatedObjectUndo(root, "Create SkyParallaxRoot");
        root.transform.position = Vector3.zero;
        root.transform.rotation = Quaternion.identity;
        root.transform.localScale = Vector3.one;

        BuildFarBackground(root.transform);
        BuildBackground(root.transform);
        BuildMidground(root.transform);
        BuildPlayfield(root.transform);
        BuildForeground(root.transform);

        AssignExistingObjectSortingLayer("JetRoot", LayerPlay);
        AssignExistingObjectSortingLayer("CloudsRoot", LayerMid);
        AssignExistingObjectSortingLayer("BirdsRoot", LayerPlay);

        Selection.activeGameObject = root;
        SceneView.FrameLastActiveSceneView();
    }

    private static void BuildFarBackground(Transform parent)
    {
        GameObject layer = CreateLayerObject(parent, "01_FarBackground", 0.08f, 0.05f, 10f, false);

        PrimitiveSpec[] specs =
        {
            new PrimitiveSpec("Sky_Zenith", PrimitiveType.Quad, new Vector3(0f, 3.6f, 0f), 0f, new Vector3(26f, 7.5f, 1f), "#1B4F72", 1f, 0),
            new PrimitiveSpec("Sky_Upper", PrimitiveType.Quad, new Vector3(0f, 0.4f, 0f), 0f, new Vector3(26f, 5.2f, 1f), "#2E86C1", 1f, 1),
            new PrimitiveSpec("Sky_Horizon", PrimitiveType.Quad, new Vector3(0f, -3.8f, 0f), 0f, new Vector3(26f, 6.2f, 1f), "#85C1E9", 1f, 2),
            new PrimitiveSpec("Sun_Halo", PrimitiveType.Sphere, new Vector3(4.6f, 3.4f, 0f), 0f, new Vector3(4.2f, 4.2f, 1f), "#FDEBD0", 0.35f, 3),
            new PrimitiveSpec("Sun_Core", PrimitiveType.Sphere, new Vector3(4.6f, 3.4f, 0f), 0f, new Vector3(1.65f, 1.65f, 1f), "#FFF9DB", 0.96f, 4)
        };

        SpawnSpecs(layer.transform, LayerFar, specs);
    }

    private static void BuildBackground(Transform parent)
    {
        GameObject layer = CreateLayerObject(parent, "02_Background", 0.65f, 0.18f, 9.5f, true);

        PrimitiveSpec[] specs =
        {
            new PrimitiveSpec("FarHaze_Band_L", PrimitiveType.Capsule, new Vector3(-4.2f, 5.2f, 0f), 90f, new Vector3(1.4f, 6.2f, 1f), "#D6EAF8", 0.45f, 0),
            new PrimitiveSpec("FarHaze_Band_R", PrimitiveType.Capsule, new Vector3(3.8f, 2.1f, 0f), 90f, new Vector3(1.25f, 5.6f, 1f), "#D6EAF8", 0.42f, 0),
            new PrimitiveSpec("FarCloud_Bank_A", PrimitiveType.Sphere, new Vector3(-2.6f, -1.8f, 0f), 0f, new Vector3(4.8f, 1.9f, 1f), "#EBF5FB", 0.55f, 1),
            new PrimitiveSpec("FarCloud_Bank_B", PrimitiveType.Sphere, new Vector3(4.1f, -5.6f, 0f), 0f, new Vector3(5.2f, 2.0f, 1f), "#EBF5FB", 0.52f, 1),
            new PrimitiveSpec("FarIsland_Shadow_L", PrimitiveType.Sphere, new Vector3(-5.1f, -7.2f, 0f), 0f, new Vector3(3.6f, 1.7f, 1f), "#5DADE2", 0.32f, 0)
        };

        SpawnSpecs(layer.transform, LayerBg, specs);
    }

    private static void BuildMidground(Transform parent)
    {
        GameObject layer = CreateLayerObject(parent, "03_Midground", 1.85f, 0.42f, 9.5f, true);

        PrimitiveSpec[] specs =
        {
            new PrimitiveSpec("MidCloud_A", PrimitiveType.Capsule, new Vector3(-4.6f, 6.4f, 0f), 90f, new Vector3(1.55f, 3.8f, 1f), "#F4F9FD", 0.78f, 0),
            new PrimitiveSpec("MidCloud_B", PrimitiveType.Capsule, new Vector3(4.4f, 3.0f, 0f), 90f, new Vector3(1.45f, 3.4f, 1f), "#F4F9FD", 0.76f, 0),
            new PrimitiveSpec("MidCloud_C", PrimitiveType.Sphere, new Vector3(-1.4f, -2.2f, 0f), 0f, new Vector3(3.1f, 1.55f, 1f), "#EBF3FA", 0.72f, 1),
            new PrimitiveSpec("MidCloud_D", PrimitiveType.Capsule, new Vector3(2.9f, -6.5f, 0f), 90f, new Vector3(1.65f, 4.1f, 1f), "#F4F9FD", 0.78f, 0),
            new PrimitiveSpec("Contrail_Far", PrimitiveType.Quad, new Vector3(-2.9f, 1.4f, 0f), -6f, new Vector3(0.08f, 3.8f, 1f), "#FFFFFF", 0.36f, 2)
        };

        SpawnSpecs(layer.transform, LayerMid, specs);
    }

    private static void BuildPlayfield(Transform parent)
    {
        GameObject layer = CreateLayerObject(parent, "04_Playfield", 3.4f, 0.72f, 9.5f, true);

        PrimitiveSpec[] specs =
        {
            new PrimitiveSpec("Slipstream_L", PrimitiveType.Capsule, new Vector3(-3.3f, 5.2f, 0f), 0f, new Vector3(0.05f, 1.9f, 1f), "#FFFFFF", 0.28f, 0),
            new PrimitiveSpec("Slipstream_R", PrimitiveType.Capsule, new Vector3(3.4f, 1.1f, 0f), 0f, new Vector3(0.05f, 2.2f, 1f), "#FFFFFF", 0.28f, 0),
            new PrimitiveSpec("AirMarker_Center", PrimitiveType.Sphere, new Vector3(0.9f, -3.4f, 0f), 0f, new Vector3(0.14f, 0.14f, 1f), "#EBF5FB", 0.42f, 0),
            new PrimitiveSpec("Slipstream_Low", PrimitiveType.Capsule, new Vector3(-1.8f, -6.8f, 0f), 0f, new Vector3(0.04f, 1.6f, 1f), "#FFFFFF", 0.24f, 0)
        };

        SpawnSpecs(layer.transform, LayerPlay, specs);
    }

    private static void BuildForeground(Transform parent)
    {
        GameObject layer = CreateLayerObject(parent, "05_Foreground", 6.2f, 1.25f, 10.5f, true);

        PrimitiveSpec[] specs =
        {
            new PrimitiveSpec("ForeMist_L", PrimitiveType.Capsule, new Vector3(-5.6f, 6.2f, 0f), 90f, new Vector3(1.9f, 4.6f, 1f), "#FFFFFF", 0.22f, 0),
            new PrimitiveSpec("ForeMist_R", PrimitiveType.Capsule, new Vector3(5.8f, -1.8f, 0f), 90f, new Vector3(2.1f, 4.9f, 1f), "#FFFFFF", 0.20f, 0),
            new PrimitiveSpec("SpeedStreak_01", PrimitiveType.Quad, new Vector3(-4.4f, 2.4f, 0f), 0f, new Vector3(0.04f, 2.6f, 1f), "#FFFFFF", 0.48f, 1),
            new PrimitiveSpec("SpeedStreak_02", PrimitiveType.Quad, new Vector3(4.5f, -5.4f, 0f), 0f, new Vector3(0.045f, 2.9f, 1f), "#FFFFFF", 0.45f, 1)
        };

        SpawnSpecs(layer.transform, LayerFore, specs);
    }

    private static GameObject CreateLayerObject(
        Transform parent,
        string name,
        float scrollSpeed,
        float followFactor,
        float wrapHalfHeight,
        bool wrapChildren)
    {
        GameObject layerObj = new GameObject(name);
        layerObj.transform.SetParent(parent, false);
        layerObj.transform.localPosition = Vector3.zero;
        layerObj.transform.localRotation = Quaternion.identity;
        layerObj.transform.localScale = Vector3.one;

        SkyParallaxLayer2D parallax = layerObj.AddComponent<SkyParallaxLayer2D>();
        parallax.Configure(scrollSpeed, followFactor, wrapHalfHeight, wrapChildren);
        return layerObj;
    }

    private static void SpawnSpecs(Transform parent, string sortingLayerName, PrimitiveSpec[] specs)
    {
        for (int i = 0; i < specs.Length; i++)
        {
            PrimitiveSpec spec = specs[i];
            GameObject go = GameObject.CreatePrimitive(spec.primitive);
            go.name = spec.name;

            Collider col3D = go.GetComponent<Collider>();
            if (col3D != null)
            {
                UnityEngine.Object.DestroyImmediate(col3D);
            }

            MeshRenderer mr = go.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                UnityEngine.Object.DestroyImmediate(mr);
            }

            MeshFilter mf = go.GetComponent<MeshFilter>();
            if (mf != null)
            {
                UnityEngine.Object.DestroyImmediate(mf);
            }

            go.transform.SetParent(parent, false);
            go.transform.localPosition = spec.localPosition;
            go.transform.localRotation = Quaternion.Euler(0f, 0f, spec.rotZ);
            go.transform.localScale = spec.localScale;

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ResolveBuiltinSprite(spec.primitive);
            sr.sortingLayerName = sortingLayerName;
            sr.sortingOrder = spec.orderInLayer;

            Color color = Color.white;
            ColorUtility.TryParseHtmlString(spec.hexColor, out color);
            color.a = spec.alpha;
            sr.color = color;
        }
    }

    private static void AssignExistingObjectSortingLayer(string rootName, string sortingLayerName)
    {
        GameObject target = GameObject.Find(rootName);
        if (target == null)
        {
            return;
        }

        SpriteRenderer[] renderers = target.GetComponentsInChildren<SpriteRenderer>(true);
        for (int i = 0; i < renderers.Length; i++)
        {
            Undo.RecordObject(renderers[i], "Update Sorting Layer");
            renderers[i].sortingLayerName = sortingLayerName;
        }
    }

    private static void LoadBuiltinSprites()
    {
        squareSprite = TryLoadBuiltinSprite("UI/Skin/Background.psd");
        circleSprite = TryLoadBuiltinSprite("UI/Skin/Knob.psd");
        capsuleSprite = TryLoadBuiltinSprite("UI/Skin/UISprite.psd");

        if (squareSprite == null)
        {
            squareSprite = CreateFallbackSprite(PrimitiveType.Quad);
        }
        if (circleSprite == null)
        {
            circleSprite = CreateFallbackSprite(PrimitiveType.Sphere);
        }
        if (capsuleSprite == null)
        {
            capsuleSprite = CreateFallbackSprite(PrimitiveType.Capsule);
        }
    }

    private static Sprite TryLoadBuiltinSprite(string resourcePath)
    {
        return AssetDatabase.GetBuiltinExtraResource<Sprite>(resourcePath);
    }

    private static Sprite ResolveBuiltinSprite(PrimitiveType primitive)
    {
        switch (primitive)
        {
            case PrimitiveType.Sphere:
                return circleSprite;
            case PrimitiveType.Capsule:
                return capsuleSprite;
            default:
                return squareSprite;
        }
    }

    private static Sprite CreateFallbackSprite(PrimitiveType primitive)
    {
        const int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        for (int y = 0; y < size; y++)
        {
            float ny = (y + 0.5f) / size;
            for (int x = 0; x < size; x++)
            {
                float nx = (x + 0.5f) / size;
                float alpha = 1f;
                if (primitive == PrimitiveType.Sphere)
                {
                    float dx = nx - 0.5f;
                    float dy = ny - 0.5f;
                    alpha = (dx * dx + dy * dy <= 0.25f) ? 1f : 0f;
                }
                else if (primitive == PrimitiveType.Capsule)
                {
                    float dx = nx - 0.5f;
                    if (ny < 0.25f)
                    {
                        float dy = (ny - 0.25f) * 2f;
                        alpha = (dx * dx * 4f + dy * dy <= 1f) ? 1f : 0f;
                    }
                    else if (ny > 0.75f)
                    {
                        float dy = (ny - 0.75f) * 2f;
                        alpha = (dx * dx * 4f + dy * dy <= 1f) ? 1f : 0f;
                    }
                    else
                    {
                        alpha = Mathf.Abs(dx) <= 0.5f ? 1f : 0f;
                    }
                }
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
    }

    private static void EnsureSortingLayers(string[] layerNames)
    {
        UnityEngine.Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
        if (assets == null || assets.Length == 0)
        {
            return;
        }

        SerializedObject tagManager = new SerializedObject(assets[0]);
        SerializedProperty sortingLayers = tagManager.FindProperty("m_SortingLayers");
        if (sortingLayers == null)
        {
            return;
        }

        for (int i = 0; i < layerNames.Length; i++)
        {
            string layerName = layerNames[i];
            if (HasSortingLayer(sortingLayers, layerName))
            {
                continue;
            }

            int index = sortingLayers.arraySize;
            sortingLayers.InsertArrayElementAtIndex(index);
            SerializedProperty entry = sortingLayers.GetArrayElementAtIndex(index);
            entry.FindPropertyRelative("name").stringValue = layerName;
            entry.FindPropertyRelative("uniqueID").intValue = Mathf.Abs(layerName.GetHashCode()) + index + 1;
            entry.FindPropertyRelative("locked").boolValue = false;
        }

        tagManager.ApplyModifiedProperties();
    }

    private static bool HasSortingLayer(SerializedProperty sortingLayers, string targetName)
    {
        for (int i = 0; i < sortingLayers.arraySize; i++)
        {
            SerializedProperty entry = sortingLayers.GetArrayElementAtIndex(i);
            if (entry.FindPropertyRelative("name").stringValue == targetName)
            {
                return true;
            }
        }
        return false;
    }
}
