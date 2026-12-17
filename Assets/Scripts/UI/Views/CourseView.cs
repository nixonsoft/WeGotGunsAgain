using UnityEngine;
using UnityEngine.UI;

namespace WGGA.UI
{
    // 進路の提案。プレハブ: Assets/Resources/UI/Popups/CourseScreen.prefab
    public class CourseView : MonoBehaviour
    {
        public Image portrait;          // 生徒の立ち絵（左）
        public Text studentName;
        public RectTransform notesList; // カルテから「見抜けたこと」
        public Text when;
        public Text heading;
        public Text prompt;
        public RectTransform frontsRow; // いまの戦況（3つ）
        public RectTransform grid;      // 進路のカードを並べる場所
        public Text thought;            // 理人の考え
        public GameObject voiceBox;
        public Text voiceFrom;
        public Text voice;
        public Button karteButton;
        public Button confirmButton;
        public Text confirmLabel;
    }
}
