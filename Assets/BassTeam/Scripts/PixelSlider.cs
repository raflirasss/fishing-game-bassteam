using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BassTeam
{
    /// <summary>A volume slider whose handle always sits on a whole pixel.</summary>
    public sealed class PixelSlider : MonoBehaviour, IPointerDownHandler, IDragHandler
    {
        [SerializeField] private RectTransform fill;
        [SerializeField] private RectTransform handle;
        [Tooltip("Number of steps from silent to full. 20 means 5% per step.")]
        [Min(1)]
        [SerializeField] private int steps = 20;

        public event Action<float> Changed;

        /// <summary>From 0 to 1.</summary>
        public float Value { get; private set; }

        private RectTransform Area => (RectTransform)transform;
        private float Travel => Area.rect.width - handle.rect.width;

        public void SetValue(float value)
        {
            Value = Mathf.Round(Mathf.Clamp01(value) * steps) / steps;
            float left = Mathf.Round(Value * Travel);
            PixelLayout.Place(handle, left, PixelLayout.TopLeft(handle).y);
            PixelLayout.Resize(fill, left + handle.rect.width * 0.5f, fill.rect.height);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(Area, eventData.position, null, out Vector2 point);
            float before = Value;
            SetValue((point.x - Area.rect.xMin - handle.rect.width * 0.5f) / Travel);
            if (!Mathf.Approximately(before, Value))
            {
                Changed?.Invoke(Value);
            }
        }
    }
}
