using TMPro;
using UnityEngine;

namespace BassTeam
{
    /// <summary>A box that fits its text and stays horizontally centered.</summary>
    public sealed class TextPanel : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;
        [SerializeField] private int centerX = PixelRoot.Width / 2;
        [SerializeField] private int top;
        [SerializeField] private int paddingX = 16;
        [SerializeField] private int paddingY = 8;

        public void Show(string message)
        {
            gameObject.SetActive(true);
            label.text = message;
            Vector2 size = label.GetPreferredValues(message, PixelRoot.Width, 0f);

            // An even width keeps the center on a whole pixel.
            float width = Mathf.Ceil((size.x + paddingX * 2) * 0.5f) * 2f;
            float height = Mathf.Ceil(size.y) + paddingY * 2;
            var panel = (RectTransform)transform;
            PixelLayout.Resize(panel, width, height);
            PixelLayout.Place(panel, centerX - width * 0.5f, top);
            PixelLayout.Resize(label.rectTransform, width, height - paddingY * 2);
            PixelLayout.Place(label.rectTransform, 0f, paddingY);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
