using UnityEngine;
using WGGA.UI;

namespace WGGA.Core
{
    // Title シーンに置く。タイトル画面（TitleScreen プレハブ）のボタンをつなぐ。
    public class TitleController : MonoBehaviour
    {
        public TitleView view; // シーンに置いた TitleScreen

        void Start()
        {
            UIFactory.Init();
            if (view == null) view = FindAnyObjectByType<TitleView>();
            if (view == null)
            {
                Debug.LogError("Title シーンに TitleScreen（プレハブ）がありません。");
                return;
            }
            UIFactory.ApplyFont(view.gameObject);

            if (view.shade != null && view.shade.sprite == null) view.shade.sprite = UIFactory.FadeRight;
            // 背景の置き場所: Assets/Resources/Art/UI/title_bg.png（なければカウンセリング室の背景）
            if (view.background != null && view.background.sprite == null)
            {
                var bg = UIFactory.LoadArt("Art/UI/title_bg") ?? UIFactory.LoadArt("Art/Backgrounds/counsel");
                if (bg != null) view.background.sprite = bg;
                else view.background.gameObject.SetActive(false);
            }
            // ロゴの置き場所: Assets/Resources/Art/UI/title_logo.png
            var logo = UIFactory.LoadArt("Art/UI/title_logo");
            if (logo != null && view.logo != null)
            {
                view.logo.sprite = logo;
                view.logo.gameObject.SetActive(true);
                if (view.titleText != null) view.titleText.gameObject.SetActive(false);
            }

            if (view.startButton != null) view.startButton.onClick.AddListener(GameFlow.NewGame);
            if (view.quitButton != null) view.quitButton.onClick.AddListener(GameFlow.Quit);
            // まだ作っていない項目は押せないようにしておく
            foreach (var b in new[] { view.continueButton, view.recordButton, view.settingsButton })
            {
                if (b == null) continue;
                var bv = b.GetComponent<ButtonView>();
                if (bv != null) bv.SetInteractable(false);
                else b.interactable = false;
            }
        }
    }
}
