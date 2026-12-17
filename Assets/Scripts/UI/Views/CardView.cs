using UnityEngine;
using UnityEngine.UI;

namespace WGGA.UI
{
    // 章扉（黒地に章題）。プレハブ: Assets/Resources/UI/Popups/ChapterCard.prefab
    // 結果カード（面談の結果・1日の結果）にも使う。
    public class CardView : MonoBehaviour
    {
        public Button button;   // 画面全体。押すと進む
        public Text title;
        public Text sub;
        public Text hint;       // 「クリックで進む」
    }
}
