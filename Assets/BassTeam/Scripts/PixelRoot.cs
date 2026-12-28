using UnityEngine;

namespace BassTeam
{
    /// <summary>Keeps the 640x360 root at the largest whole-number scale, centered on whole pixels.</summary>
    [ExecuteAlways]
    [DefaultExecutionOrder(-200)]
    [RequireComponent(typeof(Canvas))]
    public sealed class PixelRoot : MonoBehaviour
    {
        public const int Width = 640;
        public const int Height = 360;

        [SerializeField] private RectTransform root;

        private Canvas canvas;

        public static int ScaleFor(int screenWidth, int screenHeight)
        {
            return Mathf.Max(1, Mathf.Min(screenWidth / Width, screenHeight / Height));
        }

        private void Awake()
        {
            if (Application.isPlaying)
            {
                // Runs before every other script, so they all see positions on whole pixels.
                PixelLayout.SnapChildren(root);
            }
        }

        private void OnEnable()
        {
            canvas = GetComponent<Canvas>();
            Apply();
        }

        private void Update()
        {
            Apply();
        }

        private void Apply()
        {
            if (root == null)
            {
                return;
            }

            Vector2 screen = canvas.renderingDisplaySize;
            int screenWidth = Mathf.RoundToInt(screen.x);
            int screenHeight = Mathf.RoundToInt(screen.y);
            int scale = ScaleFor(screenWidth, screenHeight);
            var offset = new Vector2(
                Mathf.Floor((screenWidth - Width * scale) * 0.5f) / scale,
                Mathf.Floor((screenHeight - Height * scale) * 0.5f) / scale);

            if (!Mathf.Approximately(canvas.scaleFactor, scale))
            {
                canvas.scaleFactor = scale;
            }

            if (root.anchoredPosition != offset)
            {
                root.anchoredPosition = offset;
            }
        }
    }
}
