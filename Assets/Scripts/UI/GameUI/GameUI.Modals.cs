using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using WGGA.Core;
using WGGA.Data;

namespace WGGA.UI
{
    // 手前に開く画面の共通処理
    public partial class GameUI
    {
        // ───────── モーダル共通 ─────────

        RectTransform OpenModal(string title, Vector2 size, Color panelColor, Color titleColor, out RectTransform body, out GameObject root)
        {
            modalCount++;
            var dim = UIFactory.Panel(modalLayer, "Modal", new Color(0, 0, 0, 0.6f));
            UIFactory.Stretch(dim.rectTransform);
            root = dim.gameObject;

            var panel = UIFactory.Panel(dim.transform, "Panel", panelColor);
            var prt = panel.rectTransform;
            prt.anchorMin = prt.anchorMax = new Vector2(0.5f, 0.5f);
            prt.sizeDelta = size;

            var t = UIFactory.Label(panel.transform, title, 40, titleColor, TextAnchor.MiddleLeft);
            UIFactory.Place(t.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(40, -90), new Vector2(-40, -20));

            body = UIFactory.Rect("Body", panel.transform);
            UIFactory.Stretch(body, 30, 120, 30, 100);
            return prt;
        }

        Button FooterButton(RectTransform panel, string text, Action onClick)
        {
            var b = UIFactory.Btn(panel, text, 30, onClick, UIFactory.Accent, Color.white);
            UIFactory.Place((RectTransform)b.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(-180, 24), new Vector2(180, 96));
            return b;
        }

        void CloseModal(GameObject root)
        {
            modalCount = Mathf.Max(0, modalCount - 1);
            Destroy(root);
            clicked = false;
        }
    }
}
