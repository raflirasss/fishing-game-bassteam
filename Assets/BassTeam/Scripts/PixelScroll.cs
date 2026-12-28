using UnityEngine;
using UnityEngine.EventSystems;

namespace BassTeam
{
    /// <summary>
    /// Scrolls in whole pixels, with the mouse wheel or the bar on the right.
    /// Unity's own ScrollRect stops between pixels, which blurs pixel text.
    /// </summary>
    public sealed class PixelScroll : MonoBehaviour, IScrollHandler, IPointerDownHandler, IDragHandler
    {
        private const float PixelsPerWheelStep = 40f;
        private const float DeltaPerWheelStep = 6f; // Default of InputSystemUIInputModule.
        private const int SmallestHandle = 24;

        [SerializeField] private RectTransform viewport;
        [SerializeField] private RectTransform content;
        [SerializeField] private RectTransform track;
        [SerializeField] private RectTransform handle;

        private float offset;
        private float grabOffset;
        private bool dragging;

        private float Hidden => Mathf.Max(0f, content.sizeDelta.y - viewport.sizeDelta.y);
        private float HandleTravel => track.sizeDelta.y - handle.sizeDelta.y;

        /// <summary>Call after changing the size of the content or the viewport.</summary>
        public void Rebuild()
        {
            bool needed = Hidden > 0f;
            track.gameObject.SetActive(needed);
            if (needed)
            {
                PixelLayout.Resize(track, track.sizeDelta.x, viewport.sizeDelta.y);
                float share = viewport.sizeDelta.y / content.sizeDelta.y;
                PixelLayout.Resize(handle, handle.sizeDelta.x, Mathf.Max(SmallestHandle, track.sizeDelta.y * share));
            }

            dragging = false;
            MoveTo(0f);
        }

        public void OnScroll(PointerEventData eventData)
        {
            // Proportional, because touchpads send many small steps.
            MoveTo(offset - eventData.scrollDelta.y / DeltaPerWheelStep * PixelsPerWheelStep);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            dragging = track.gameObject.activeSelf
                && RectTransformUtility.RectangleContainsScreenPoint(track, eventData.position);
            if (!dragging)
            {
                return;
            }

            float handleTop = -handle.anchoredPosition.y;
            float pointer = PointerOnTrack(eventData);
            bool onHandle = pointer >= handleTop && pointer <= handleTop + handle.sizeDelta.y;
            grabOffset = onHandle ? pointer - handleTop : handle.sizeDelta.y * 0.5f;
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (dragging && HandleTravel > 0f)
            {
                MoveTo((PointerOnTrack(eventData) - grabOffset) / HandleTravel * Hidden);
            }
        }

        private float PointerOnTrack(PointerEventData eventData)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(track, eventData.position, null, out Vector2 point);
            return -point.y;
        }

        private void MoveTo(float target)
        {
            offset = Mathf.Clamp(target, 0f, Hidden);
            PixelLayout.Place(content, content.anchoredPosition.x, -offset);
            if (Hidden > 0f)
            {
                PixelLayout.Place(handle, 0f, offset / Hidden * HandleTravel);
            }
        }
    }
}
