using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class Jet2DBuilderEditor
{
    private enum ShapeKind
    {
        Square,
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

    private static readonly PartSpec[] Parts =
    {
        new PartSpec("Fuselage_Core", ShapeKind.Capsule, new Vector3(0f, 0f, 0f), 0f, new Vector3(0.85f, 3.2f, 1f), "#B8C2CC", 2),
        new PartSpec("Fuselage_Spine", ShapeKind.Square, new Vector3(0f, -0.1f, 0f), 0f, new Vector3(0.36f, 2.5f, 1f), "#8C98A4", 3),
        new PartSpec("Nose_Cone", ShapeKind.Triangle, new Vector3(0f, 1.95f, 0f), 0f, new Vector3(0.62f, 1.35f, 1f), "#D5DDE5", 3),
        new PartSpec("Radome_Tip", ShapeKind.Triangle, new Vector3(0f, 2.45f, 0f), 0f, new Vector3(0.26f, 0.55f, 1f), "#2F3640", 4),
        new PartSpec("Canopy_Outer", ShapeKind.Capsule, new Vector3(0f, 0.95f, 0f), 0f, new Vector3(0.42f, 1.05f, 1f), "#1E272E", 5),
        new PartSpec("Canopy_Glass", ShapeKind.Capsule, new Vector3(0f, 0.98f, 0f), 0f, new Vector3(0.32f, 0.88f, 1f), "#4BCFFA", 6),
        new PartSpec("Intake_L", ShapeKind.Square, new Vector3(-0.48f, 0.45f, 0f), 0f, new Vector3(0.24f, 1.15f, 1f), "#636E72", 1),
        new PartSpec("Intake_R", ShapeKind.Square, new Vector3(0.48f, 0.45f, 0f), 0f, new Vector3(0.24f, 1.15f, 1f), "#636E72", 1),
        new PartSpec("Wing_Main_L", ShapeKind.Triangle, new Vector3(-1.35f, -0.25f, 0f), 102f, new Vector3(1.15f, 2.25f, 1f), "#9AA6B2", 1),
        new PartSpec("Wing_Main_R", ShapeKind.Triangle, new Vector3(1.35f, -0.25f, 0f), -102f, new Vector3(1.15f, 2.25f, 1f), "#9AA6B2", 1),
        new PartSpec("Wing_Tip_L", ShapeKind.Square, new Vector3(-2.35f, -0.58f, 0f), 0f, new Vector3(0.12f, 0.75f, 1f), "#D63031", 2),
        new PartSpec("Wing_Tip_R", ShapeKind.Square, new Vector3(2.35f, -0.58f, 0f), 0f, new Vector3(0.12f, 0.75f, 1f), "#D63031", 2),
        new PartSpec("Tailplane_L", ShapeKind.Triangle, new Vector3(-0.85f, -1.48f, 0f), 108f, new Vector3(0.62f, 1.15f, 1f), "#8C98A4", 1),
        new PartSpec("Tailplane_R", ShapeKind.Triangle, new Vector3(0.85f, -1.48f, 0f), -108f, new Vector3(0.62f, 1.15f, 1f), "#8C98A4", 1),
        new PartSpec("VertFin_L", ShapeKind.Square, new Vector3(-0.34f, -1.35f, 0f), 8f, new Vector3(0.12f, 0.95f, 1f), "#57606F", 4),
        new PartSpec("VertFin_R", ShapeKind.Square, new Vector3(0.34f, -1.35f, 0f), -8f, new Vector3(0.12f, 0.95f, 1f), "#57606F", 4),
        new PartSpec("Nozzle_L", ShapeKind.Square, new Vector3(-0.24f, -1.72f, 0f), 0f, new Vector3(0.24f, 0.34f, 1f), "#2F3542", 2),
        new PartSpec("Nozzle_R", ShapeKind.Square, new Vector3(0.24f, -1.72f, 0f), 0f, new Vector3(0.24f, 0.34f, 1f), "#2F3542", 2),
        new PartSpec("Afterburner_L", ShapeKind.Circle, new Vector3(-0.24f, -2.02f, 0f), 0f, new Vector3(0.2f, 0.48f, 1f), "#FFA502", 0),
        new PartSpec("Afterburner_R", ShapeKind.Circle, new Vector3(0.24f, -2.02f, 0f), 0f, new Vector3(0.2f, 0.48f, 1f), "#FFA502", 0)
    };

    private static readonly Dictionary<ShapeKind, Sprite> CachedSprites = new Dictionary<ShapeKind, Sprite>();

    [MenuItem("Tools/2D Jet/Create 20-Part Jet")]
    public static void CreateJet()
    {
        GameObject existing = GameObject.Find("JetRoot");
        if (existing != null)
        {
            Undo.DestroyObjectImmediate(existing);
        }

        GameObject root = new GameObject("JetRoot");
        Undo.RegisterCreatedObjectUndo(root, "Create JetRoot");

        root.transform.position = Vector3.zero;
        root.transform.rotation = Quaternion.identity;
        root.transform.localScale = Vector3.one;

        Rigidbody2D rb = root.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;
        rb.linearDamping = 1.5f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        CapsuleCollider2D col = root.AddComponent<CapsuleCollider2D>();
        col.direction = CapsuleDirection2D.Vertical;
        col.offset = new Vector2(0f, 0.1f);
        col.size = new Vector2(1.1f, 4.4f);

        for (int i = 0; i < Parts.Length; i++)
        {
            PartSpec spec = Parts[i];
            GameObject part = new GameObject(spec.name);
            part.transform.SetParent(root.transform, false);
            part.transform.localPosition = spec.localPosition;
            part.transform.localRotation = Quaternion.Euler(0f, 0f, spec.rotZ);
            part.transform.localScale = spec.localScale;

            SpriteRenderer sr = part.AddComponent<SpriteRenderer>();
            sr.sprite = GetOrCreateSprite(spec.shape);
            sr.sortingLayerName = "Default";
            sr.sortingOrder = spec.orderInLayer;

            if (ColorUtility.TryParseHtmlString(spec.hexColor, out Color parsedColor))
            {
                sr.color = parsedColor;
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
        sprite.name = "Generated_" + kind;
        CachedSprites[kind] = sprite;
        return sprite;
    }

    private static bool IsInside(ShapeKind kind, float x, float y)
    {
        switch (kind)
        {
            case ShapeKind.Square:
                return true;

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
