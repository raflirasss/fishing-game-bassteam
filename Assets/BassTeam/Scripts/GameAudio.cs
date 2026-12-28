using UnityEngine;
using UnityEngine.UI;

namespace BassTeam
{
    /// <summary>Same order as the clips in the Inspector.</summary>
    public enum Sound { Cast, Splash, BarAppear, Hit, Reel, Miss, Lost, Catch, Page, Click, Finale }

    /// <summary>Plays every sound and applies the volumes from the settings.</summary>
    public sealed class GameAudio : MonoBehaviour
    {
        /// <summary>Optional file: Assets/BassTeam/Audio/Resources/music.ogg</summary>
        private const string MusicName = "music";
        private const float FadePerSecond = 2f;

        [SerializeField] private SaveSystem save;
        [SerializeField] private AudioSource music;
        [SerializeField] private AudioSource water;
        [SerializeField] private AudioSource effects;
        [SerializeField] private AudioSource voice;
        [SerializeField] private AudioClip[] sounds;
        [SerializeField] private Transform buttons;

        private float background = 1f;

        /// <summary>Volume of music and water while reading, from 0 to 1. Fades to the new value.</summary>
        public float BackgroundLevel { get; set; } = 1f;

        private void Start()
        {
            foreach (Button button in buttons.GetComponentsInChildren<Button>(true))
            {
                button.onClick.AddListener(() => Play(Sound.Click));
            }

            ApplyVolumes();
            water.Play();
            music.clip = Resources.Load<AudioClip>(MusicName);
            if (music.clip != null)
            {
                music.Play();
            }
        }

        private void Update()
        {
            background = Mathf.MoveTowards(background, BackgroundLevel, FadePerSecond * Time.deltaTime);
            ApplyVolumes();
        }

        public void Play(Sound sound)
        {
            effects.PlayOneShot(sounds[(int)sound]);
        }

        private void ApplyVolumes()
        {
            music.volume = save.Data.musicVolume * background;
            water.volume = save.Data.soundVolume * background;
            effects.volume = save.Data.soundVolume;
            voice.volume = save.Data.voiceVolume;
        }
    }
}
