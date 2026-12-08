using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using WGGA.Core;
using WGGA.Data;

namespace WGGA.UI
{
    // 右上のメニュー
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

            if (state.Unlocked.Contains("karte"))
                UIFactory.Size(UIFactory.Btn(bar, "カルテ", 28, () => StartCoroutine(Karte(null))), -1, -1, 190);
            if (state.Unlocked.Contains("war"))
                UIFactory.Size(UIFactory.Btn(bar, "戦況", 28, () => StartCoroutine(WarReport("戦況報告", null))), -1, -1, 190);
            if (state.Unlocked.Contains("items"))
                UIFactory.Size(UIFactory.Btn(bar, "持ち物", 28, () => StartCoroutine(ItemSelect(null, false, new Result<string>()))), -1, -1, 190);
        }
    }
}
