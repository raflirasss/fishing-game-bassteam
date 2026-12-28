using UnityEngine;

namespace BassTeam
{
    /// <summary>Every number that changes how fishing feels. Edit the asset in the Inspector.</summary>
    [CreateAssetMenu(menuName = "Bass Team/Game Tuning")]
    public sealed class GameTuning : ScriptableObject
    {
        [Header("Difficulty, from the first item to the last")]
        [Tooltip("Seconds the marker needs to cross the bar once, first item.")]
        public float sweepTimeFirst = 1.4f;
        [Tooltip("Seconds the marker needs to cross the bar once, last item.")]
        public float sweepTimeLast = 0.95f;
        [Tooltip("Green zone width as a fraction of the bar, first item.")]
        [Range(0.05f, 1f)] public float zoneWidthFirst = 0.26f;
        [Tooltip("Green zone width as a fraction of the bar, last item.")]
        [Range(0.05f, 1f)] public float zoneWidthLast = 0.16f;
        [Tooltip("Random variation applied to speed and zone width. 0.1 means plus or minus 10%.")]
        [Range(0f, 0.5f)] public float variation = 0.1f;

        [Header("Help after an item gets away")]
        [Tooltip("Added to the zone width for every escape, until the next catch.")]
        [Range(0f, 0.2f)] public float zoneBonusPerEscape = 0.04f;
        [Range(0.05f, 1f)] public float zoneWidthMax = 0.35f;

        [Header("Rules")]
        [Tooltip("Seconds of ignored input after the bar appears.")]
        public float inputLock = 0.2f;
        [Tooltip("Misses in a row before the item gets away.")]
        [Min(1)] public int missesAllowed = 2;
        [Tooltip("Extra reach on both sides of the zone. 0.012 is half the marker, so touching the green counts.")]
        [Range(0f, 0.05f)] public float hitGrace = 0.012f;

        [Header("Pacing, in seconds")]
        public float castTime = 0.55f;
        public float biteWaitMin = 1.5f;
        public float biteWaitMax = 4f;
        [Tooltip("The marker stays frozen this long after a hit.")]
        public float hitPause = 0.1f;
        public float alertTime = 0.5f;
        public float itemFlyTime = 0.6f;
        public float missShakeTime = 0.35f;
        public float escapeMessageTime = 1.4f;
        [Tooltip("The catch buttons stay inactive this long, so a stray click does nothing.")]
        public float catchButtonDelay = 0.4f;
        [Tooltip("The bobber moves up or down once in this time.")]
        [Min(0.05f)] public float bobSeconds = 0.5f;

        [Header("Movement, in pixels")]
        [Tooltip("How high the bobber flies when it is cast.")]
        public float castHeight = 46f;
        [Tooltip("How high the item jumps on its way from the water to Bass.")]
        public float itemFlyHeight = 70f;
        [Tooltip("How far the fishing line hangs down in the middle.")]
        public float lineSag = 14f;
    }
}
