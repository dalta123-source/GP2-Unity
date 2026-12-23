using UnityEngine;

public class TrackCarFollower : MonoBehaviour
{
    public RaceCarData carData;
    public RaceTrackData trackData;

    private string carName = "RaceCar";
    private RaceCarData.ShapeType shapeType = RaceCarData.ShapeType.Square;
    private Color bodyColor = Color.red;
    private Vector2 bodySize = new Vector2(0.7f, 1.3f);
    private Vector2[] waypoints;
    private bool loopTrack = true;
    private float laneOffset = 0f;
    private float startOffset = 0f;
    private float speed = 2f;
    private float turnSpeed = 95f;
    private float fuel = 100f;
    private float driftAbility = 0.75f;
    private float maxSpeed = 20f;
    private float acceleration = 4f;
    private float fuelBurnRate = 3f;
    private float finishDistance = 180f;

    private int currentIndex = 0;
    private float segmentDistance = 0f;
    private float traveledDistance = 0f;
    private bool finished = false;
    private bool outOfFuel = false;

    void Start()
    {
        if (carData != null)
        {
            carName = carData.carName;
            shapeType = carData.shapeType;
            bodyColor = carData.bodyColor;
            bodySize = carData.bodySize;
            laneOffset = carData.laneOffset;
            startOffset = carData.startOffset;
            speed = carData.startSpeed;
            turnSpeed = carData.turnSpeed;
            fuel = carData.fuel;
            driftAbility = carData.driftAbility;
            maxSpeed = carData.maxSpeed;
            acceleration = carData.acceleration;
            fuelBurnRate = carData.fuelBurnRate;
        }

        if (trackData != null)
        {
            waypoints = trackData.waypoints;
            loopTrack = trackData.loopTrack;
            finishDistance = trackData.finishDistance;
        }

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null)
        {
            sr = gameObject.AddComponent<SpriteRenderer>();
        }

        int size = 64;
        Texture2D tex = new Texture2D(size, size);
        Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
        float radius = size * 0.5f;
        for (int y = 0; y < size; y++)
        {
            float triHalf = (1f - (float)y / (size - 1)) * (size * 0.5f);
            for (int x = 0; x < size; x++)
            {
                bool inside = true;
                if (shapeType == RaceCarData.ShapeType.Triangle)
                {
                    inside = Mathf.Abs(x - center.x) <= triHalf;
                }
                else if (shapeType == RaceCarData.ShapeType.Circle)
                {
                    inside = Vector2.Distance(new Vector2(x, y), center) <= radius;
                }
                tex.SetPixel(x, y, inside ? Color.white : Color.clear);
            }
        }
        tex.Apply();
        sr.sprite = Sprite.Create(tex, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
        sr.color = bodyColor;
        transform.localScale = new Vector3(bodySize.x, bodySize.y, 1f);

        speed = Mathf.Clamp(speed, 0f, maxSpeed);
        fuel = Mathf.Max(0f, fuel);
        driftAbility = Mathf.Clamp01(driftAbility);

        if (waypoints != null && waypoints.Length >= 2)
        {
            float remain = Mathf.Max(0f, startOffset);
            while (remain > 0f)
            {
                int nextIndex = (currentIndex + 1) % waypoints.Length;
                float segLen = Mathf.Max(0.001f, Vector2.Distance(waypoints[currentIndex], waypoints[nextIndex]));
                if (segmentDistance + remain < segLen)
                {
                    segmentDistance += remain;
                    remain = 0f;
                }
                else
                {
                    remain -= (segLen - segmentDistance);
                    segmentDistance = 0f;
                    currentIndex = nextIndex;
                }
            }
            traveledDistance = startOffset;

            int targetIdx = (currentIndex + 1) % waypoints.Length;
            Vector2 a = waypoints[currentIndex];
            Vector2 b = waypoints[targetIdx];
            float len = Mathf.Max(0.001f, Vector2.Distance(a, b));
            Vector2 dir = (b - a) / len;
            Vector2 right = new Vector2(dir.y, -dir.x);
            Vector2 pos = Vector2.Lerp(a, b, segmentDistance / len) + right * laneOffset;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
            transform.position = new Vector3(pos.x, pos.y, 0f);
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }

    void Update()
    {
        if (finished || outOfFuel || waypoints == null || waypoints.Length < 2)
        {
            return;
        }

        if (fuel <= 0f)
        {
            fuel = 0f;
            speed = 0f;
            outOfFuel = true;
            Debug.Log(carName + " 연료 소진! 주행 거리: " + traveledDistance.ToString("F1"));
            return;
        }

        int nextIdx = (currentIndex + 1) % waypoints.Length;
        int afterIdx = (currentIndex + 2) % waypoints.Length;
        Vector2 curDir = (waypoints[nextIdx] - waypoints[currentIndex]).normalized;
        Vector2 nextDir = (waypoints[afterIdx] - waypoints[nextIdx]).normalized;
        float cornerAngle = Vector2.Angle(curDir, nextDir);
        float cornerFactor = Mathf.Clamp01(cornerAngle / 45f);

        float dt = Time.deltaTime;
        float driftPenalty = cornerFactor * (1f - driftAbility) * 0.55f;
        float effectiveMaxSpeed = maxSpeed * (1f - driftPenalty);

        speed += acceleration * dt;
        if (speed > effectiveMaxSpeed)
        {
            speed = Mathf.Lerp(speed, effectiveMaxSpeed, dt * 3.5f);
        }

        float step = speed * dt;
        traveledDistance += step;
        segmentDistance += step;

        float burnMultiplier = 1f + cornerFactor * (1f - driftAbility) * 0.5f;
        fuel = Mathf.Max(0f, fuel - fuelBurnRate * burnMultiplier * dt);

        while (segmentDistance >= Mathf.Max(0.001f, Vector2.Distance(waypoints[currentIndex], waypoints[nextIdx])))
        {
            float segLen = Mathf.Max(0.001f, Vector2.Distance(waypoints[currentIndex], waypoints[nextIdx]));
            segmentDistance -= segLen;
            if (!loopTrack && nextIdx == waypoints.Length - 1)
            {
                finished = true;
                Debug.Log(carName + " 완주! 남은 연료: " + fuel.ToString("F1"));
                return;
            }
            currentIndex = nextIdx;
            nextIdx = (currentIndex + 1) % waypoints.Length;
        }

        Vector2 pA = waypoints[currentIndex];
        Vector2 pB = waypoints[nextIdx];
        float curLen = Mathf.Max(0.001f, Vector2.Distance(pA, pB));
        Vector2 dir = (pB - pA) / curLen;
        Vector2 right = new Vector2(dir.y, -dir.x);
        Vector2 pos = Vector2.Lerp(pA, pB, segmentDistance / curLen) + right * laneOffset;
        transform.position = new Vector3(pos.x, pos.y, 0f);

        float slipAngle = cornerFactor * (1f - driftAbility) * 28f;
        float targetAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f + slipAngle;
        Quaternion targetRot = Quaternion.Euler(0f, 0f, targetAngle);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, turnSpeed * 3.5f * dt);

        if (traveledDistance >= finishDistance)
        {
            finished = true;
            Debug.Log(carName + " 완주! 남은 연료: " + fuel.ToString("F1"));
        }
    }
}
