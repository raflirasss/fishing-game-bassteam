using System;
using UnityEngine;
using UnityEngine.UI;

namespace BassTeam
{
    /// <summary>"You caught them all!" with the way back into the book.</summary>
    public sealed class EndingPanel : MonoBehaviour
    {
        [SerializeField] private Button openBookButton;
        [SerializeField] private Button quitButton;

        public event Action OpenBookRequested;
        public event Action QuitRequested;

        private void Awake()
        {
            openBookButton.onClick.AddListener(() => OpenBookRequested?.Invoke());
            quitButton.onClick.AddListener(() => QuitRequested?.Invoke());
        }

        public void Show()
        {
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
