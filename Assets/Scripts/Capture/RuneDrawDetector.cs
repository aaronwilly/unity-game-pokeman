using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LostMagic.Capture
{
    /// <summary>
    /// Simple rune drawing: player drags on the panel. We require a minimum path length and treat it as "drawn".
    /// For prototype we don't validate shape—just that they drew something substantial.
    /// </summary>
    public class RuneDrawDetector : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public int minPointsForSuccess = 15;
        public float minTotalDistance = 150f;
        public System.Action<bool> OnRuneComplete;

        private List<Vector2> points = new List<Vector2>();
        private RectTransform rect;
        private bool drawing;

        private void Awake()
        {
            rect = GetComponent<RectTransform>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            points.Clear();
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, eventData.position, eventData.pressEventCamera, out Vector2 local))
                points.Add(local);
            drawing = true;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!drawing) return;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, eventData.position, eventData.pressEventCamera, out Vector2 local))
                points.Add(local);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!drawing) return;
            drawing = false;
            bool ok = points.Count >= minPointsForSuccess && GetTotalPathLength() >= minTotalDistance;
            OnRuneComplete?.Invoke(ok);
        }

        private float GetTotalPathLength()
        {
            float len = 0f;
            for (int i = 1; i < points.Count; i++)
                len += Vector2.Distance(points[i - 1], points[i]);
            return len;
        }

        public void ResetDraw()
        {
            points.Clear();
            drawing = false;
        }
    }
}
