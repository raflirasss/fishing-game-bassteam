using UnityEngine;

namespace BassTeam
{
    /// <summary>Glints that blink at random places on the lake.</summary>
    public sealed class WaterSparkles : MonoBehaviour
    {
        [SerializeField] private Flipbook[] sparkles;
        [Tooltip("Longest wait before the same glint shows up again, in seconds.")]
        [SerializeField] private float longestPause = 1.6f;
        [Tooltip("Glints appear inside this object. Move and resize it in the scene.")]
        [SerializeField] private RectTransform lakeArea;
        [Tooltip("Where Bass stands. No glints here.")]
        [SerializeField] private RectTransform freeArea;

        private float[] pauses;

        private void Awake()
        {
            pauses = new float[sparkles.Length];
            for (int i = 0; i < pauses.Length; i++)
            {
                pauses[i] = Random.Range(0f, longestPause);
            }
        }

        private void Update()
        {
            for (int i = 0; i < sparkles.Length; i++)
            {
                if (sparkles[i].IsPlaying)
                {
                    continue;
                }

                pauses[i] -= Time.deltaTime;
                if (pauses[i] <= 0f)
                {
                    pauses[i] = Random.Range(0.1f, longestPause);
                    Vector2Int place = FindPlace();
                    PixelLayout.Place((RectTransform)sparkles[i].transform, place.x, place.y);
                    sparkles[i].Restart();
                }
            }
        }

        private Vector2Int FindPlace()
        {
            RectInt lake = AreaOf(lakeArea);
            RectInt keepFree = AreaOf(freeArea);
            var place = new Vector2Int(Random.Range(lake.xMin, lake.xMax), Random.Range(lake.yMin, lake.yMax));
            if (keepFree.Contains(place))
            {
                place.y = Random.Range(lake.yMin, keepFree.yMin);
            }

            return place;
        }

        private static RectInt AreaOf(RectTransform area)
        {
            return new RectInt(Vector2Int.RoundToInt(PixelLayout.TopLeft(area)),
                Vector2Int.RoundToInt(area.rect.size));
        }
    }
}
