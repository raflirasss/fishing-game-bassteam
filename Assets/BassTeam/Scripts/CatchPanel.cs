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
        private const int BigText = 32;
        private const int SmallText = 16;
        private const int MaxTextWidth = 580;
        private const int Padding = 16;

        [SerializeField] private RectTransform banner;
        [SerializeField] private TMP_Text itemLabel;
        [SerializeField] private Button readLetterButton;
        [SerializeField] private Button keepFishingButton;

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
            if (textWidth > MaxTextWidth)
            {
                itemLabel.fontSize = SmallText;
                textWidth = Mathf.Min(MaxTextWidth, itemLabel.GetPreferredValues(itemName).x);
            }

            itemLabel.text = itemName;
            float width = Mathf.Ceil(Mathf.Max(textWidth + Padding * 2, 160f) * 0.5f) * 2f;
            PixelLayout.Resize(banner, width, banner.sizeDelta.y);
            PixelLayout.Place(banner, (PixelRoot.Width - width) * 0.5f, -banner.anchoredPosition.y);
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
