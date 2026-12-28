using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BassTeam
{
    /// <summary>Opens and closes the book, letters and settings, and pauses casting while one is open.</summary>
    public sealed class GameMenus : MonoBehaviour
    {
        [SerializeField] private FishingGame game;
        [SerializeField] private SaveSystem save;
        [SerializeField] private GameAudio sounds;
        [SerializeField] private BookPanel book;
        [SerializeField] private LetterPanel letter;
        [SerializeField] private SettingsPanel settings;
        [SerializeField] private EndingPanel ending;
        [SerializeField] private Button bookButton;
        [SerializeField] private Button settingsButton;
        [Tooltip("Hidden while a letter is open, because that page should be calm.")]
        [SerializeField] private GameObject[] effects;

        [Header("Volume of music and water")]
        [Tooltip("While a letter is open.")]
        [Range(0f, 1f)]
        [SerializeField] private float readingLevel = 0.5f;
        [Tooltip("While a voice note is playing.")]
        [Range(0f, 1f)]
        [SerializeField] private float listeningLevel = 0.1f;

        private bool returnToBook;

        private bool PanelOpen => book.IsOpen || letter.IsOpen || settings.IsOpen;

        private void Awake()
        {
            bookButton.onClick.AddListener(OpenBook);
            settingsButton.onClick.AddListener(ToggleSettings);
            book.CloseRequested += book.Hide;
            book.ItemChosen += person => OpenLetter(person, true);
            letter.CloseRequested += CloseLetter;
            game.ReadLetter += person => OpenLetter(person, false);
            settings.CloseRequested += settings.Hide;
            settings.ResetConfirmed += StartOver;
            settings.QuitRequested += Quit;
            ending.OpenBookRequested += OpenBook;
            ending.QuitRequested += Quit;
        }

        private void Start()
        {
            book.Hide();
            letter.Hide();
            settings.Hide();
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                HandleKeys(keyboard);
            }

            game.InputBlocked = PanelOpen;
            book.AcceptsKeys = !settings.IsOpen;
            bookButton.interactable = !PanelOpen && game.IsResting;
            settingsButton.interactable = PanelOpen || game.IsResting || game.State == FishingState.Caught;
            sounds.BackgroundLevel = letter.IsVoicePlaying ? listeningLevel : letter.IsOpen ? readingLevel : 1f;
            foreach (GameObject effect in effects)
            {
                effect.SetActive(!letter.IsOpen);
            }
        }

        private void HandleKeys(Keyboard keyboard)
        {
            bool escape = keyboard.escapeKey.wasPressedThisFrame;
            bool tab = keyboard.tabKey.wasPressedThisFrame;
            if (settings.IsOpen)
            {
                if (escape)
                {
                    settings.GoBack();
                }
            }
            else if (letter.IsOpen)
            {
                if (escape || keyboard.backspaceKey.wasPressedThisFrame)
                {
                    CloseLetter();
                }
            }
            else if (book.IsOpen)
            {
                if (escape || tab)
                {
                    book.Hide();
                }
            }
            else if (game.IsResting && tab)
            {
                OpenBook();
            }
            else if (game.IsResting && escape)
            {
                settings.Show();
            }
        }

        private void ToggleSettings()
        {
            if (settings.IsOpen)
            {
                settings.Hide();
            }
            else
            {
                settings.Show();
            }
        }

        private void OpenBook()
        {
            sounds.Play(Sound.Page);
            book.Show(game.People, game.IsCaught);
        }

        private void OpenLetter(PersonData person, bool fromBook)
        {
            returnToBook = fromBook;
            sounds.Play(Sound.Page);
            book.Hide();
            letter.Show(person);
        }

        private void CloseLetter()
        {
            letter.Hide();
            if (returnToBook)
            {
                OpenBook();
            }
        }

        private void StartOver()
        {
            save.Data.caught.Clear();
            save.Write();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void Quit()
        {
            save.Write();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
