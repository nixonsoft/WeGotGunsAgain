using UnityEngine;
using UnityEngine.UI;

namespace WGGA.UI
{
    // 戦況報告（前線・後方支援・防衛部隊の3列）。プレハブ: Assets/Resources/UI/Popups/WarReportScreen.prefab
    public class WarReportView : MonoBehaviour
    {
        public Text when;           // 見出しの上の小さな文字（日時など）
        public Text heading;
        public GameObject paper;    // 右上「今朝の新聞」
        public Text headline;
        public FrontColumnView[] columns = new FrontColumnView[3]; // 前線・後方支援・防衛部隊の順
        public GameObject quoteRow;
        public Text quoteFrom;
        public Text quote;
        public Text extra;          // そのほかの報告文
        public Button closeButton;
    }
}
