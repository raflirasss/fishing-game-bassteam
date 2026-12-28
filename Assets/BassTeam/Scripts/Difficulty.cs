using UnityEngine;

namespace BassTeam
{
    public readonly struct BarSettings
    {
        public readonly float SweepTime;
        public readonly float ZoneWidth;

        public BarSettings(float sweepTime, float zoneWidth)
        {
            SweepTime = sweepTime;
            ZoneWidth = zoneWidth;
        }
    }

    public static class Difficulty
    {
        /// <param name="caught">Items already caught, so 0 is the first item.</param>
        /// <param name="escapes">Items that got away since the last catch.</param>
        /// <param name="sweepRoll">Random value from -1 to 1.</param>
        /// <param name="zoneRoll">Random value from -1 to 1.</param>
        public static BarSettings For(GameTuning tuning, int caught, int total, int escapes,
            float sweepRoll, float zoneRoll)
        {
            float progress = total > 1 ? Mathf.Clamp01(caught / (float)(total - 1)) : 0f;
            float sweep = Mathf.Lerp(tuning.sweepTimeFirst, tuning.sweepTimeLast, progress);
            float zone = Mathf.Lerp(tuning.zoneWidthFirst, tuning.zoneWidthLast, progress);

            sweep *= 1f + tuning.variation * Mathf.Clamp(sweepRoll, -1f, 1f);
            zone *= 1f + tuning.variation * Mathf.Clamp(zoneRoll, -1f, 1f);
            zone += tuning.zoneBonusPerEscape * escapes;

            return new BarSettings(sweep, Mathf.Min(zone, tuning.zoneWidthMax));
        }
    }
}
