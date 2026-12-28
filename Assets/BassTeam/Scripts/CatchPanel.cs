using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BassTeam
{
    /// <summary>"You've got Jay's Kitchen Knife" with its two buttons. Mouse only, so Space cannot press them.</summary>
    public sealed class CatchPanel : MonoBehaviour
    {
        /// <summary>The pixel font is only sharp in these sizes.</summary>
        private const int BigText = 32;
        private const int SmallText = 16;

        [SerializeField] private RectTransform banner;
        [SerializeField] private TMP_Text itemLabel;
        [SerializeField] private Button readLetterButton;
        [SerializeField] private Button keepFishingButton;

        [Header("Banner width in pixels, grows with the item name")]
        [SerializeField] private int minBannerWidth = 160;
        [Tooltip("Longer names switch to the small text size.")]
        [SerializeField] private int maxTextWidth = 580;
        [SerializeField] private int padding = 16;

        public event Action ReadLetter;
        public event Action KeepFishing;

        private void Awake()
        {
            readLetterButton.onClick.AddListener(() => ReadLetter?.Invoke());
            keepFishingButton.onClick.AddListener(() => KeepFishing?.Invoke());
        }

        public void Show(string itemName, float buttonDelay)
        {
            gameObject.SetActive(true);
            FitBanner(itemName);
            StartCoroutine(EnableButtons(buttonDelay));
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        private void FitBanner(string itemName)
        {
            itemLabel.fontSize = BigText;
            float textWidth = itemLabel.GetPreferredValues(itemName).x;
            if (textWidth > maxTextWidth)
            {
                itemLabel.fontSize = SmallText;
                textWidth = Mathf.Min(maxTextWidth, itemLabel.GetPreferredValues(itemName).x);
            }

            itemLabel.text = itemName;
            Vector2 center = PixelLayout.Center(banner);
            float top = PixelLayout.TopLeft(banner).y;
            float width = Mathf.Ceil(Mathf.Max(textWidth + padding * 2, minBannerWidth) * 0.5f) * 2f;
            PixelLayout.Resize(banner, width, banner.rect.height);
            PixelLayout.Place(banner, center.x - width * 0.5f, top);
        }

        private IEnumerator EnableButtons(float delay)
        {
            readLetterButton.interactable = false;
            keepFishingButton.interactable = false;
            yield return new WaitForSeconds(delay);
            readLetterButton.interactable = true;
            keepFishingButton.interactable = true;
        }
    }
}
