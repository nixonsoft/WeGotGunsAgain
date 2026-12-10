using UnityEngine;
using UnityEngine.UI;

namespace WGGA.UI
{
    // SNS の投稿1件。プレハブ: Assets/Resources/UI/Parts/SnsPost.prefab
    public class SnsPostView : MonoBehaviour
    {
        public Text author;
        public Text text;
        public Image photo;
        public Text photoCaption;
        public Button noteButton;  // 「気になる」→ カルテに書き留める
        public Text noted;         // 書き留めた後の文
    }
}
