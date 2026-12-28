using System.Collections;
using UnityEngine;

namespace BassTeam
{
    /// <summary>Shows a TimingBar. Frame, zone and marker are separate sprites.</summary>
    public sealed class TimingBarView : MonoBehaviour
    {
        private const float ShakeStep = 0.04f;
        private const int ShakePixels = 2;

        [SerializeField] private RectTransform zone;
        [SerializeField] private RectTransform marker;
        [Tooltip("Left edge and width of the track inside the frame, in pixels.")]
        [SerializeField] private int trackLeft = 4;
        [SerializeField] private int trackWidth = 292;

        private RectTransform frame;
        private Vector2 home;
        private TimingBar bar;

        private void Awake()
        {
            frame = (RectTransform)transform;
            home = frame.anchoredPosition;
        }

        public void Show(TimingBar target)
        {
            bar = target;
            gameObject.SetActive(true);
            frame.anchoredPosition = home;

            float left = Mathf.Round(bar.ZoneStart * trackWidth);
            float right = Mathf.Round((bar.ZoneStart + bar.ZoneWidth) * trackWidth);
            PixelLayout.Resize(zone, right - left, zone.sizeDelta.y);
            PixelLayout.Place(zone, trackLeft + left, -zone.anchoredPosition.y);
            Refresh();
        }

        public void Refresh()
        {
            float center = trackLeft + bar.MarkerPosition * trackWidth;
            PixelLayout.Place(marker, center - marker.sizeDelta.x * 0.5f, -marker.anchoredPosition.y);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        public IEnumerator Shake(float seconds)
        {
            int side = 1;
            for (float elapsed = 0f; elapsed < seconds; elapsed += ShakeStep)
            {
                frame.anchoredPosition = home + new Vector2(side * ShakePixels, 0f);
                side = -side;
                yield return new WaitForSeconds(ShakeStep);
            }

            frame.anchoredPosition = home;
        }
    }
}
