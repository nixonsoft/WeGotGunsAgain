using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using WGGA.Core;
using WGGA.Data;

namespace WGGA.UI
{
    // SNS
    public partial class GameUI
    {
        // ───────── SNS ─────────

        public IEnumerator Sns(string title, Post[] posts)
        {
            bool done = false;
            var panel = OpenModal(title ?? "SNS", new Vector2(820, 980), new Color(0.97f, 0.97f, 0.98f), new Color(0.1f, 0.1f, 0.12f), out var body, out var root);
            var content = UIFactory.ScrollList(body, 18, 6);
            var ink = new Color(0.12f, 0.12f, 0.14f);
            var sub = new Color(0.45f, 0.46f, 0.50f);

            if (posts != null)
                foreach (var p in posts)
                {
                    var card = UIFactory.Panel(content, "Post", Color.white, false);
                    UIFactory.VList(card.gameObject, 10, 22);
                    UIFactory.Label(card.transform, $"{p.author}　{p.handle}", 26, sub);
                    UIFactory.Label(card.transform, p.text, 30, ink);
                    if (!string.IsNullOrEmpty(p.photo))
                    {
                        var photo = UIFactory.Panel(card.transform, "Photo", UIFactory.Hex(p.photoColor, new Color(0.6f, 0.6f, 0.65f)), false);
                        UIFactory.Size(photo, 260, 260);
                        var cap = UIFactory.Label(photo.transform, "［写真］" + p.photo, 24, new Color(1, 1, 1, 0.9f), TextAnchor.LowerLeft);
                        UIFactory.Stretch(cap.rectTransform, 16, 12, 16, 12);
                    }
                    if (!string.IsNullOrEmpty(p.noteText))
                    {
                        var post = p;
                        var holder = UIFactory.Rect("NoteHolder", card.transform);
                        UIFactory.VList(holder.gameObject, 0, 0);
                        Button btn = null;
                        btn = UIFactory.Btn(holder, "気になる", 26, () =>
                        {
                            state.AddNote(post.noteTarget, post.noteText);
                            Destroy(btn.gameObject);
                            UIFactory.Label(holder, "（カルテに書き留めた）" + post.noteText, 26, UIFactory.Accent);
                        }, new Color(0.88f, 0.89f, 0.92f), ink);
                        UIFactory.Size(btn, 60);
                    }
                }

            FooterButton(panel, "スマホを置く", () => done = true);
            while (!done) yield return null;
            CloseModal(root);
        }
    }
}
