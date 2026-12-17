using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using WGGA.Core;
using WGGA.Data;

namespace WGGA.UI
{
    public partial class GameUI
    {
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
    }
}
