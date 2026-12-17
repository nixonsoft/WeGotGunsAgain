using UnityEngine;
using UnityEngine.UI;

namespace WGGA.UI
{
    // 所持品・アイテム使用。プレハブ: Assets/Resources/UI/Popups/ItemScreen.prefab
    public class ItemScreenView : MonoBehaviour
    {
        public Text heading;
        public Text prompt;
        public RectTransform tabs;     // 種類で絞り込むボタン
        public RectTransform grid;     // アイテムの枠を並べる場所
        public Image detailTopBar;
        public Image glyphFrame;
        public Text glyph;
        public Text itemName;
        public Text kind;
        public Text desc;
        public GameObject warnBox;
        public Text warn;
        public Button useButton;
        public Text useLabel;
        public Button backButton;
        public Text backLabel;
    }
}
