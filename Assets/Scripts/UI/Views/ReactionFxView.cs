using UnityEngine;
using UnityEngine.UI;

namespace WGGA.UI
{
    // 選択肢を立ち絵へ渡したときの反応エフェクト（UI案「9.」）。プレハブ: Assets/Resources/UI/Parts/ReactionFx.prefab
    //   良い = 金の光 / 中立 = 白い波紋 / 悪い = 青灰＋ひび / 禁忌 = 暗転＋揺れ（赤と緑は使わない）
    // 色や大きさ・時間はプレハブ上で変えてよい。
    public class ReactionFxView : MonoBehaviour
    {
        public RectTransform anchor;   // 立ち絵の中心に動かす点
        public Image glow;             // 良い: 金の光
        public Image ripple;           // 中立: 白い波紋
        public Image chill;            // 悪い: 青灰の光
        public RectTransform cracks;   // 悪い: ひび（細い線の集まり）
        public Image dim;              // 禁忌: 画面全体の暗転

        public float goodTime = 1.1f;
        public float neutralTime = 0.9f;
        public float badTime = 1.2f;
        public float tabooTime = 1.4f;
        public float shake = 18f;      // 禁忌の揺れ幅（ピクセル）
    }
}
