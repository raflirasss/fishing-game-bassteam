using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BassTeam
{
    /// <summary>Volumes, fullscreen, starting over and quitting.</summary>
    public sealed class SettingsPanel : MonoBehaviour
    {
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

        [Header("Fullscreen button")]
        [SerializeField] private string fullscreenOnText = "Fullscreen: On";
        [SerializeField] private string fullscreenOffText = "Fullscreen: Off";
        [Tooltip("Size of the window after leaving fullscreen. Multiples of 640x360 fill it completely.")]
        [SerializeField] private Vector2Int windowSize = new Vector2Int(1280, 720);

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
            string text = Screen.fullScreen ? fullscreenOnText : fullscreenOffText;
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

        private void ToggleFullscreen()
        {
            if (Screen.fullScreen)
            {
                Screen.SetResolution(windowSize.x, windowSize.y, FullScreenMode.Windowed);
            }
            else
            {
                Screen.SetResolution(Display.main.systemWidth, Display.main.systemHeight, FullScreenMode.FullScreenWindow);
            }
        }
    }
}
