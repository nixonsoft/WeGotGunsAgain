using UnityEngine;
using WGGA.UI;

namespace WGGA.Core
{
    // Ending シーンに置く。シナリオの end 命令で渡された題と文を EndingScreen プレハブに出す。
    public class EndingController : MonoBehaviour
    {
        public EndingView view; // シーンに置いた EndingScreen

        [Header("Ending シーンを直接再生したときの仮の文")]
        public string fallbackTitle = "終";
        [TextArea] public string fallbackText = "";

        void Start()
        {
            UIFactory.Init();
            if (view == null) view = FindAnyObjectByType<EndingView>();
            if (view == null)
            {
                Debug.LogError("Ending シーンに EndingScreen（プレハブ）がありません。");
                return;
            }
            UIFactory.ApplyFont(view.gameObject);

            if (view.title != null) view.title.text = GameFlow.EndingTitle ?? fallbackTitle;
            if (view.body != null) view.body.text = GameFlow.EndingText ?? fallbackText;
            // 背景の置き場所: Assets/Resources/Art/UI/ending_bg.png
            var bg = UIFactory.LoadArt("Art/UI/ending_bg");
            if (bg != null && view.background != null)
            {
                view.background.sprite = bg;
                view.background.gameObject.SetActive(true);
            }
            if (view.titleButton != null) view.titleButton.onClick.AddListener(GameFlow.ToTitle);
        }
    }
}
