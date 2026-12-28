using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BassTeam
{
    /// <summary>Volumes, fullscreen, starting over and quitting.</summary>
    public sealed class SettingsPanel : MonoBehaviour
    {
        private const int WindowWidth = 1280;
        private const int WindowHeight = 720;

        [SerializeField] private SaveSystem save;
        [SerializeField] private GameAudio sounds;
        [SerializeField] private PixelSlider musicSlider;
        [SerializeField] private PixelSlider soundSlider;
        [SerializeField] private PixelSlider voiceSlider;
        [SerializeField] private Button fullscreenButton;
        [SerializeField] private TMP_Text fullscreenLabel;
        [SerializeField] private Button resetButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private Button backButton;
        [SerializeField] private GameObject confirmation;
        [SerializeField] private Button confirmButton;
        [SerializeField] private Button cancelButton;

        public event Action CloseRequested;
        public event Action ResetConfirmed;
        public event Action QuitRequested;

        public bool IsOpen => gameObject.activeSelf;

        private void Awake()
        {
            musicSlider.Changed += value => save.Data.musicVolume = value;
            voiceSlider.Changed += value => save.Data.voiceVolume = value;
            soundSlider.Changed += value =>
            {
                save.Data.soundVolume = value;
                sounds.Play(Sound.Click);
            };

            fullscreenButton.onClick.AddListener(ToggleFullscreen);
            resetButton.onClick.AddListener(() => confirmation.SetActive(true));
            cancelButton.onClick.AddListener(() => confirmation.SetActive(false));
            confirmButton.onClick.AddListener(() => ResetConfirmed?.Invoke());
            quitButton.onClick.AddListener(() => QuitRequested?.Invoke());
            backButton.onClick.AddListener(() => CloseRequested?.Invoke());
        }

        private void Update()
        {
            // The switch happens a frame later, and Alt+Enter changes it too.
            string text = Screen.fullScreen ? "Fullscreen: On" : "Fullscreen: Off";
            if (fullscreenLabel.text != text)
            {
                fullscreenLabel.text = text;
            }
        }

        public void Show()
        {
            gameObject.SetActive(true);
            confirmation.SetActive(false);
            musicSlider.SetValue(save.Data.musicVolume);
            soundSlider.SetValue(save.Data.soundVolume);
            voiceSlider.SetValue(save.Data.voiceVolume);
        }

        public void Hide()
        {
            if (IsOpen)
            {
                gameObject.SetActive(false);
                save.Write();
            }
        }

        /// <summary>Closes the question first, then the panel.</summary>
        public void GoBack()
        {
            if (confirmation.activeSelf)
            {
                confirmation.SetActive(false);
            }
            else
            {
                CloseRequested?.Invoke();
            }
        }

        private static void ToggleFullscreen()
        {
            if (Screen.fullScreen)
            {
                Screen.SetResolution(WindowWidth, WindowHeight, FullScreenMode.Windowed);
            }
            else
            {
                Screen.SetResolution(Display.main.systemWidth, Display.main.systemHeight, FullScreenMode.FullScreenWindow);
            }
        }
    }
}
