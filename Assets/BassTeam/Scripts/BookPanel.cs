using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace BassTeam
{
    /// <summary>The book with every item. Works with the mouse, or with arrow keys and Enter.</summary>
    public sealed class BookPanel : MonoBehaviour
    {
        [Tooltip("Same order as the people in the Roster.")]
        [SerializeField] private BookSlot[] slots;
        [SerializeField] private TMP_Text counter;
        [SerializeField] private TMP_Text selectedName;
        [SerializeField] private Button backButton;
        [SerializeField] private string notCaughtText = "Not caught yet";

        private PersonData[] people;
        private Func<int, bool> isCaught;
        private int selected;

        public event Action<PersonData> ItemChosen;
        public event Action CloseRequested;

        public bool IsOpen => gameObject.activeSelf;

        /// <summary>False while the settings lie on top of the book.</summary>
        public bool AcceptsKeys { get; set; } = true;

        private void Awake()
        {
            backButton.onClick.AddListener(() => CloseRequested?.Invoke());
            for (int i = 0; i < slots.Length; i++)
            {
                int index = i;
                slots[i].Hovered += () => Select(index);
                slots[i].Clicked += () => Choose(index);
            }
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null || !AcceptsKeys)
            {
                return;
            }

            int right = Pressed(keyboard.rightArrowKey) - Pressed(keyboard.leftArrowKey);
            int down = Pressed(keyboard.downArrowKey) - Pressed(keyboard.upArrowKey);
            if (right != 0 || down != 0)
            {
                Select(BookGrid.Move(SlotCenters(), selected, right, down));
            }

            if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)
            {
                Choose(selected);
            }
        }

        public void Show(PersonData[] everyone, Func<int, bool> caught)
        {
            people = everyone;
            isCaught = caught;
            gameObject.SetActive(true);

            int found = 0;
            for (int i = 0; i < slots.Length; i++)
            {
                bool used = i < people.Length;
                slots[i].gameObject.SetActive(used);
                if (used)
                {
                    found += isCaught(i) ? 1 : 0;
                    slots[i].Show(people[i], isCaught(i));
                }
            }

            counter.text = found + "/" + people.Length;
            Select(selected);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        private void Select(int index)
        {
            selected = index;
            for (int i = 0; i < slots.Length; i++)
            {
                slots[i].SetSelected(i == index);
            }

            selectedName.text = isCaught(index) ? people[index].FullItemName : notCaughtText;
        }

        private void Choose(int index)
        {
            Select(index);
            if (isCaught(index))
            {
                ItemChosen?.Invoke(people[index]);
            }
        }

        private Vector2[] SlotCenters()
        {
            var centers = new Vector2[Mathf.Min(slots.Length, people.Length)];
            for (int i = 0; i < centers.Length; i++)
            {
                centers[i] = PixelLayout.CenterIn(transform, (RectTransform)slots[i].transform);
            }

            return centers;
        }

        private static int Pressed(UnityEngine.InputSystem.Controls.KeyControl key)
        {
            return key.wasPressedThisFrame ? 1 : 0;
        }
    }
}
