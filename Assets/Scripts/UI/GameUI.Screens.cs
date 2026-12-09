using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using WGGA.Core;
using WGGA.Data;

namespace WGGA.UI
{
    // 全画面の画面: タイトル・戦況報告・進路の提案・所持品
    // 見た目はプレハブ（Assets/Resources/UI/）側で変えられる。ここは中身を入れて、押されたら返すだけ。
    public partial class GameUI
    {
        T OpenScreen<T>(string path, System.Func<Transform, T> build) where T : Component
        {
            modalCount++;
            var v = UIPrefabs.Spawn(path, modalLayer, build);
            var rt = (RectTransform)v.transform;
            UIFactory.Stretch(rt);
            return v;
        }

        // ───────── タイトル ─────────

        public IEnumerator Title()
        {
            bool started = false;
            var v = UIPrefabs.Spawn(UIBuilder.TitleScreen, cardLayer, UIBuilder.BuildTitle);
            UIFactory.Stretch((RectTransform)v.transform);

            if (v.shade != null && v.shade.sprite == null) v.shade.sprite = UIFactory.FadeRight;
            // 背景の置き場所: Assets/Resources/Art/UI/title_bg.png（なければカウンセリング室の背景）
            if (v.background != null && v.background.sprite == null)
            {
                var bg = UIFactory.LoadArt("Art/UI/title_bg") ?? UIFactory.LoadArt("Art/Backgrounds/counsel");
                if (bg != null) v.background.sprite = bg;
                else v.background.gameObject.SetActive(false);
            }
            // ロゴの置き場所: Assets/Resources/Art/UI/title_logo.png
            var logo = UIFactory.LoadArt("Art/UI/title_logo");
            if (logo != null && v.logo != null)
            {
                v.logo.sprite = logo;
                v.logo.gameObject.SetActive(true);
                if (v.titleText != null) v.titleText.gameObject.SetActive(false);
            }

            if (v.startButton != null) v.startButton.onClick.AddListener(() => started = true);
            if (v.quitButton != null) v.quitButton.onClick.AddListener(Quit);
            // まだ作っていない項目は押せないようにしておく
            foreach (var b in new[] { v.continueButton, v.recordButton, v.settingsButton })
            {
                if (b == null) continue;
                var bv = b.GetComponent<ButtonView>();
                if (bv != null) bv.SetInteractable(false);
                else b.interactable = false;
            }

            while (!started) yield return null;
            Destroy(v.gameObject);
        }

        static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        // ───────── 戦況報告 ─────────
        // title は「戦況報告　12月3日 朝」のように書くと、全角スペースの後ろが見出しの上の小さな文字になる。

        public IEnumerator WarReport(string title, string[] lines, string headline, string quote, string quoteFrom)
        {
            bool done = false;
            var v = OpenScreen(UIBuilder.WarReportScreen, UIBuilder.BuildWarReport);

            title = string.IsNullOrEmpty(title) ? "戦況報告" : title;
            int sp = title.IndexOf('　');
            if (v.heading != null) v.heading.text = sp > 0 ? title.Substring(0, sp) : title;
            if (v.when != null) v.when.text = sp > 0 ? title.Substring(sp + 1) : "";

            if (v.paper != null) v.paper.SetActive(!string.IsNullOrEmpty(headline));
            if (v.headline != null) v.headline.text = headline ?? "";

            for (int i = 0; i < GameState.FrontIds.Length && i < v.columns.Length; i++)
            {
                var col = v.columns[i];
                if (col == null) continue;
                string id = GameState.FrontIds[i];
                int st = state.Fronts[id];
                var info = state.Info(id);
                var color = UIFactory.StatusColor(st);
                if (col.topBar != null) col.topBar.color = color;
                if (col.frontName != null) col.frontName.text = GameState.FrontNames[i];
                if (col.role != null) col.role.text = GameState.FrontRoles[i];
                if (col.status != null)
                {
                    col.status.text = GameState.StatusNames[st];
                    col.status.color = color;
                }
                if (col.trend != null) col.trend.text = info != null ? info.trend ?? "" : "";
                for (int k = 0; k < col.scale.Length && k < 4; k++)
                {
                    if (col.scale[k] != null) col.scale[k].color = k == st ? UIFactory.StatusColor(k) : new Color(0.93f, 0.90f, 0.85f, 0.08f);
                    if (col.scaleLabels[k] != null)
                    {
                        col.scaleLabels[k].text = GameState.StatusNames[k];
                        col.scaleLabels[k].color = k == st ? UIFactory.OnGold : UIFactory.Dim;
                    }
                }
                if (col.report != null) col.report.text = info != null ? info.report ?? "" : "";
                bool hasStudents = info != null && !string.IsNullOrEmpty(info.students);
                bool hasWanted = info != null && !string.IsNullOrEmpty(info.wanted);
                if (col.studentsRow != null) col.studentsRow.SetActive(hasStudents);
                if (col.wantedRow != null) col.wantedRow.SetActive(hasWanted);
                if (col.students != null) col.students.text = hasStudents ? info.students : "";
                if (col.wanted != null) col.wanted.text = hasWanted ? info.wanted : "";
            }

            if (v.quoteRow != null) v.quoteRow.SetActive(!string.IsNullOrEmpty(quote));
            if (v.quote != null) v.quote.text = quote ?? "";
            if (v.quoteFrom != null && !string.IsNullOrEmpty(quoteFrom)) v.quoteFrom.text = quoteFrom;
            if (v.extra != null) v.extra.text = lines != null ? string.Join("\n", lines) : "";

            v.closeButton.onClick.AddListener(() => done = true);
            while (!done) yield return null;
            CloseModal(v.gameObject);
        }

        // ───────── 進路の提案 ─────────

        public IEnumerator Course(string targetId, string targetName, string when, string prompt, Option[] options, Result<int> result)
        {
            result.value = -1;
            int selected = -1;
            var v = OpenScreen(UIBuilder.CourseScreen, UIBuilder.BuildCourse);

            // 左：生徒と、カルテに書いた「見抜けたこと」
            var art = UIFactory.LoadArt("Art/Characters/" + targetId);
            if (v.portrait != null)
            {
                if (art != null) v.portrait.sprite = art;
                else v.portrait.gameObject.SetActive(false);
            }
            if (v.studentName != null) v.studentName.text = targetName;
            if (v.notesList != null)
            {
                int n = 0;
                foreach (var note in state.Karte)
                    if (note.target == targetId)
                    {
                        UIFactory.Label(v.notesList, "・" + note.text, 19, UIFactory.Ink);
                        n++;
                    }
                if (n == 0) UIFactory.Label(v.notesList, "まだ何も見抜けていない。", 19, UIFactory.Dim);
                UIFactory.ApplyFont(v.notesList.gameObject);
            }

            if (v.when != null) v.when.text = string.IsNullOrEmpty(when) ? "進路の提案" : when;
            if (v.prompt != null) v.prompt.text = prompt ?? "";

            // いまの戦況（生徒の数値は見せないが、戦線の状況だけは見せる）
            if (v.frontsRow != null)
            {
                UIFactory.Clear(v.frontsRow);
                var lbl = UIFactory.Label(v.frontsRow, "いまの戦況", 18, UIFactory.Sub, TextAnchor.MiddleLeft);
                UIFactory.Size(lbl, -1, -1, 110);
                for (int i = 0; i < GameState.FrontIds.Length; i++)
                {
                    int st = state.Fronts[GameState.FrontIds[i]];
                    var chip = UIFactory.Panel(v.frontsRow, "Front", UIFactory.Tint, false);
                    UIFactory.Size(chip, -1, -1, 220);
                    var bar = UIFactory.Panel(chip.transform, "Bar", UIFactory.StatusColor(st), false);
                    UIFactory.Place(bar.rectTransform, Vector2.zero, new Vector2(0, 1), Vector2.zero, new Vector2(4.5f, 0));
                    var t1 = UIFactory.Label(chip.transform, GameState.FrontNames[i], 20, UIFactory.Ink, TextAnchor.MiddleLeft);
                    UIFactory.Stretch(t1.rectTransform, 20, 0, 0, 0);
                    var t2 = UIFactory.Label(chip.transform, GameState.StatusNames[st], 20, UIFactory.StatusColor(st), TextAnchor.MiddleRight);
                    t2.fontStyle = FontStyle.Bold;
                    UIFactory.Stretch(t2.rectTransform, 0, 0, 16, 0);
                }
                UIFactory.ApplyFont(v.frontsRow.gameObject);
            }

            // 進路のカード
            var cards = new List<CourseCardView>();
            UIFactory.Clear(v.grid);
            for (int i = 0; i < options.Length; i++)
            {
                int idx = i;
                var c = UIPrefabs.Spawn(UIBuilder.CourseCard, v.grid, UIBuilder.BuildCourseCard);
                c.title.text = options[i].text;
                if (c.desc != null) c.desc.text = options[i].desc ?? "";
                c.button.onClick.AddListener(() => selected = idx);
                cards.Add(c);
            }

            if (v.karteButton != null) v.karteButton.onClick.AddListener(() => StartCoroutine(Karte(null)));
            bool confirmed = false;
            v.confirmButton.onClick.AddListener(() => { if (selected >= 0) confirmed = true; });

            int shown = -2;
            while (!confirmed)
            {
                if (shown != selected)
                {
                    shown = selected;
                    for (int i = 0; i < cards.Count; i++)
                    {
                        bool on = i == selected;
                        if (cards[i].background != null) cards[i].background.color = on ? new Color(0.79f, 0.64f, 0.36f, 0.16f) : new Color(1, 1, 1, 0.04f);
                        UIFactory.SetFrameColor(cards[i].frame, on ? UIFactory.GoldLight : new Color(0.93f, 0.90f, 0.85f, 0.2f));
                    }
                    var o = selected >= 0 ? options[selected] : null;
                    if (v.thought != null)
                    {
                        v.thought.text = o == null ? "進路を選ぶと、理人の考えがここに出る。"
                            : !string.IsNullOrEmpty(o.note) ? o.note : (o.desc ?? "");
                        v.thought.color = o == null ? UIFactory.Dim : UIFactory.Ink;
                    }
                    bool hasVoice = o != null && !string.IsNullOrEmpty(o.voice);
                    if (v.voiceBox != null) v.voiceBox.SetActive(hasVoice);
                    if (hasVoice)
                    {
                        if (v.voiceFrom != null) v.voiceFrom.text = o.voiceFrom ?? "";
                        if (v.voice != null) v.voice.text = o.voice;
                    }
                    var cb = v.confirmButton.GetComponent<ButtonView>();
                    if (cb != null) cb.SetInteractable(o != null);
                    else v.confirmButton.interactable = o != null;
                    if (v.confirmLabel != null) v.confirmLabel.text = o == null ? "進路を選んでください" : $"「{o.text}」を提案する";
                }
                yield return null;
            }

            result.value = selected;
            CloseModal(v.gameObject);
        }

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
