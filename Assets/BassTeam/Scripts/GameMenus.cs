using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace BassTeam
{
    /// <summary>Opens and closes the book and the letters, and pauses casting while one is open.</summary>
    public sealed class GameMenus : MonoBehaviour
    {
        [SerializeField] private FishingGame game;
        [SerializeField] private BookPanel book;
        [SerializeField] private LetterPanel letter;
        [SerializeField] private Button bookButton;

        private bool returnToBook;

        private void Awake()
        {
            bookButton.onClick.AddListener(OpenBook);
            book.CloseRequested += book.Hide;
            book.ItemChosen += person => OpenLetter(person, true);
            letter.CloseRequested += CloseLetter;
            game.ReadLetter += person => OpenLetter(person, false);
        }

        private void Start()
        {
            book.Hide();
            letter.Hide();
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                HandleKeys(keyboard);
            }

            game.InputBlocked = book.IsOpen || letter.IsOpen;
            bookButton.interactable = game.CanOpenBook;
        }

        private void HandleKeys(Keyboard keyboard)
        {
            bool escape = keyboard.escapeKey.wasPressedThisFrame;
            bool tab = keyboard.tabKey.wasPressedThisFrame;
            if (letter.IsOpen)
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
            else if (tab && game.CanOpenBook)
            {
                OpenBook();
            }
        }

        private void OpenBook()
        {
            book.Show(game.People, game.IsCaught);
        }

        private void OpenLetter(PersonData person, bool fromBook)
        {
            returnToBook = fromBook;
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
    }
}
