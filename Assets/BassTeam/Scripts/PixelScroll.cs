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
        private const float DeltaPerWheelStep = 6f; // Default of InputSystemUIInputModule.

        [SerializeField] private RectTransform viewport;
        [SerializeField] private RectTransform content;
        [SerializeField] private RectTransform track;
        [SerializeField] private RectTransform handle;
        [Tooltip("How far one click of the mouse wheel scrolls. A line of text is 20 pixels high.")]
        [SerializeField] private float pixelsPerWheelStep = 40f;
        [SerializeField] private int smallestHandle = 24;

        private float offset;
        private float grabOffset;
        private bool dragging;

        private float Hidden => Mathf.Max(0f, content.rect.height - viewport.rect.height);
        private float HandleTravel => track.rect.height - handle.rect.height;

        /// <summary>Call after changing the size of the content or the viewport.</summary>
        public void Rebuild()
        {
            bool needed = Hidden > 0f;
            track.gameObject.SetActive(needed);
            if (needed)
            {
                PixelLayout.Resize(track, track.rect.width, viewport.rect.height);
                float share = viewport.rect.height / content.rect.height;
                PixelLayout.Resize(handle, handle.rect.width, Mathf.Max(smallestHandle, track.rect.height * share));
            }

            dragging = false;
            MoveTo(0f);
        }

        public void OnScroll(PointerEventData eventData)
        {
            // Proportional, because touchpads send many small steps.
            MoveTo(offset - eventData.scrollDelta.y / DeltaPerWheelStep * pixelsPerWheelStep);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            dragging = track.gameObject.activeSelf
                && RectTransformUtility.RectangleContainsScreenPoint(track, eventData.position);
            if (!dragging)
            {
                return;
            }

            float handleTop = PixelLayout.TopLeft(handle).y;
            float pointer = PointerOnTrack(eventData);
            bool onHandle = pointer >= handleTop && pointer <= handleTop + handle.rect.height;
            grabOffset = onHandle ? pointer - handleTop : handle.rect.height * 0.5f;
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
            return track.rect.yMax - point.y;
        }

        private void MoveTo(float target)
        {
            offset = Mathf.Clamp(target, 0f, Hidden);
            PixelLayout.Place(content, PixelLayout.TopLeft(content).x, -offset);
            if (Hidden > 0f)
            {
                PixelLayout.Place(handle, 0f, offset / Hidden * HandleTravel);
            }
        }
    }
}
