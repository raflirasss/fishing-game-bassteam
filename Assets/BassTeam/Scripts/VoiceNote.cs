using UnityEngine;
using UnityEngine.UI;

namespace BassTeam
{
    /// <summary>Play and pause button with a waveform that shows the progress.</summary>
    public sealed class VoiceNote : MonoBehaviour
    {
        [SerializeField] private AudioSource source;
        [SerializeField] private Button button;
        [SerializeField] private Image icon;
        [SerializeField] private Sprite playIcon;
        [SerializeField] private Sprite pauseIcon;
        [SerializeField] private Waveform waveform;

        public bool IsPlaying { get; private set; }

        private void Awake()
        {
            button.onClick.AddListener(Toggle);
        }

        private void Update()
        {
            if (!IsPlaying)
            {
                return;
            }

            if (source.isPlaying)
            {
                waveform.SetProgress(source.time / source.clip.length);
            }
            else
            {
                Stop();
            }
        }

        private void OnDisable()
        {
            Stop();
        }

        public void Show(AudioClip clip, float[] bars)
        {
            gameObject.SetActive(true);
            source.clip = clip;
            waveform.SetBars(bars);
            Stop();
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        private void Toggle()
        {
            if (IsPlaying)
            {
                source.Pause();
            }
            else
            {
                // Continues after a pause and starts from the beginning otherwise.
                source.Play();
            }

            SetPlaying(!IsPlaying);
        }

        private void Stop()
        {
            source.Stop();
            waveform.SetProgress(0f);
            SetPlaying(false);
        }

        private void SetPlaying(bool playing)
        {
            IsPlaying = playing;
            icon.sprite = playing ? pauseIcon : playIcon;
        }
    }
}
