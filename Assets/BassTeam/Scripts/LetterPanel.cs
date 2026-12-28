using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BassTeam
{
    /// <summary>
    /// One letter on paper. Text runs beside the photo first and uses the full width below it.
    /// Photo and voice note are optional.
    /// </summary>
    public sealed class LetterPanel : MonoBehaviour
    {
        private const int PageWidth = 368;
        private const int HeightWithVoice = 264;
        private const int HeightWithoutVoice = 308;
        private const int PhotoMax = 116;
        private const int PhotoTop = 2;
        private const int PhotoGap = 12;
        private const int BigText = 32;
        private const int SmallText = 16;
        private const int BigLine = 40;
        private const int SmallLine = 20;
        private const int TitleGap = 4;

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

        public event Action CloseRequested;

        public bool IsOpen => gameObject.activeSelf;
        public bool IsVoicePlaying => voiceNote.IsPlaying;

        private void Awake()
        {
            backButton.onClick.AddListener(() => CloseRequested?.Invoke());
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
            float photoBottom = photoSize.y > 0 ? PhotoTop + photoSize.y : 0f;
            int column = photoSize.x > 0 ? PageWidth - photoSize.x - PhotoGap : PageWidth;
            float textTop = ShowTitle(person.FullItemName, column) + TitleGap;
            float textBottom = ShowText(person.letter, column, textTop, photoBottom);

            PixelLayout.Resize(viewport, viewport.sizeDelta.x, hasVoice ? HeightWithVoice : HeightWithoutVoice);
            PixelLayout.Resize(content, PageWidth, Mathf.Max(textBottom, photoBottom + PhotoTop));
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

            Vector2Int size = FitPhoto(picture.width, picture.height, PhotoMax);
            photo.texture = picture;
            PixelLayout.Resize(photo.rectTransform, size.x, size.y);
            PixelLayout.Resize(photoFrame, size.x + 2, size.y + 2);
            PixelLayout.Place(photoFrame, PageWidth - size.x - 1, PhotoTop - 1);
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
