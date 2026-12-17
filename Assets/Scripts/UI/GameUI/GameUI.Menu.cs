using System;
using UnityEngine;
using UnityEngine.UI;
using WGGA.Core;

namespace WGGA.UI
{
    public partial class GameUI
    {
        // ───────── メニュー（カルテ・戦況・持ち物） ─────────

        public void RefreshMenu()
        {
            UIFactory.Clear(menuLayer);
            if (state == null) return;
            var bar = UIFactory.Rect("MenuBar", menuLayer);
            UIFactory.Place(bar, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-640, -100), new Vector2(-30, -30));
            var h = bar.gameObject.AddComponent<HorizontalLayoutGroup>();
            h.spacing = 12;
            h.childAlignment = TextAnchor.MiddleRight;
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = false;
            h.childForceExpandHeight = true;

            if (state.Unlocked.Contains("karte")) MenuButton(bar, "カルテ", () => StartCoroutine(Karte(null)));
            if (state.Unlocked.Contains("war")) MenuButton(bar, "戦況", () => StartCoroutine(WarReport("戦況報告", null, null, null, null)));
            if (state.Unlocked.Contains("items")) MenuButton(bar, "持ち物", () => StartCoroutine(ItemSelect(null, false, new Result<string>())));
        }

        void MenuButton(Transform parent, string text, Action onClick)
        {
            var b = UIPrefabs.Spawn(UIBuilder.MenuButton, parent, UIBuilder.BuildMenuButton);
            b.label.text = text;
            b.button.onClick.AddListener(() => onClick());
        }
    }
}
