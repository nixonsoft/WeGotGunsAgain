using UnityEngine;
using UnityEngine.UI;

namespace WGGA.UI
{
    // 会話履歴の1行（相手の吹き出し・理人の吹き出し・地の文）。プレハブ: Assets/Resources/UI/Parts/
    public class BubbleView : MonoBehaviour
    {
        public Text speaker;            // 名前（地の文ではなし）
        public Text body;
        public LayoutElement sizer;     // 吹き出しの幅を文字数に合わせて決める
        public float maxWidth = 495f;   // 吹き出しの最大幅
        public float padding = 36f;     // 左右の余白の合計
    }
}
