using System.Collections;
using UnityEngine;

namespace BassTeam
{
    /// <summary>Shows a TimingBar. Frame, zone and marker are separate sprites.</summary>
    public sealed class TimingBarView : MonoBehaviour
    {
        [SerializeField] private RectTransform zone;
        [SerializeField] private RectTransform marker;
        [Tooltip("White copy of the zone, blinks on a hit.")]
        [SerializeField] private RectTransform flash;
        [Tooltip("Thickness of the frame left and right of the track, in pixels.")]
        [SerializeField] private int trackInset = 4;

        [Header("Miss")]
        [SerializeField] private int shakePixels = 2;
        [Tooltip("Seconds per movement.")]
        [SerializeField] private float shakeStep = 0.04f;

        [Header("Hit")]
        [SerializeField] private int flashCount = 3;
        [Tooltip("Seconds the zone stays white, and the same time green again.")]
        [SerializeField] private float flashStep = 0.09f;

        private RectTransform frame;
        private Vector2 home;
        private TimingBar bar;

        /// <summary>Follows the width of the bar in the scene.</summary>
        private float TrackWidth => frame.rect.width - trackInset * 2;

        private void Awake()
        {
            frame = (RectTransform)transform;
            home = PixelLayout.TopLeft(frame);
        }

        public void Show(TimingBar target)
        {
            bar = target;
            gameObject.SetActive(true);
            PixelLayout.Place(frame, home.x, home.y);
            flash.gameObject.SetActive(false);

            float left = Mathf.Round(bar.ZoneStart * TrackWidth);
            float right = Mathf.Round((bar.ZoneStart + bar.ZoneWidth) * TrackWidth);
            foreach (RectTransform part in new[] { zone, flash })
            {
                PixelLayout.Resize(part, right - left, part.rect.height);
                PixelLayout.Place(part, trackInset + left, PixelLayout.TopLeft(part).y);
            }

            Refresh();
        }

        public void Refresh()
        {
            float center = trackInset + bar.MarkerPosition * TrackWidth;
            PixelLayout.Place(marker, center - marker.rect.width * 0.5f, PixelLayout.TopLeft(marker).y);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        public void Flash()
        {
            StartCoroutine(Blink());
        }

        private IEnumerator Blink()
        {
            for (int i = 0; i < flashCount * 2; i++)
            {
                flash.gameObject.SetActive(i % 2 == 0);
                yield return new WaitForSeconds(flashStep);
            }
        }

        public IEnumerator Shake(float seconds)
        {
            int side = 1;
            for (float elapsed = 0f; elapsed < seconds; elapsed += shakeStep)
            {
                PixelLayout.Place(frame, home.x + side * shakePixels, home.y);
                side = -side;
                yield return new WaitForSeconds(shakeStep);
            }

            PixelLayout.Place(frame, home.x, home.y);
        }
    }
}
