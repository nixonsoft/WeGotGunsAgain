using UnityEngine;
using UnityEngine.UI;

namespace WGGA.UI
{
    // 戦況報告の1列（1つの戦線）
    public class FrontColumnView : MonoBehaviour
    {
        public Image topBar;        // 状況の色の帯
        public Text frontName;
        public Text role;
        public Text status;         // 優勢・拮抗・苦戦・危機
        public Text trend;
        public Image[] scale = new Image[4];      // 4段階のものさし
        public Text[] scaleLabels = new Text[4];
        public Text report;
        public Text students;
        public Text wanted;
        public GameObject studentsRow;
        public GameObject wantedRow;
    }
}
