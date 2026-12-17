using UnityEngine;
using UnityEngine.EventSystems;

namespace WGGA.UI
{
    // クリックを GameUI に伝えるだけの部品（スクロール中のドラッグは無視）
    public class ClickRelay : MonoBehaviour, IPointerClickHandler
    {
        public System.Action onClick;

        public void OnPointerClick(PointerEventData e)
        {
            if (!e.dragging && onClick != null) onClick();
        }
    }
}
