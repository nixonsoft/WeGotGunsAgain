using UnityEngine;
using UnityEngine.UI;

namespace WGGA.UI
{
    // 新聞・カルテ・SNS の小窓。プレハブ: Assets/Resources/UI/Popups/DocumentModal / KarteModal / SnsModal
    public class ModalView : MonoBehaviour
    {
        public Image panel;
        public Text title;
        public Text headline;       // 新聞の見出し（ないものもある）
        public Text body;           // 新聞の本文（ないものもある）
        public RectTransform content; // カルテ・SNS の項目を並べる場所
        public Text emptyText;      // 何もないときの文
        public Button closeButton;
        public Text closeLabel;
    }
}
