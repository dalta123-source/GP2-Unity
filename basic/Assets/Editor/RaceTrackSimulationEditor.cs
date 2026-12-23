using UnityEditor;
using UnityEngine;

public class RaceTrackSimulationEditor : EditorWindow
{
    private const string DataFolder = "Assets/RaceData";

    private RaceTrackData trackAsset;
    private RaceCarData[] carAssets = new RaceCarData[4];
    private bool autoStartPlay = false;

    [MenuItem("Tools/2D Racing/Track Simulation Editor")]
    public static void OpenWindow()
    {
        RaceTrackSimulationEditor window = GetWindow<RaceTrackSimulationEditor>("2D Race Sim Editor");
        window.minSize = new Vector2(350f, 440f);
    }

    void OnEnable()
    {
        LoadExistingAssets();
    }

    void OnGUI()
    {
        EditorGUILayout.LabelField("2D 트랙 자동 주행 시뮬레이션 (ScriptableObject)", EditorStyles.boldLabel);
        EditorGUILayout.Space(6f);

        EditorGUI.BeginChangeCheck();
        trackAsset = (RaceTrackData)EditorGUILayout.ObjectField("트랙 데이터 에셋", trackAsset, typeof(RaceTrackData), false);
        if (EditorGUI.EndChangeCheck() && trackAsset != null)
        {
            ApplyTrackChanges();
        }

        if (trackAsset != null)
        {
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField("선택된 트랙 설정 (변경 시 씬 즉시 반영)", EditorStyles.miniBoldLabel);

            EditorGUI.BeginChangeCheck();
            RaceTrackData.TrackPreset newPreset = (RaceTrackData.TrackPreset)EditorGUILayout.EnumPopup("트랙 형태", trackAsset.trackPreset);
            float newRadiusX = EditorGUILayout.Slider("트랙 가로 반경", trackAsset.radiusX, 6f, 30f);
            float newRadiusY = EditorGUILayout.Slider("트랙 세로 반경", trackAsset.radiusY, 4f, 22f);
            float newLaneWidth = EditorGUILayout.Slider("차선 간격", trackAsset.laneWidth, 0.8f, 3.0f);
            float newFinish = EditorGUILayout.Slider("완주 거리", trackAsset.finishDistance, 60f, 500f);
            bool newLoop = EditorGUILayout.Toggle("순환 트랙 반복", trackAsset.loopTrack);

            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(trackAsset, "Modify RaceTrackData");
                trackAsset.trackPreset = newPreset;
                trackAsset.radiusX = newRadiusX;
                trackAsset.radiusY = newRadiusY;
                trackAsset.laneWidth = newLaneWidth;
                trackAsset.finishDistance = newFinish;
                trackAsset.loopTrack = newLoop;
                ApplyTrackChanges();
            }
            EditorGUILayout.EndVertical();
        }
        else
        {
            EditorGUILayout.HelpBox("연결된 트랙 에셋이 없습니다. 아래 버튼으로 기본 에셋을 생성하거나 기존 .asset을 지정하세요.", MessageType.Info);
        }

        EditorGUILayout.Space(6f);
        for (int i = 0; i < carAssets.Length; i++)
        {
            carAssets[i] = (RaceCarData)EditorGUILayout.ObjectField("차량 데이터 " + (i + 1), carAssets[i], typeof(RaceCarData), false);
        }

        autoStartPlay = EditorGUILayout.Toggle("생성 후 바로 Play", autoStartPlay);
        EditorGUILayout.Space(8f);

        if (GUILayout.Button("기본 ScriptableObject 에셋 자동 생성", GUILayout.Height(28f)))
        {
            CreateDefaultAssets();
            BuildSimulationScene();
        }

        if (GUILayout.Button("트랙 + 4대 자동 주행 씬 생성 / 갱신", GUILayout.Height(34f)))
        {
            BuildSimulationScene();
        }

        if (GUILayout.Button("기존 시뮬레이션 오브젝트 삭제", GUILayout.Height(26f)))
        {
            ClearSimulationRoot();
        }
    }

    private void LoadExistingAssets()
    {
        if (trackAsset == null)
        {
            trackAsset = AssetDatabase.LoadAssetAtPath<RaceTrackData>(DataFolder + "/DefaultTrack.asset");
        }

        string[] defaultCarNames = { "Sprinter", "DriftMaster", "Endurance", "CustomRaceCar" };
        for (int i = 0; i < carAssets.Length; i++)
        {
            if (carAssets[i] == null)
            {
                carAssets[i] = AssetDatabase.LoadAssetAtPath<RaceCarData>(DataFolder + "/" + defaultCarNames[i] + "Data.asset");
            }
        }
    }

    private void ApplyTrackChanges()
    {
        if (trackAsset == null)
        {
            return;
        }

        trackAsset.waypoints = GenerateWaypoints(trackAsset);
        EditorUtility.SetDirty(trackAsset);
        AssetDatabase.SaveAssets();

        if (GameObject.Find("RaceSimulationRoot") != null)
        {
            BuildSimulationScene();
        }
    }

    private void EnsureDataFolder()
    {
        if (!AssetDatabase.IsValidFolder(DataFolder))
        {
            AssetDatabase.CreateFolder("Assets", "RaceData");
        }
    }

    private void CreateDefaultAssets()
    {
        EnsureDataFolder();

        string trackPath = DataFolder + "/DefaultTrack.asset";
        trackAsset = AssetDatabase.LoadAssetAtPath<RaceTrackData>(trackPath);
        if (trackAsset == null)
        {
            trackAsset = CreateInstance<RaceTrackData>();
            trackAsset.trackPreset = RaceTrackData.TrackPreset.Oval;
            trackAsset.radiusX = 12f;
            trackAsset.radiusY = 7f;
            trackAsset.laneWidth = 1.4f;
            trackAsset.finishDistance = 180f;
            trackAsset.loopTrack = true;
            AssetDatabase.CreateAsset(trackAsset, trackPath);
        }
        trackAsset.waypoints = GenerateWaypoints(trackAsset);
        EditorUtility.SetDirty(trackAsset);

        float lane = trackAsset.laneWidth;
        carAssets[0] = CreateOrLoadCar("Sprinter", RaceCarData.ShapeType.Square,
            new Color(0.95f, 0.25f, 0.25f), new Vector2(0.65f, 1.3f),
            -1.5f * lane, 0f, 3.5f, 95f, 85f, 0.65f, 24f, 6.5f, 4.2f);

        carAssets[1] = CreateOrLoadCar("DriftMaster", RaceCarData.ShapeType.Triangle,
            new Color(0.2f, 0.65f, 1f), new Vector2(0.95f, 1.25f),
            -0.5f * lane, 2.5f, 2.0f, 120f, 100f, 0.92f, 21f, 4.8f, 3.4f);

        carAssets[2] = CreateOrLoadCar("Endurance", RaceCarData.ShapeType.Circle,
            new Color(0.25f, 0.85f, 0.45f), new Vector2(0.9f, 0.9f),
            0.5f * lane, 5.0f, 1.5f, 85f, 140f, 0.78f, 19.5f, 3.6f, 2.1f);

        carAssets[3] = CreateOrLoadCar("CustomRaceCar", RaceCarData.ShapeType.Square,
            new Color(1f, 0.8f, 0.2f), new Vector2(0.75f, 1.25f),
            1.5f * lane, 1.2f, 2.5f, 100f, 110f, 0.72f, 22f, 4.5f, 3.0f);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private RaceCarData CreateOrLoadCar(
        string carName,
        RaceCarData.ShapeType shape,
        Color color,
        Vector2 size,
        float laneOffset,
        float startOffset,
        float startSpeed,
        float turnSpeed,
        float fuel,
        float driftAbility,
        float maxSpeed,
        float acceleration,
        float fuelBurnRate)
    {
        string path = DataFolder + "/" + carName + "Data.asset";
        RaceCarData asset = AssetDatabase.LoadAssetAtPath<RaceCarData>(path);
        if (asset == null)
        {
            asset = CreateInstance<RaceCarData>();
            AssetDatabase.CreateAsset(asset, path);
        }

        asset.carName = carName;
        asset.shapeType = shape;
        asset.bodyColor = color;
        asset.bodySize = size;
        asset.laneOffset = laneOffset;
        asset.startOffset = startOffset;
        asset.startSpeed = startSpeed;
        asset.turnSpeed = turnSpeed;
        asset.fuel = fuel;
        asset.driftAbility = driftAbility;
        asset.maxSpeed = maxSpeed;
        asset.acceleration = acceleration;
        asset.fuelBurnRate = fuelBurnRate;

        EditorUtility.SetDirty(asset);
        return asset;
    }

    private void ClearSimulationRoot()
    {
        GameObject existing = GameObject.Find("RaceSimulationRoot");
        if (existing != null)
        {
            Undo.DestroyObjectImmediate(existing);
        }
    }

    private Vector2[] GenerateWaypoints(RaceTrackData data)
    {
        int count = 36;
        Vector2[] pts = new Vector2[count];
        for (int i = 0; i < count; i++)
        {
            float t = (float)i / count * Mathf.PI * 2f;
            if (data.trackPreset == RaceTrackData.TrackPreset.Oval)
            {
                pts[i] = new Vector2(Mathf.Cos(t) * data.radiusX, Mathf.Sin(t) * data.radiusY);
            }
            else if (data.trackPreset == RaceTrackData.TrackPreset.FigureEight)
            {
                pts[i] = new Vector2(Mathf.Sin(t) * data.radiusX, Mathf.Sin(t * 2f) * data.radiusY * 0.65f);
            }
            else
            {
                float wobble = 1f + 0.28f * Mathf.Sin(t * 3f);
                pts[i] = new Vector2(Mathf.Cos(t) * data.radiusX * wobble, Mathf.Sin(t) * data.radiusY * wobble);
            }
        }
        return pts;
    }

    private void BuildSimulationScene()
    {
        if (trackAsset == null || carAssets[0] == null)
        {
            CreateDefaultAssets();
        }

        trackAsset.waypoints = GenerateWaypoints(trackAsset);
        EditorUtility.SetDirty(trackAsset);
        AssetDatabase.SaveAssets();

        ClearSimulationRoot();

        GameObject root = new GameObject("RaceSimulationRoot");
        Undo.RegisterCreatedObjectUndo(root, "Create RaceSimulationRoot");

        Vector2[] waypoints = trackAsset.waypoints;

        GameObject trackObj = new GameObject("TrackLine");
        trackObj.transform.SetParent(root.transform);
        LineRenderer lr = trackObj.AddComponent<LineRenderer>();
        lr.useWorldSpace = true;
        lr.loop = trackAsset.loopTrack;
        lr.positionCount = waypoints.Length;
        lr.startWidth = trackAsset.laneWidth * 4.4f;
        lr.endWidth = trackAsset.laneWidth * 4.4f;
        lr.sortingOrder = -2;
        Shader lineShader = Shader.Find("Sprites/Default");
        if (lineShader != null)
        {
            lr.material = new Material(lineShader);
        }
        lr.startColor = new Color(0.22f, 0.24f, 0.28f, 1f);
        lr.endColor = new Color(0.22f, 0.24f, 0.28f, 1f);
        for (int i = 0; i < waypoints.Length; i++)
        {
            lr.SetPosition(i, new Vector3(waypoints[i].x, waypoints[i].y, 0f));
        }

        GameObject startLineObj = new GameObject("StartFinishLine");
        startLineObj.transform.SetParent(root.transform);
        SpriteRenderer startSr = startLineObj.AddComponent<SpriteRenderer>();
        Texture2D whiteTex = new Texture2D(1, 1);
        whiteTex.SetPixel(0, 0, Color.white);
        whiteTex.Apply();
        startSr.sprite = Sprite.Create(whiteTex, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
        startSr.color = Color.white;
        startSr.sortingOrder = -1;
        Vector2 p0 = waypoints[0];
        Vector2 p1 = waypoints[1];
        Vector2 tangent = (p1 - p0).normalized;
        float lineAngle = Mathf.Atan2(tangent.y, tangent.x) * Mathf.Rad2Deg;
        startLineObj.transform.position = new Vector3(p0.x, p0.y, 0f);
        startLineObj.transform.rotation = Quaternion.Euler(0f, 0f, lineAngle);
        startLineObj.transform.localScale = new Vector3(0.35f, trackAsset.laneWidth * 4.4f, 1f);

        for (int i = 0; i < carAssets.Length; i++)
        {
            if (carAssets[i] == null)
            {
                continue;
            }
            GameObject carObj = new GameObject(carAssets[i].carName);
            carObj.transform.SetParent(root.transform);
            TrackCarFollower follower = carObj.AddComponent<TrackCarFollower>();
            follower.carData = carAssets[i];
            follower.trackData = trackAsset;
        }

        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.orthographic = true;
            cam.orthographicSize = Mathf.Max(trackAsset.radiusX * 0.72f, trackAsset.radiusY * 1.35f) + 3f;
            cam.transform.position = new Vector3(0f, 0f, -10f);
        }

        Selection.activeGameObject = root;
        if (autoStartPlay && !EditorApplication.isPlaying)
        {
            EditorApplication.isPlaying = true;
        }
    }
}
