using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BassTeam
{
    /// <summary>One item in the book. Shows a question mark until the item is caught.</summary>
    public sealed class BookSlot : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
    {
        [SerializeField] private Image frame;
        [SerializeField] private Image item;
        [SerializeField] private GameObject questionMark;
        [SerializeField] private TMP_Text ownerName;
        [SerializeField] private Sprite normalFrame;
        [SerializeField] private Sprite selectedFrame;

        public event Action Hovered;
        public event Action Clicked;

        public void Show(PersonData person, bool caught)
        {
            item.sprite = person.itemSprite;
            item.enabled = caught;
            questionMark.SetActive(!caught);
            ownerName.text = caught ? person.personName : string.Empty;
        }

        public void SetSelected(bool selected)
        {
            frame.sprite = selected ? selectedFrame : normalFrame;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            Hovered?.Invoke();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                Clicked?.Invoke();
            }
        }
    }
}
