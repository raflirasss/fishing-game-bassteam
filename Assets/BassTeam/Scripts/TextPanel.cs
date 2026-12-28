using TMPro;
using UnityEngine;

namespace BassTeam
{
    /// <summary>
    /// A box that fits its text. Type the text into the label in the scene.
    /// The box keeps the center and the top edge it has in the scene.
    /// </summary>
    public sealed class TextPanel : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;
        [Tooltip("Space between text and border, in pixels.")]
        [SerializeField] private int paddingX = 16;
        [SerializeField] private int paddingY = 8;

        public void Show()
        {
            gameObject.SetActive(true);
            Fit();
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        /// <summary>Also available in the Editor: right-click the component and choose "Fit to text".</summary>
        [ContextMenu("Fit to text")]
        public void Fit()
        {
            var panel = (RectTransform)transform;
            float center = PixelLayout.Center(panel).x;
            float top = PixelLayout.TopLeft(panel).y;
            Vector2 size = label.GetPreferredValues(label.text, PixelRoot.Width, 0f);

            // An even width keeps the center on a whole pixel.
            float width = Mathf.Ceil((size.x + paddingX * 2) * 0.5f) * 2f;
            float height = Mathf.Ceil(size.y);
            PixelLayout.Resize(panel, width, height + paddingY * 2);
            PixelLayout.Place(panel, center - width * 0.5f, top);
            PixelLayout.Resize(label.rectTransform, width, height);
            PixelLayout.Place(label.rectTransform, 0f, paddingY);
        }
    }
}
