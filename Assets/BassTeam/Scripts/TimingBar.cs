using UnityEngine;

namespace BassTeam
{
    public enum PressResult { Ignored, Hit, Miss, Lost }

    /// <summary>Rules of one bar: the marker, the green zone and the misses. Positions run from 0 to 1.</summary>
    public sealed class TimingBar
    {
        private readonly float sweepTime;
        private readonly float inputLock;
        private readonly float grace;
        private readonly int missesAllowed;
        private float elapsed;

        public float ZoneStart { get; }
        public float ZoneWidth { get; }
        public int Misses { get; private set; }

        /// <summary>The marker travels back and forth and starts on the left.</summary>
        public float MarkerPosition => Mathf.PingPong(elapsed / sweepTime, 1f);

        public bool AcceptsInput => elapsed >= inputLock;

        public bool MarkerInZone =>
            MarkerPosition >= ZoneStart - grace && MarkerPosition <= ZoneStart + ZoneWidth + grace;

        /// <param name="zoneRoll">Random value from 0 to 1. The zone always stays inside the bar.</param>
        public TimingBar(BarSettings settings, float zoneRoll, GameTuning tuning)
        {
            sweepTime = Mathf.Max(0.05f, settings.SweepTime);
            ZoneWidth = Mathf.Clamp01(settings.ZoneWidth);
            ZoneStart = Mathf.Clamp01(zoneRoll) * (1f - ZoneWidth);
            inputLock = tuning.inputLock;
            grace = tuning.hitGrace;
            missesAllowed = tuning.missesAllowed;
        }

        public void Advance(float seconds)
        {
            elapsed += seconds;
        }

        public PressResult Press()
        {
            if (!AcceptsInput)
            {
                return PressResult.Ignored;
            }

            if (MarkerInZone)
            {
                return PressResult.Hit;
            }

            Misses++;
            return Misses >= missesAllowed ? PressResult.Lost : PressResult.Miss;
        }
    }
}
