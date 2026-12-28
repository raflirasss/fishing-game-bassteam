using UnityEngine;
using UnityEngine.UI;

namespace BassTeam
{
    /// <summary>Plays a horizontal sprite sheet. The frame count follows from the sheet width.</summary>
    [RequireComponent(typeof(RawImage))]
    public sealed class Flipbook : MonoBehaviour
    {
        [SerializeField] private int frameWidth = 100;
        [SerializeField] private float frameSeconds = 0.33f;
        [Tooltip("When off, the picture disappears after the last frame.")]
        [SerializeField] private bool loop = true;

        private RawImage image;
        private float elapsed;

        /// <summary>False after the last frame of an animation that does not loop.</summary>
        public bool IsPlaying => image.enabled;

        private int FrameCount => Mathf.Max(1, image.texture.width / frameWidth);

        private void Awake()
        {
            image = GetComponent<RawImage>();
            ShowFrame(0);
            image.enabled = loop;
        }

        private void Update()
        {
            if (!image.enabled)
            {
                return;
            }

            elapsed += Time.deltaTime;
            int frame = Mathf.FloorToInt(elapsed / frameSeconds);
            if (!loop && frame >= FrameCount)
            {
                image.enabled = false;
                return;
            }

            ShowFrame(frame % FrameCount);
        }

        /// <summary>Switches to another sheet without restarting the rhythm.</summary>
        public void SetSheet(Texture2D sheet)
        {
            image.texture = sheet;
            ShowFrame(Mathf.FloorToInt(elapsed / frameSeconds) % FrameCount);
        }

        public void Restart()
        {
            elapsed = 0f;
            image.enabled = true;
            ShowFrame(0);
        }

        private void ShowFrame(int frame)
        {
            float width = 1f / FrameCount;
            image.uvRect = new Rect(frame * width, 0f, width, 1f);
        }
    }
}
