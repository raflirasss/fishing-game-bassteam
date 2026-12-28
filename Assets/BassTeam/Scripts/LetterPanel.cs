using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BassTeam
{
    /// <summary>
    /// One letter on paper. Text runs beside the photo first and uses the full width below it.
    /// Photo and voice note are optional. Page width, photo size and margins follow the scene.
    /// </summary>
    public sealed class LetterPanel : MonoBehaviour
    {
        /// <summary>The pixel font is only sharp in these sizes. Line heights belong to the font.</summary>
        private const int BigText = 32;
        private const int SmallText = 16;
        private const int BigLine = 40;
        private const int SmallLine = 20;
        private const int PhotoBorder = 1;

        [SerializeField] private RectTransform viewport;
        [SerializeField] private RectTransform content;
        [SerializeField] private PixelScroll scroll;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text textBeside;
        [SerializeField] private TMP_Text textBelow;
        [SerializeField] private RectTransform photoFrame;
        [SerializeField] private RawImage photo;
        [SerializeField] private VoiceNote voiceNote;
        [SerializeField] private Button backButton;

        [Header("Space in pixels")]
        [Tooltip("Between text and photo.")]
        [SerializeField] private int photoGap = 12;
        [Tooltip("Between title and letter.")]
        [SerializeField] private int titleGap = 4;

        private int pageWidth;
        private int heightWithVoice;
        private int heightWithoutVoice;
        private int photoMax;
        private int photoTop;

        public event Action CloseRequested;

        public bool IsOpen => gameObject.activeSelf;
        public bool IsVoicePlaying => voiceNote.IsPlaying;

        private void Awake()
        {
            backButton.onClick.AddListener(() => CloseRequested?.Invoke());
            pageWidth = Mathf.RoundToInt(content.rect.width);
            heightWithVoice = Mathf.RoundToInt(viewport.rect.height);

            // Without a voice note the text goes down to the same margin as at the top.
            float paperHeight = ((RectTransform)viewport.parent).rect.height;
            heightWithoutVoice = Mathf.RoundToInt(paperHeight - PixelLayout.TopLeft(viewport).y * 2f);
            photoMax = Mathf.RoundToInt(Mathf.Min(photo.rectTransform.rect.width, photo.rectTransform.rect.height));
            photoTop = Mathf.RoundToInt(PixelLayout.TopLeft(photoFrame).y) + PhotoBorder;
        }

        public void Show(PersonData person)
        {
            gameObject.SetActive(true);
            bool hasVoice = person.voice != null;
            if (hasVoice)
            {
                voiceNote.Show(person.voice, person.waveform);
            }
            else
            {
                voiceNote.Hide();
            }

            Vector2Int photoSize = ShowPhoto(person.photo);
            float photoBottom = photoSize.y > 0 ? photoTop + photoSize.y : 0f;
            int column = photoSize.x > 0 ? pageWidth - photoSize.x - photoGap : pageWidth;
            float textTop = ShowTitle(person.FullItemName, column) + titleGap;
            float textBottom = ShowText(person.letter, column, textTop, photoBottom);

            PixelLayout.Resize(viewport, viewport.rect.width, hasVoice ? heightWithVoice : heightWithoutVoice);
            PixelLayout.Resize(content, pageWidth, Mathf.Max(textBottom, photoBottom + photoTop));
            scroll.Rebuild();
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        /// <summary>Largest size with the original proportions that fits in a square of `max` pixels.</summary>
        public static Vector2Int FitPhoto(int width, int height, int max)
        {
            float scale = Mathf.Min(max / (float)width, max / (float)height);
            return new Vector2Int(
                Mathf.Max(1, Mathf.RoundToInt(width * scale)),
                Mathf.Max(1, Mathf.RoundToInt(height * scale)));
        }

        private Vector2Int ShowPhoto(Texture2D picture)
        {
            photoFrame.gameObject.SetActive(picture != null);
            if (picture == null)
            {
                return Vector2Int.zero;
            }

            Vector2Int size = FitPhoto(picture.width, picture.height, photoMax);
            photo.texture = picture;
            PixelLayout.Resize(photoFrame, size.x + PhotoBorder * 2, size.y + PhotoBorder * 2);
            PixelLayout.Place(photoFrame, pageWidth - size.x - PhotoBorder, photoTop - PhotoBorder);
            PixelLayout.Resize(photo.rectTransform, size.x, size.y);
            PixelLayout.Place(photo.rectTransform, PhotoBorder, PhotoBorder);
            return size;
        }

        /// <returns>The height of the title.</returns>
        private float ShowTitle(string text, int width)
        {
            title.fontSize = BigText;
            bool fits = title.GetPreferredValues(text, width, 0f).y <= BigLine * 2 + 1;
            foreach (string word in text.Split(' '))
            {
                fits &= title.GetPreferredValues(word).x <= width;
            }

            title.fontSize = fits ? BigText : SmallText;
            title.text = text;
            PixelLayout.Resize(title.rectTransform, width, 0f);
            title.ForceMeshUpdate();
            return title.textInfo.lineCount * (fits ? BigLine : SmallLine);
        }

        /// <returns>The bottom edge of the text.</returns>
        private float ShowText(string letter, int column, float top, float photoBottom)
        {
            // Lines that touch the photo stay in the narrow column.
            int narrowLines = Mathf.Max(0, Mathf.CeilToInt((photoBottom - top) / SmallLine));
            PixelLayout.Place(textBeside.rectTransform, 0f, top);
            PixelLayout.Resize(textBeside.rectTransform, column, 0f);
            textBeside.text = letter;
            textBeside.ForceMeshUpdate();

            TMP_TextInfo info = textBeside.textInfo;
            if (info.lineCount <= narrowLines)
            {
                textBelow.text = string.Empty;
                return top + info.lineCount * SmallLine;
            }

            int firstCharacter = info.lineInfo[narrowLines].firstCharacterIndex;
            int split = narrowLines == 0 ? 0 : info.characterInfo[firstCharacter].index;
            textBeside.text = letter.Substring(0, split);
            textBelow.text = letter.Substring(split);
            float belowTop = top + narrowLines * SmallLine;
            PixelLayout.Place(textBelow.rectTransform, 0f, belowTop);
            textBelow.ForceMeshUpdate();
            return belowTop + textBelow.textInfo.lineCount * SmallLine;
        }
    }
}
