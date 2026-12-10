using UnityEngine;
using UnityEngine.UI;

namespace WGGA.UI
{
    // 選択肢を落とす場所（立ち絵のあたり）。GameScreen プレハブの Counsel > DropZone に付いている。
    // 選択肢を待っている間だけ有効になり、ドラッグ中は枠が光る。
    public class ChoiceDropZone : MonoBehaviour
    {
        public Image area;        // 当たり判定（透明）
        public Image highlight;   // ドラッグ中に出る光
        public Text hint;         // 「立ち絵へドラッグ、またはクリック」

        public void SetDragging(bool on, bool over)
        {
            if (highlight == null) return;
            highlight.gameObject.SetActive(on);
            var c = highlight.color;
            c.a = over ? 0.22f : 0.08f;
            highlight.color = c;
        }
    }
}
