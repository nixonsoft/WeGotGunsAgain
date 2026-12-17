using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace WGGA.UI
{
    // 手段ボタンをつかんで立ち絵へ落とせるようにする（UI案「9.」）。MeansButton プレハブに付いている。
    // クリックでも選べる。落とす場所は ChoiceDropZone。
    public class ChoiceDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public ButtonView view;
        public float ghostAlpha = 0.85f;

        [NonSerialized] public RectTransform dragLayer;   // 持っている間の影を置く場所
        [NonSerialized] public ChoiceDropZone zone;
        [NonSerialized] public Action onDropped;

        RectTransform ghost;
        bool active;

        bool CanDrag => onDropped != null && dragLayer != null && (view == null || view.button == null || view.button.interactable);

        public void OnBeginDrag(PointerEventData e)
        {
            active = CanDrag;
            if (!active) return;
            e.eligibleForClick = false; // 離したときにクリック扱いにしない

            var src = (RectTransform)transform;
            var go = Instantiate(gameObject, dragLayer, false);
            go.name = "DragGhost";
            Destroy(go.GetComponent<ChoiceDrag>());
            foreach (var g in go.GetComponentsInChildren<Graphic>()) g.raycastTarget = false;
            var le = go.GetComponent<LayoutElement>();
            if (le != null) le.ignoreLayout = true;
            var cg = go.AddComponent<CanvasGroup>();
            cg.alpha = ghostAlpha;
            cg.blocksRaycasts = false;
            ghost = (RectTransform)go.transform;
            ghost.anchorMin = ghost.anchorMax = ghost.pivot = new Vector2(0.5f, 0.5f);
            ghost.sizeDelta = src.rect.size;
            Move(e);
            if (zone != null) zone.SetDragging(true, false);
        }

        public void OnDrag(PointerEventData e)
        {
            if (!active) return;
            Move(e);
            if (zone != null) zone.SetDragging(true, IsOverZone(e));
        }

        public void OnEndDrag(PointerEventData e)
        {
            if (!active) return;
            active = false;
            bool hit = IsOverZone(e);
            if (ghost != null) Destroy(ghost.gameObject);
            if (zone != null) zone.SetDragging(false, false);
            if (hit) onDropped?.Invoke();
        }

        void Move(PointerEventData e)
        {
            if (ghost == null) return;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(dragLayer, e.position, e.pressEventCamera, out var p))
                ghost.localPosition = p;
        }

        bool IsOverZone(PointerEventData e)
        {
            if (zone == null || !zone.isActiveAndEnabled) return false;
            var rt = zone.area != null ? zone.area.rectTransform : (RectTransform)zone.transform;
            return RectTransformUtility.RectangleContainsScreenPoint(rt, e.position, e.pressEventCamera);
        }

        void OnDisable()
        {
            if (ghost != null) Destroy(ghost.gameObject);
            if (active && zone != null) zone.SetDragging(false, false);
            active = false;
        }
    }
}
