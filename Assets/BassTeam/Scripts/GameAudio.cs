using System;
using UnityEngine;
using UnityEngine.UI;

namespace BassTeam
{
    public enum Sound { Cast, Splash, BarAppear, Hit, Reel, Miss, Lost, Catch, Page, Click, Finale }

    /// <summary>A sound file and how loud it is compared to the others.</summary>
    [Serializable]
    public sealed class SoundSetting
    {
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 1f;
    }

    /// <summary>Plays every sound and applies the volumes from the settings.</summary>
    public sealed class GameAudio : MonoBehaviour
    {
        /// <summary>Optional file: Assets/BassTeam/Audio/Resources/music.ogg</summary>
        private const string MusicName = "music";

        [Header("Sounds")]
        [SerializeField] private SoundSetting cast;
        [SerializeField] private SoundSetting splash;
        [SerializeField] private SoundSetting barAppear;
        [SerializeField] private SoundSetting hit;
        [SerializeField] private SoundSetting reel;
        [SerializeField] private SoundSetting miss;
        [SerializeField] private SoundSetting lost;
        [SerializeField] private SoundSetting catchFanfare;
        [SerializeField] private SoundSetting page;
        [SerializeField] private SoundSetting click;
        [SerializeField] private SoundSetting finale;

        [Header("Background")]
        [Range(0f, 1f)]
        [SerializeField] private float waterVolume = 1f;
        [Tooltip("How fast music and water get quieter for a letter. 2 means half a second from full to silent.")]
        [SerializeField] private float fadePerSecond = 2f;

        [Header("Connections")]
        [SerializeField] private SaveSystem save;
        [SerializeField] private AudioSource music;
        [SerializeField] private AudioSource water;
        [SerializeField] private AudioSource effects;
        [SerializeField] private AudioSource voice;
        [Tooltip("Every button below this object gets the click sound, also new ones.")]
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
            background = Mathf.MoveTowards(background, BackgroundLevel, fadePerSecond * Time.deltaTime);
            ApplyVolumes();
        }

        public void Play(Sound sound)
        {
            SoundSetting setting = SettingFor(sound);
            effects.PlayOneShot(setting.clip, setting.volume);
        }

        private SoundSetting SettingFor(Sound sound)
        {
            switch (sound)
            {
                case Sound.Cast: return cast;
                case Sound.Splash: return splash;
                case Sound.BarAppear: return barAppear;
                case Sound.Hit: return hit;
                case Sound.Reel: return reel;
                case Sound.Miss: return miss;
                case Sound.Lost: return lost;
                case Sound.Catch: return catchFanfare;
                case Sound.Page: return page;
                case Sound.Click: return click;
                case Sound.Finale: return finale;
                default: throw new ArgumentOutOfRangeException(nameof(sound), sound, "Add this sound here.");
            }
        }

        private void ApplyVolumes()
        {
            music.volume = save.Data.musicVolume * background;
            water.volume = save.Data.soundVolume * background * waterVolume;
            effects.volume = save.Data.soundVolume;
            voice.volume = save.Data.voiceVolume;
        }
    }
}
