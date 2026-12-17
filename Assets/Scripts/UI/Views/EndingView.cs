using UnityEngine;
using UnityEngine.UI;

namespace WGGA.UI
{
    // エンディング画面。プレハブ: Assets/Resources/UI/Screens/EndingScreen.prefab（シーン Ending.unity に置く）
    public class EndingView : MonoBehaviour
    {
        public Image background;  // Art/UI/ending_bg.png があれば使う
        public Text kicker;       // 小さな見出し（「END」など）
        public Text title;
        public Text body;
        public Button titleButton; // タイトルへ戻る
    }
}
