using System.Collections;
using UnityEngine;

namespace BassTeam
{
    /// <summary>Splashes, stars and small movements around the fishing loop. All on the pixel grid.</summary>
    public sealed class FishingEffects : MonoBehaviour
    {
        private const float Frame = 1f / 12f;

        /// <summary>Height above the resting place, one step per frame.</summary>
        private static readonly int[] AlertPop = { -4, 6, 3, 0 };
        private static readonly int[] ItemBounce = { 0, 7, 11, 12, 11, 7, 0, 4, 5, 4, 0 };
        private static readonly int[] TugDepth = { 0, 3, 5, 3 };

        [SerializeField] private Flipbook splash;
        [SerializeField] private Flipbook smallSplash;
        [SerializeField] private Flipbook bigSplash;
        [SerializeField] private Flipbook ripple;
        [SerializeField] private Flipbook burst;
        [SerializeField] private Flipbook shine;
        [SerializeField] private Confetti confetti;
        [SerializeField] private RectTransform alert;
        [SerializeField] private Vector2 alertHome = new Vector2(440f, 194f);

        /// <summary>How far the bobber is pulled under right now while something is on the hook.</summary>
        public static float Tug(float elapsed)
        {
            return TugDepth[Mathf.FloorToInt(elapsed / Frame) % TugDepth.Length];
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
            StartCoroutine(Move(alert, alertHome, AlertPop));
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

            yield return Move(item, home, ItemBounce);
        }

        public void HideShine()
        {
            shine.gameObject.SetActive(false);
        }

        public void Celebrate()
        {
            confetti.Play();
        }

        private static IEnumerator Move(RectTransform target, Vector2 home, int[] heights)
        {
            foreach (int height in heights)
            {
                PixelLayout.Place(target, home.x, home.y - height);
                yield return new WaitForSeconds(Frame);
            }
        }

        private static void CenterOn(RectTransform effect, RectTransform item)
        {
            Vector2 offset = (item.sizeDelta - effect.sizeDelta) * 0.5f;
            PixelLayout.Place(effect, item.anchoredPosition.x + offset.x, -item.anchoredPosition.y + offset.y);
        }
    }
}
