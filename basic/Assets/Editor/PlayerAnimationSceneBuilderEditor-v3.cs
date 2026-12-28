#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public static class PlayerAnimationSceneBuilderEditor
{
    private const string OutputFolder = "Assets/GeneratedPlayer";
    private const string ControllerPath = OutputFolder + "/PlayerAnimator.controller";
    private const string PlayerObjectName = "Player";

    private static readonly string[] StateNames =
    {
        "Idle",
        "Walk",
        "Attack",
        "Hit",
        "Death",
        "Idle2"
    };

    private static readonly Color BodyColor = new Color(0.39f, 0.48f, 0.96f, 1f);
    private static readonly Color HandColor = new Color(0.55f, 0.63f, 0.98f, 1f);
    private static readonly Color WeaponColor = Color.white;

    [MenuItem("Tools/Player/Place Animated Player In Scene")]
    public static void PlaceAnimatedPlayerInScene()
    {
        EnsureFolderExists(OutputFolder);

        AnimatorController controller = CreateOrLoadController();

        GameObject existing = GameObject.Find(PlayerObjectName);
        if (existing != null)
        {
            Undo.DestroyObjectImmediate(existing);
        }

        GameObject player = new GameObject(PlayerObjectName);
        Undo.RegisterCreatedObjectUndo(player, "Place Animated Player");

        player.transform.position = Vector3.zero;
        TryAssignPlayerTag(player);

        Rigidbody2D rb2d = player.AddComponent<Rigidbody2D>();
        rb2d.gravityScale = 2.5f;
        rb2d.constraints = RigidbodyConstraints2D.FreezeRotation;

        BoxCollider2D boxCollider = player.AddComponent<BoxCollider2D>();
        boxCollider.offset = new Vector2(0f, 0f);
        boxCollider.size = new Vector2(0.95f, 2.05f);

        Animator animator = player.AddComponent<Animator>();
        animator.runtimeAnimatorController = controller;
        animator.applyRootMotion = false;

        player.AddComponent<PlayerAnimationController>();

        BuildCharacterParts(player.transform);

        Selection.activeGameObject = player;
        SceneView.lastActiveSceneView?.FrameSelected();

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[PlayerAnimationSceneBuilderEditor] 파츠형 Player 오브젝트와 Animator Controller(Idle, Walk, Attack, Hit, Death, Idle2) 배치가 완료되었습니다.");
    }

    private static void BuildCharacterParts(Transform root)
    {
        Sprite rectSprite = CreateRectSprite();
        Sprite roundedSprite = CreateRoundedRectSprite(64, 16);

        // 파란 세로 직사각형 몸통
        CreateSpritePart(
            parent: root,
            partName: "Body",
            localPosition: new Vector3(0f, 0f, 0f),
            localScale: new Vector3(0.95f, 2.05f, 1f),
            sprite: rectSprite,
            color: BodyColor,
            sortingOrder: 0
        );

        // 몸통 하단 앞쪽 둥근 사각형 손
        CreateSpritePart(
            parent: root,
            partName: "LeftHand",
            localPosition: new Vector3(-0.04f, -0.50f, 0f),
            localScale: new Vector3(0.42f, 0.42f, 1f),
            sprite: roundedSprite,
            color: HandColor,
            sortingOrder: 2
        );

        // 오른쪽 수직 무기 피벗 (손 위치 기준 회전용)
        GameObject weaponPivot = new GameObject("WeaponPivot");
        weaponPivot.transform.SetParent(root, false);
        weaponPivot.transform.localPosition = new Vector3(0.84f, -0.02f, 0f);

        // 무기 손잡이 하단
        CreateSpritePart(
            parent: weaponPivot.transform,
            partName: "WeaponHandleBottom",
            localPosition: new Vector3(0f, -0.26f, 0f),
            localScale: new Vector3(0.24f, 0.28f, 1f),
            sprite: rectSprite,
            color: WeaponColor,
            sortingOrder: 1
        );

        // 무기 손잡이 상단(칼날 연결부)
        CreateSpritePart(
            parent: weaponPivot.transform,
            partName: "WeaponGrip",
            localPosition: new Vector3(0f, 0.24f, 0f),
            localScale: new Vector3(0.24f, 0.26f, 1f),
            sprite: rectSprite,
            color: WeaponColor,
            sortingOrder: 1
        );

        // 위로 길게 뻗은 흰색 칼날
        CreateSpritePart(
            parent: weaponPivot.transform,
            partName: "WeaponBlade",
            localPosition: new Vector3(0f, 1.54f, 0f),
            localScale: new Vector3(0.35f, 2.36f, 1f),
            sprite: rectSprite,
            color: WeaponColor,
            sortingOrder: 1
        );

        // 무기를 감싸는 오른쪽 둥근 사각형 손
        CreateSpritePart(
            parent: weaponPivot.transform,
            partName: "RightHand",
            localPosition: new Vector3(0f, 0f, 0f),
            localScale: new Vector3(0.42f, 0.42f, 1f),
            sprite: roundedSprite,
            color: HandColor,
            sortingOrder: 3
        );
    }

    private static GameObject CreateSpritePart(
        Transform parent,
        string partName,
        Vector3 localPosition,
        Vector3 localScale,
        Sprite sprite,
        Color color,
        int sortingOrder)
    {
        GameObject part = new GameObject(partName);
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;

        SpriteRenderer renderer = part.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        renderer.sortingOrder = sortingOrder;

        return part;
    }

    private static AnimatorController CreateOrLoadController()
    {
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        if (controller == null)
        {
            controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
        }

        AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;

        for (int i = 0; i < StateNames.Length; i++)
        {
            string stateName = StateNames[i];
            AnimatorState state = FindState(stateMachine, stateName);

            if (state == null)
            {
                Vector3 nodePosition = new Vector3(260f, i * 65f, 0f);
                state = stateMachine.AddState(stateName, nodePosition);
            }

            if (state.motion == null)
            {
                string clipPath = $"{OutputFolder}/{stateName}.anim";
                AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);

                if (clip == null)
                {
                    clip = new AnimationClip { name = stateName };
                    if (stateName == "Idle" || stateName == "Walk" || stateName == "Idle2")
                    {
                        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
                        settings.loopTime = true;
                        AnimationUtility.SetAnimationClipSettings(clip, settings);
                    }
                    AssetDatabase.CreateAsset(clip, clipPath);
                }

                state.motion = clip;
            }

            if (stateName == "Idle")
            {
                stateMachine.defaultState = state;
            }
        }

        return controller;
    }

    private static AnimatorState FindState(AnimatorStateMachine stateMachine, string stateName)
    {
        foreach (ChildAnimatorState child in stateMachine.states)
        {
            if (child.state != null && child.state.name == stateName)
            {
                return child.state;
            }
        }

        return null;
    }

    private static void EnsureFolderExists(string assetFolderPath)
    {
        if (AssetDatabase.IsValidFolder(assetFolderPath))
        {
            return;
        }

        string parent = Path.GetDirectoryName(assetFolderPath)?.Replace('\\', '/');
        string folderName = Path.GetFileName(assetFolderPath);

        if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
        {
            EnsureFolderExists(parent);
        }

        AssetDatabase.CreateFolder(parent, folderName);
    }

    private static void TryAssignPlayerTag(GameObject target)
    {
        foreach (string tag in UnityEditorInternal.InternalEditorUtility.tags)
        {
            if (tag == "Player")
            {
                target.tag = "Player";
                return;
            }
        }
    }

    private static Sprite CreateRectSprite()
    {
        Texture2D tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[16 * 16];
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = Color.white;
        }
        tex.SetPixels(pixels);
        tex.Apply();

        return Sprite.Create(tex, new Rect(0f, 0f, 16f, 16f), new Vector2(0.5f, 0.5f), 16f);
    }

    private static Sprite CreateRoundedRectSprite(int size, int cornerRadius)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        Color[] pixels = new Color[size * size];

        float innerMin = cornerRadius;
        float innerMax = size - 1 - cornerRadius;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float clampedX = Mathf.Clamp(x, innerMin, innerMax);
                float clampedY = Mathf.Clamp(y, innerMin, innerMax);
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(clampedX, clampedY));
                float alpha = Mathf.Clamp01(cornerRadius + 0.5f - dist);
                pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();

        return Sprite.Create(tex, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
    }
}
#endif
