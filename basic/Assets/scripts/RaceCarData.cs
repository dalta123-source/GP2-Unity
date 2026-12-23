using UnityEngine;

[CreateAssetMenu(fileName = "NewRaceCarData", menuName = "2D Racing/Race Car Data")]
public class RaceCarData : ScriptableObject
{
    public enum ShapeType
    {
        Square,
        Triangle,
        Circle
    }

    [Header("기본 외형")]
    public string carName = "RaceCar";
    public ShapeType shapeType = ShapeType.Square;
    public Color bodyColor = Color.red;
    public Vector2 bodySize = new Vector2(0.7f, 1.3f);

    [Header("출발 설정")]
    public float laneOffset = 0f;
    public float startOffset = 0f;

    [Header("주행 스탯")]
    public float startSpeed = 2f;
    public float turnSpeed = 95f;
    public float fuel = 100f;
    [Range(0f, 1f)]
    public float driftAbility = 0.75f;
    public float maxSpeed = 20f;
    public float acceleration = 4f;
    public float fuelBurnRate = 3f;
}
