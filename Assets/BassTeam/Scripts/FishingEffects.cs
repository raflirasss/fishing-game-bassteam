using System.Collections;
using UnityEngine;

namespace BassTeam
{
    /// <summary>Splashes, stars and small movements around the fishing loop. All on the pixel grid.</summary>
    public sealed class FishingEffects : MonoBehaviour
    {
        [Tooltip("Holds the splashes and the ripple. The game puts its center on the bobber.")]
        [SerializeField] private RectTransform waterSpot;
        [SerializeField] private Flipbook splash;
        [SerializeField] private Flipbook smallSplash;
        [SerializeField] private Flipbook bigSplash;
        [SerializeField] private Flipbook ripple;
        [SerializeField] private Flipbook burst;
        [SerializeField] private Flipbook shine;
        [SerializeField] private Confetti confetti;
        [SerializeField] private RectTransform alert;

        [Header("Small movements, one number per step, in pixels")]
        [SerializeField] private float stepsPerSecond = 12f;
        [Tooltip("Height of the exclamation mark above its place in the scene.")]
        [SerializeField] private int[] alertPop = { -4, 6, 3, 0 };
        [Tooltip("Height of the item above Bass when it arrives.")]
        [SerializeField] private int[] itemBounce = { 0, 7, 11, 12, 11, 7, 0, 4, 5, 4, 0 };
        [Tooltip("How deep the bobber is pulled under, repeated.")]
        [SerializeField] private int[] tugDepth = { 0, 3, 5, 3 };

        private Vector2 alertHome;

        private void Awake()
        {
            alertHome = PixelLayout.TopLeft(alert);
        }

        public void PlaceWaterSpot(Vector2 center)
        {
            Vector2 corner = center - waterSpot.rect.size * 0.5f;
            PixelLayout.Place(waterSpot, corner.x, corner.y);
        }

        /// <summary>How far the bobber is pulled under right now while something is on the hook.</summary>
        public float Tug(float elapsed)
        {
            return tugDepth[Mathf.FloorToInt(elapsed * stepsPerSecond) % tugDepth.Length];
        }

        public void Land()
        {
            splash.Restart();
            ripple.Restart();
        }

        public void Escape()
        {
            smallSplash.Restart();
            ripple.Restart();
        }

        public void ShowAlert()
        {
            alert.gameObject.SetActive(true);
            StartCoroutine(Move(alert, alertHome, alertPop));
        }

        public void HideAlert()
        {
            alert.gameObject.SetActive(false);
        }

        public void LeaveWater()
        {
            bigSplash.Restart();
            ripple.Restart();
            shine.gameObject.SetActive(true);
        }

        /// <summary>Keeps the stars around the item while it moves.</summary>
        public void Follow(RectTransform item)
        {
            CenterOn((RectTransform)shine.transform, item);
        }

        /// <summary>The item arrives above Bass: stars fly out and it hops twice.</summary>
        public IEnumerator Arrive(RectTransform item, Vector2 home, bool last)
        {
            CenterOn((RectTransform)burst.transform, item);
            burst.Restart();
            if (last)
            {
                confetti.Play();
            }

            yield return Move(item, home, itemBounce);
        }

        public void HideShine()
        {
            shine.gameObject.SetActive(false);
        }

        public void Celebrate()
        {
            confetti.Play();
        }

        private IEnumerator Move(RectTransform target, Vector2 home, int[] heights)
        {
            foreach (int height in heights)
            {
                PixelLayout.Place(target, home.x, home.y - height);
                yield return new WaitForSeconds(1f / stepsPerSecond);
            }
        }

        private static void CenterOn(RectTransform effect, RectTransform item)
        {
            Vector2 corner = PixelLayout.Center(item) - effect.rect.size * 0.5f;
            PixelLayout.Place(effect, corner.x, corner.y);
        }
    }
}
