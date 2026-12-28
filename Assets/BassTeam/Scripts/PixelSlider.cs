using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BassTeam
{
    /// <summary>A volume slider whose handle always sits on a whole pixel.</summary>
    public sealed class PixelSlider : MonoBehaviour, IPointerDownHandler, IDragHandler
    {
        private const int Steps = 20;

        [SerializeField] private RectTransform fill;
        [SerializeField] private RectTransform handle;

        public event Action<float> Changed;

        /// <summary>From 0 to 1, in steps of 5%.</summary>
        public float Value { get; private set; }

        private RectTransform Area => (RectTransform)transform;
        private float Travel => Area.sizeDelta.x - handle.sizeDelta.x;

        public void SetValue(float value)
        {
            Value = Mathf.Round(Mathf.Clamp01(value) * Steps) / Steps;
            float left = Mathf.Round(Value * Travel);
            PixelLayout.Place(handle, left, -handle.anchoredPosition.y);
            PixelLayout.Resize(fill, left + handle.sizeDelta.x * 0.5f, fill.sizeDelta.y);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(Area, eventData.position, null, out Vector2 point);
            float before = Value;
            SetValue((point.x - handle.sizeDelta.x * 0.5f) / Travel);
            if (!Mathf.Approximately(before, Value))
            {
                Changed?.Invoke(Value);
            }
        }
    }
}
