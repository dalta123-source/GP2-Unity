using UnityEngine;

[CreateAssetMenu(fileName = "NewRaceTrackData", menuName = "2D Racing/Race Track Data")]
public class RaceTrackData : ScriptableObject
{
    public enum TrackPreset
    {
        Oval,
        FigureEight,
        HairpinCircuit
    }

    [Header("트랙 설정")]
    public TrackPreset trackPreset = TrackPreset.Oval;
    public float radiusX = 12f;
    public float radiusY = 7f;
    public float laneWidth = 1.4f;
    public float finishDistance = 180f;
    public bool loopTrack = true;
    public Vector2[] waypoints;
}
