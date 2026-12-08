using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using WGGA.Core;
using WGGA.Data;

namespace WGGA.UI
{
    // 持ち物とアイテム
    public partial class GameUI
    {
        // ───────── アイテム ─────────

        public IEnumerator ItemSelect(string prompt, bool selectable, Result<string> result)
        {
            result.value = null;
            bool done = false;
            var panel = OpenModal(selectable ? "アイテムを使う" : "持ち物", new Vector2(1240, 900), UIFactory.PanelBg, UIFactory.Ink, out var body, out var root);
            var content = UIFactory.ScrollList(body, 14, 10);
            if (!string.IsNullOrEmpty(prompt))
                UIFactory.Label(content, prompt, 30, UIFactory.Dim);

            if (state.Inventory.Count == 0)
                UIFactory.Label(content, "何も持っていない。", 30, UIFactory.Dim);

            foreach (var itemId in state.Inventory)
            {
                var def = findItem(itemId);
                var row = UIFactory.Panel(content, "Item", new Color(0.13f, 0.14f, 0.17f), false);
                UIFactory.VList(row.gameObject, 6, 20);
                UIFactory.Label(row.transform, def != null ? $"{def.name}　〔{def.kind}〕" : itemId, 32, UIFactory.Ink);
                if (def != null && !string.IsNullOrEmpty(def.desc))
                    UIFactory.Label(row.transform, def.desc, 26, UIFactory.Dim);
                bool usable = IsItemUsable(def);
                if (!usable)
                {
                    // 信頼が育つまでは使えない。数値は出さず、言葉だけで知らせる。
                    string why = def != null && !string.IsNullOrEmpty(def.lockedText) ? def.lockedText : "今はまだ、使える雰囲気ではない。";
                    UIFactory.Label(row.transform, "（" + why + "）", 26, new Color(0.75f, 0.55f, 0.35f));
                }
                else if (selectable)
                {
                    string captured = itemId;
                    UIFactory.Size(UIFactory.Btn(row.transform, "これを使う", 28, () => { result.value = captured; done = true; }, UIFactory.Accent, Color.white), 64);
                }
            }

            FooterButton(panel, selectable ? "使わない" : "閉じる", () => done = true);
            while (!done) yield return null;
            CloseModal(root);
        }

        public bool IsItemUsable(ItemDef def)
        {
            if (def == null || string.IsNullOrEmpty(def.unlockVar)) return true;
            return state.Get(def.unlockVar) >= Mathf.Max(1, def.unlockValue);
        }
    }
}
