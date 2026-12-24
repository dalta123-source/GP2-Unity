using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class Bird2DBuilderEditor
{
    private enum ShapeKind
    {
        Triangle,
        Capsule,
        Circle
    }

    private struct PartSpec
    {
        public string name;
        public ShapeKind shape;
        public Vector3 localPosition;
        public float rotZ;
        public Vector3 localScale;
        public string hexColor;
        public int orderInLayer;

        public PartSpec(
            string name,
            ShapeKind shape,
            Vector3 localPosition,
            float rotZ,
            Vector3 localScale,
            string hexColor,
            int orderInLayer)
        {
            this.name = name;
            this.shape = shape;
            this.localPosition = localPosition;
            this.rotZ = rotZ;
            this.localScale = localScale;
            this.hexColor = hexColor;
            this.orderInLayer = orderInLayer;
        }
    }

    private struct BirdInstanceSpec
    {
        public string name;
        public Vector3 position;
        public float rotZ;
        public float scale;

        public BirdInstanceSpec(string name, Vector3 position, float rotZ, float scale)
        {
            this.name = name;
            this.position = position;
            this.rotZ = rotZ;
            this.scale = scale;
        }
    }

    private static readonly PartSpec[] BirdParts =
    {
        new PartSpec("Body", ShapeKind.Capsule, new Vector3(0f, 0f, 0f), 0f, new Vector3(0.24f, 0.72f, 1f), "#F5F6FA", 8),
        new PartSpec("Head", ShapeKind.Circle, new Vector3(0f, 0.36f, 0f), 0f, new Vector3(0.22f, 0.24f, 1f), "#FFFFFF", 9),
        new PartSpec("Beak", ShapeKind.Triangle, new Vector3(0f, 0.54f, 0f), 0f, new Vector3(0.11f, 0.2f, 1f), "#F39C12", 8),
        new PartSpec("Wing_Inner_L", ShapeKind.Triangle, new Vector3(-0.34f, 0.06f, 0f), 82f, new Vector3(0.28f, 0.62f, 1f), "#DCDDE1", 7),
        new PartSpec("Wing_Inner_R", ShapeKind.Triangle, new Vector3(0.34f, 0.06f, 0f), -82f, new Vector3(0.28f, 0.62f, 1f), "#DCDDE1", 7),
        new PartSpec("Wing_Outer_L", ShapeKind.Triangle, new Vector3(-0.72f, -0.08f, 0f), 112f, new Vector3(0.2f, 0.56f, 1f), "#7F8FA6", 7),
        new PartSpec("Wing_Outer_R", ShapeKind.Triangle, new Vector3(0.72f, -0.08f, 0f), -112f, new Vector3(0.2f, 0.56f, 1f), "#7F8FA6", 7),
        new PartSpec("Tail", ShapeKind.Triangle, new Vector3(0f, -0.44f, 0f), 180f, new Vector3(0.26f, 0.34f, 1f), "#B2BEC3", 7)
    };

    private static readonly BirdInstanceSpec[] Flock =
    {
        new BirdInstanceSpec("Bird_01", new Vector3(-2.4f, 3.1f, 0f), -12f, 0.75f),
        new BirdInstanceSpec("Bird_02", new Vector3(-1.65f, 3.65f, 0f), -10f, 0.68f),
        new BirdInstanceSpec("Bird_03", new Vector3(-3.1f, 2.55f, 0f), -15f, 0.64f),
        new BirdInstanceSpec("Bird_04", new Vector3(2.8f, 2.2f, 0f), 14f, 0.72f),
        new BirdInstanceSpec("Bird_05", new Vector3(3.45f, 1.65f, 0f), 16f, 0.62f)
    };

    private static readonly Dictionary<ShapeKind, Sprite> CachedSprites = new Dictionary<ShapeKind, Sprite>();

    [MenuItem("Tools/2D Jet/Create Birds")]
    public static void CreateBirds()
    {
        GameObject existing = GameObject.Find("BirdsRoot");
        if (existing != null)
        {
            Undo.DestroyObjectImmediate(existing);
        }

        GameObject root = new GameObject("BirdsRoot");
        Undo.RegisterCreatedObjectUndo(root, "Create BirdsRoot");
        root.transform.position = Vector3.zero;
        root.transform.rotation = Quaternion.identity;
        root.transform.localScale = Vector3.one;

        for (int i = 0; i < Flock.Length; i++)
        {
            BirdInstanceSpec spec = Flock[i];
            GameObject bird = new GameObject(spec.name);
            bird.transform.SetParent(root.transform, false);
            bird.transform.localPosition = spec.position;
            bird.transform.localRotation = Quaternion.Euler(0f, 0f, spec.rotZ);
            bird.transform.localScale = new Vector3(spec.scale, spec.scale, 1f);

            for (int j = 0; j < BirdParts.Length; j++)
            {
                PartSpec partSpec = BirdParts[j];
                GameObject part = new GameObject(partSpec.name);
                part.transform.SetParent(bird.transform, false);
                part.transform.localPosition = partSpec.localPosition;
                part.transform.localRotation = Quaternion.Euler(0f, 0f, partSpec.rotZ);
                part.transform.localScale = partSpec.localScale;

                SpriteRenderer sr = part.AddComponent<SpriteRenderer>();
                sr.sprite = GetOrCreateSprite(partSpec.shape);
                sr.sortingLayerName = "Default";
                sr.sortingOrder = partSpec.orderInLayer;

                if (ColorUtility.TryParseHtmlString(partSpec.hexColor, out Color color))
                {
                    sr.color = color;
                }
            }
        }

        Selection.activeGameObject = root;
        SceneView.FrameLastActiveSceneView();
    }

    private static Sprite GetOrCreateSprite(ShapeKind kind)
    {
        if (CachedSprites.TryGetValue(kind, out Sprite cached) && cached != null)
        {
            return cached;
        }

        const int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;

        Color clear = new Color(1f, 1f, 1f, 0f);
        Color solid = Color.white;

        for (int y = 0; y < size; y++)
        {
            float ny = (y + 0.5f) / size;
            for (int x = 0; x < size; x++)
            {
                float nx = (x + 0.5f) / size;
                tex.SetPixel(x, y, IsInside(kind, nx, ny) ? solid : clear);
            }
        }

        tex.Apply();
        Sprite sprite = Sprite.Create(tex, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
        sprite.name = "Generated_Bird_" + kind;
        CachedSprites[kind] = sprite;
        return sprite;
    }

    private static bool IsInside(ShapeKind kind, float x, float y)
    {
        switch (kind)
        {
            case ShapeKind.Circle:
            {
                float dx = x - 0.5f;
                float dy = y - 0.5f;
                return (dx * dx + dy * dy) <= 0.25f;
            }

            case ShapeKind.Triangle:
            {
                float halfWidth = 0.5f * (1f - y);
                return Mathf.Abs(x - 0.5f) <= halfWidth;
            }

            case ShapeKind.Capsule:
            {
                float dx = x - 0.5f;
                if (y < 0.25f)
                {
                    float dy = (y - 0.25f) * 2f;
                    return (dx * dx * 4f + dy * dy) <= 1f;
                }
                if (y > 0.75f)
                {
                    float dy = (y - 0.75f) * 2f;
                    return (dx * dx * 4f + dy * dy) <= 1f;
                }
                return Mathf.Abs(dx) <= 0.5f;
            }

            default:
                return true;
        }
    }
}
