using UnityEngine;
using UnityEngine.UI;

namespace WGGA.UI
{
    // 進路の提案の1枚
    public class CourseCardView : MonoBehaviour
    {
        public Button button;
        public Image background;
        public RectTransform frame; // 枠線（4辺）。選択中は色が変わる
        public Text title;
        public Text desc;
    }
}
