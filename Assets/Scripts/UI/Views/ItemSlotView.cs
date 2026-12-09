using UnityEngine;
using UnityEngine.UI;

namespace WGGA.UI
{
    // 所持品の1枠
    public class ItemSlotView : MonoBehaviour
    {
        public Button button;
        public Image background;
        public Image glyphFrame;
        public Text glyph;
        public Text itemName;
        public Text kind;
        public CanvasGroup group;   // ロック中は薄くする
    }
}
