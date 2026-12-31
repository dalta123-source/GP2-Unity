using System;

namespace OreMiningGame
{
    public enum GamePhase
    {
        Title,
        Settings,
        Playing,
        Result,
        Shop
    }

    public enum OreKind
    {
        Coal,
        Iron,
        Gold
    }

    [Serializable]
    public class GameSettingsData
    {
        public float masterVolume = 0.8f;
        public bool showHitRangeCircle = true;
        public bool screenShake = true;
    }

    [Serializable]
    public class PlayerUpgradeData
    {
        public int totalGold = 0;

        public int durationLevel = 0;
        public float baseDurationSeconds = 20f;
        public float durationStepSeconds = 5f;
        public int durationBaseCost = 25;
        public int durationCostStep = 20;

        public int powerLevel = 0;
        public float basePickaxePower = 10f;
        public float powerStep = 6f;
        public int powerBaseCost = 20;
        public int powerCostStep = 18;

        public int rangeLevel = 0;
        public float basePickaxeRange = 1.25f;
        public float rangeStep = 0.45f;
        public int rangeBaseCost = 30;
        public int rangeCostStep = 25;

        public float CurrentDuration => baseDurationSeconds + (durationLevel * durationStepSeconds);
        public float CurrentPower => basePickaxePower + (powerLevel * powerStep);
        public float CurrentRange => basePickaxeRange + (rangeLevel * rangeStep);

        public int DurationCost => durationBaseCost + (durationLevel * durationCostStep);
        public int PowerCost => powerBaseCost + (powerLevel * powerCostStep);
        public int RangeCost => rangeBaseCost + (rangeLevel * rangeCostStep);
    }

    [Serializable]
    public class RoundHarvestResult
    {
        public int coalCount;
        public int ironCount;
        public int goldOreCount;
        public int earnedGold;

        public void Reset()
        {
            coalCount = 0;
            ironCount = 0;
            goldOreCount = 0;
            earnedGold = 0;
        }
    }
}
