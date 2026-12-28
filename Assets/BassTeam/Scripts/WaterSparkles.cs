using UnityEngine;

namespace BassTeam
{
    /// <summary>Glints that blink at random places on the lake.</summary>
    public sealed class WaterSparkles : MonoBehaviour
    {
        private const float LongestPause = 1.6f;

        [SerializeField] private Flipbook[] sparkles;
        [Tooltip("The lake, in game pixels from the top left.")]
        [SerializeField] private RectInt lake = new RectInt(12, 130, 616, 140);
        [Tooltip("Where Bass stands. No glints here.")]
        [SerializeField] private RectInt keepFree = new RectInt(262, 180, 116, 110);

        private float[] pauses;

        private void Awake()
        {
            pauses = new float[sparkles.Length];
            for (int i = 0; i < pauses.Length; i++)
            {
                pauses[i] = Random.Range(0f, LongestPause);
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
                    pauses[i] = Random.Range(0.1f, LongestPause);
                    Vector2Int place = FindPlace();
                    PixelLayout.Place((RectTransform)sparkles[i].transform, place.x, place.y);
                    sparkles[i].Restart();
                }
            }
        }

        private Vector2Int FindPlace()
        {
            var place = new Vector2Int(Random.Range(lake.xMin, lake.xMax), Random.Range(lake.yMin, lake.yMax));
            if (keepFree.Contains(place))
            {
                place.y = Random.Range(lake.yMin, keepFree.yMin);
            }

            return place;
        }
    }
}
