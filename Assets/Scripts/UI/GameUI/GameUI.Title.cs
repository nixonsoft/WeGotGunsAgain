using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using WGGA.Core;
using WGGA.Data;

namespace WGGA.UI
{
    // タイトルと章扉
    public partial class GameUI
    {
        // ───────── タイトル・章扉 ─────────

        public IEnumerator Title()
        {
            bool started = false;
            var root = UIFactory.Panel(cardLayer, "Title", new Color(0.04f, 0.04f, 0.05f));
            UIFactory.Stretch(root.rectTransform);

            var stripe = UIFactory.Panel(root.transform, "Stripe", UIFactory.Accent, false);
            UIFactory.Place(stripe.rectTransform, new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(0, 40), new Vector2(0, 46));

            // 素材の置き場所: Assets/Resources/Art/UI/title_logo.png
            var logo = UIFactory.LoadArt("Art/UI/title_logo");
            if (logo != null)
            {
                var li = UIFactory.Panel(root.transform, "Logo", Color.white, false);
                li.sprite = logo;
                li.preserveAspect = true;
                UIFactory.Place(li.rectTransform, new Vector2(0.2f, 0.5f), new Vector2(0.8f, 0.5f), new Vector2(0, 60), new Vector2(0, 400));
            }
            else
            {
                var title = UIFactory.Label(root.transform, "We Got Guns Again", 96, UIFactory.Ink, TextAnchor.LowerCenter);
                UIFactory.Place(title.rectTransform, new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(0, 60), new Vector2(0, 220));
            }
            var sub = UIFactory.Label(root.transform, "カウンセリング・シミュレーション　序章 試作版", 32, UIFactory.Dim, TextAnchor.UpperCenter);
            UIFactory.Place(sub.rectTransform, new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(0, -20), new Vector2(0, 20));

            var buttons = UIFactory.Rect("Buttons", root.transform);
            UIFactory.Place(buttons, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(-220, 140), new Vector2(220, 360));
            UIFactory.VList(buttons.gameObject, 20, 0);
            UIFactory.Size(UIFactory.Btn(buttons, "はじめから", 36, () => started = true), 90);
            UIFactory.Size(UIFactory.Btn(buttons, "終了", 36, Quit), 90);

            while (!started) yield return null;
            Destroy(root.gameObject);
        }

        static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public IEnumerator Card(string title, string sub)
        {
            HideDialogue();
            bool done = false;
            var root = UIFactory.Panel(cardLayer, "Card", Color.black);
            UIFactory.Stretch(root.rectTransform);
            var t = UIFactory.Label(root.transform, title, 72, UIFactory.Ink, TextAnchor.MiddleCenter);
            UIFactory.Place(t.rectTransform, new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(0, -10), new Vector2(0, 120));
            var s = UIFactory.Label(root.transform, sub ?? "", 30, UIFactory.Dim, TextAnchor.UpperCenter);
            UIFactory.Place(s.rectTransform, new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(0, -80), new Vector2(0, -30));
            var hint = UIFactory.Label(root.transform, "クリックで進む", 24, UIFactory.Dim, TextAnchor.LowerCenter);
            UIFactory.Place(hint.rectTransform, Vector2.zero, new Vector2(1, 0), new Vector2(0, 40), new Vector2(0, 90));
            var b = root.gameObject.AddComponent<Button>();
            b.transition = Selectable.Transition.None;
            b.onClick.AddListener(() => done = true);
            while (!done) yield return null;
            Destroy(root.gameObject);
        }
    }
}
