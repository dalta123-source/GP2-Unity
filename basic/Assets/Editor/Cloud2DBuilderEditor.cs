using UnityEditor;
using UnityEngine;

public static class Cloud2DBuilderEditor
{
    private struct PuffSpec
    {
        public string name;
        public Vector3 localPosition;
        public Vector3 localScale;
        public string hexColor;
        public float alpha;
        public int orderInLayer;

        public PuffSpec(
            string name,
            Vector3 localPosition,
            Vector3 localScale,
            string hexColor,
            float alpha,
            int orderInLayer)
        {
            this.name = name;
            this.localPosition = localPosition;
            this.localScale = localScale;
            this.hexColor = hexColor;
            this.alpha = alpha;
            this.orderInLayer = orderInLayer;
        }
    }

    private struct CloudClusterSpec
    {
        public string name;
        public Vector3 position;
        public float scale;

        public CloudClusterSpec(string name, Vector3 position, float scale)
        {
            this.name = name;
            this.position = position;
            this.scale = scale;
        }
    }

    private static readonly PuffSpec[] PuffTemplate =
    {
        new PuffSpec("Shadow_Base", new Vector3(0.18f, -0.22f, 0f), new Vector3(3.1f, 1.35f, 1f), "#B8D0E8", 0.55f, -3),
        new PuffSpec("Puff_Center", new Vector3(0f, 0.08f, 0f), new Vector3(2.2f, 1.55f, 1f), "#F4F8FC", 0.92f, -2),
        new PuffSpec("Puff_Left", new Vector3(-1.05f, -0.05f, 0f), new Vector3(1.65f, 1.2f, 1f), "#ECF3FA", 0.88f, -2),
        new PuffSpec("Puff_Right", new Vector3(1.08f, -0.02f, 0f), new Vector3(1.7f, 1.22f, 1f), "#ECF3FA", 0.88f, -2),
        new PuffSpec("Highlight_Top", new Vector3(-0.22f, 0.34f, 0f), new Vector3(1.45f, 0.85f, 1f), "#FFFFFF", 0.95f, -1)
    };

    private static readonly CloudClusterSpec[] DefaultClouds =
    {
        new CloudClusterSpec("Cloud_01", new Vector3(-4.2f, 2.6f, 0f), 1.15f),
        new CloudClusterSpec("Cloud_02", new Vector3(4.5f, 1.4f, 0f), 0.95f),
        new CloudClusterSpec("Cloud_03", new Vector3(-3.6f, -2.5f, 0f), 0.85f),
        new CloudClusterSpec("Cloud_04", new Vector3(3.8f, -2.8f, 0f), 1.25f)
    };

    private static Sprite cachedCircleSprite;

    [MenuItem("Tools/2D Jet/Create Clouds")]
    public static void CreateClouds()
    {
        GameObject existing = GameObject.Find("CloudsRoot");
        if (existing != null)
        {
            Undo.DestroyObjectImmediate(existing);
        }

        GameObject root = new GameObject("CloudsRoot");
        Undo.RegisterCreatedObjectUndo(root, "Create CloudsRoot");
        root.transform.position = Vector3.zero;
        root.transform.rotation = Quaternion.identity;
        root.transform.localScale = Vector3.one;

        Sprite circleSprite = GetOrCreateCircleSprite();

        for (int i = 0; i < DefaultClouds.Length; i++)
        {
            CloudClusterSpec cluster = DefaultClouds[i];
            GameObject cloud = new GameObject(cluster.name);
            cloud.transform.SetParent(root.transform, false);
            cloud.transform.localPosition = cluster.position;
            cloud.transform.localRotation = Quaternion.identity;
            cloud.transform.localScale = new Vector3(cluster.scale, cluster.scale, 1f);

            for (int j = 0; j < PuffTemplate.Length; j++)
            {
                PuffSpec puff = PuffTemplate[j];
                GameObject puffObj = new GameObject(puff.name);
                puffObj.transform.SetParent(cloud.transform, false);
                puffObj.transform.localPosition = puff.localPosition;
                puffObj.transform.localRotation = Quaternion.identity;
                puffObj.transform.localScale = puff.localScale;

                SpriteRenderer sr = puffObj.AddComponent<SpriteRenderer>();
                sr.sprite = circleSprite;
                sr.sortingLayerName = "Default";
                sr.sortingOrder = puff.orderInLayer;

                Color color = Color.white;
                ColorUtility.TryParseHtmlString(puff.hexColor, out color);
                color.a = puff.alpha;
                sr.color = color;
            }
        }

        Selection.activeGameObject = root;
        SceneView.FrameLastActiveSceneView();
    }

    private static Sprite GetOrCreateCircleSprite()
    {
        if (cachedCircleSprite != null)
        {
            return cachedCircleSprite;
        }

        const int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;

        for (int y = 0; y < size; y++)
        {
            float ny = (y + 0.5f) / size - 0.5f;
            for (int x = 0; x < size; x++)
            {
                float nx = (x + 0.5f) / size - 0.5f;
                float dist = Mathf.Sqrt(nx * nx + ny * ny) * 2f;
                float alpha = Mathf.Clamp01(1f - Mathf.SmoothStep(0.72f, 1.0f, dist));
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        tex.Apply();
        cachedCircleSprite = Sprite.Create(tex, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
        cachedCircleSprite.name = "Generated_SoftCloudCircle";
        return cachedCircleSprite;
    }
}
