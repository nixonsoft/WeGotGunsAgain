using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WGGA.Core;
using WGGA.Data;

namespace WGGA.UI
{
    public partial class GameUI
    {
        // ───────── 所持品・アイテム使用 ─────────

        static readonly Dictionary<string, string> KindGlyph = new Dictionary<string, string>
        {
            { "交流", "交" }, { "記録", "記" }, { "記憶の品", "憶" }, { "薬", "薬" },
        };

        static Color KindColor(string kind)
        {
            switch (kind)
            {
                case "記録": return UIFactory.Rgb(0x8F, 0xB0, 0xD4);
                case "記憶の品": return UIFactory.Ink;
                case "薬": return UIFactory.Rgb(0xD9, 0x78, 0x5C);
                default: return UIFactory.Gold;
            }
        }

        static string Glyph(ItemDef d)
        {
            if (d == null || string.IsNullOrEmpty(d.kind)) return "？";
            return KindGlyph.TryGetValue(d.kind, out var g) ? g : d.kind.Substring(0, 1);
        }

        public bool IsItemUsable(ItemDef def)
        {
            if (def == null || string.IsNullOrEmpty(def.unlockVar)) return true;
            return state.Get(def.unlockVar) >= Mathf.Max(1, def.unlockValue);
        }

        // selectable が true のときは「使う」を押した品のIDを返す（使わなければ null）
        public IEnumerator ItemSelect(string prompt, bool selectable, Result<string> result)
        {
            result.value = null;
            bool done = false;
            var v = OpenScreen(UIBuilder.ItemScreen, UIBuilder.BuildItemScreen);
            if (v.heading != null) v.heading.text = selectable ? "アイテムを使う" : "所持品";
            if (v.prompt != null) v.prompt.text = prompt ?? "";

            string tab = "all";
            string sel = state.Inventory.Count > 0 ? state.Inventory[0] : null;
            bool dirty = true;

            v.useButton.onClick.AddListener(() =>
            {
                var d = findItem(sel);
                if (selectable && sel != null && IsItemUsable(d))
                {
                    result.value = sel;
                    done = true;
                }
            });
            v.backButton.onClick.AddListener(() => done = true);
            if (v.backLabel != null) v.backLabel.text = selectable ? "使わない" : "閉じる";

            while (!done)
            {
                if (dirty)
                {
                    dirty = false;
                    // 種類のタブ
                    UIFactory.Clear(v.tabs);
                    var kinds = new List<string> { "all" };
                    foreach (var id in state.Inventory)
                    {
                        var d = findItem(id);
                        if (d != null && !string.IsNullOrEmpty(d.kind) && !kinds.Contains(d.kind)) kinds.Add(d.kind);
                    }
                    foreach (var k in kinds)
                    {
                        string kk = k;
                        var t = UIPrefabs.Spawn(UIBuilder.ItemTab, v.tabs, UIBuilder.BuildItemTab);
                        t.label.text = k == "all" ? "すべて" : k;
                        bool on = k == tab;
                        if (t.background != null) t.background.color = on ? UIFactory.Gold : new Color(12 / 255f, 16 / 255f, 25 / 255f, 0.85f);
                        t.hoverColor = on ? UIFactory.OnGold : UIFactory.GoldLight;
                        t.SetLabelColor(on ? UIFactory.OnGold : UIFactory.Ink);
                        t.button.onClick.AddListener(() => { tab = kk; dirty = true; });
                    }

                    // 枠
                    UIFactory.Clear(v.grid);
                    foreach (var id in state.Inventory)
                    {
                        var d = findItem(id);
                        if (tab != "all" && (d == null || d.kind != tab)) continue;
                        string cid = id;
                        var s = UIPrefabs.Spawn(UIBuilder.ItemSlot, v.grid, UIBuilder.BuildItemSlot);
                        var tone = KindColor(d != null ? d.kind : null);
                        s.glyph.text = Glyph(d);
                        s.glyph.color = tone;
                        if (s.glyphFrame != null) UIFactory.SetFrameColor(s.glyphFrame.transform.Find("Frame"), tone);
                        s.itemName.text = d != null ? d.name : id;
                        if (s.kind != null) s.kind.text = d != null ? d.kind : "";
                        if (s.group != null) s.group.alpha = IsItemUsable(d) ? 1f : 0.55f;
                        bool on = id == sel;
                        if (s.background != null) s.background.color = on ? new Color(0.79f, 0.64f, 0.36f, 0.18f) : new Color(12 / 255f, 16 / 255f, 25 / 255f, 0.85f);
                        var frame = s.transform.Find("Frame");
                        UIFactory.SetFrameColor(frame, on ? UIFactory.GoldLight : new Color(0.93f, 0.90f, 0.85f, 0.2f));
                        s.button.onClick.AddListener(() => { sel = cid; dirty = true; });
                    }
                    if (state.Inventory.Count == 0)
                    {
                        var none = UIFactory.Label(v.grid, "何も持っていない。", 22, UIFactory.Dim);
                        UIFactory.ApplyFont(none.gameObject);
                    }

                    // 右の詳細
                    var def = findItem(sel);
                    bool usable = sel != null && IsItemUsable(def);
                    var dtone = KindColor(def != null ? def.kind : null);
                    if (v.detailTopBar != null) v.detailTopBar.color = dtone;
                    if (v.glyph != null) { v.glyph.text = sel != null ? Glyph(def) : ""; v.glyph.color = dtone; }
                    if (v.glyphFrame != null) UIFactory.SetFrameColor(v.glyphFrame.transform.Find("Frame"), dtone);
                    if (v.itemName != null) v.itemName.text = def != null ? def.name : (sel ?? "");
                    if (v.kind != null) v.kind.text = def != null ? def.kind : "";
                    if (v.desc != null) v.desc.text = def != null ? def.desc ?? "" : "";
                    // 信頼が育つまでは使えない。数値は出さず、言葉だけで知らせる。
                    string why = sel == null ? "" : !usable
                        ? (def != null && !string.IsNullOrEmpty(def.lockedText) ? def.lockedText : "今はまだ、使える雰囲気ではない。")
                        : "";
                    if (v.warnBox != null) v.warnBox.SetActive(why.Length > 0);
                    if (v.warn != null) v.warn.text = why;

                    bool canUse = selectable && usable;
                    bool drug = def != null && def.kind == "薬";
                    v.useButton.gameObject.SetActive(selectable);
                    if (v.useLabel != null)
                        v.useLabel.text = !usable ? "今は使えない" : (drug ? "投与する" : "使う");
                    if (v.useButton.image != null)
                        v.useButton.image.color = !canUse ? new Color(0.93f, 0.90f, 0.85f, 0.12f)
                            : drug ? UIFactory.Rgb(0xB5, 0x45, 0x2F) : UIFactory.Gold;
                    var fg = drug ? UIFactory.Rgb(0xFF, 0xF4, 0xEE) : UIFactory.OnGold;
                    var ub = v.useButton.GetComponent<ButtonView>();
                    if (ub != null)
                    {
                        ub.hoverColor = fg;
                        ub.labelColor = fg;
                        ub.SetInteractable(canUse);
                    }
                    else
                    {
                        v.useButton.interactable = canUse;
                        if (v.useLabel != null) v.useLabel.color = canUse ? fg : UIFactory.Dim;
                    }
                }
                yield return null;
            }
            CloseModal(v.gameObject);
        }
    }
}
