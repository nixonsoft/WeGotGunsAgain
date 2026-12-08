using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using WGGA.Core;
using WGGA.Data;

namespace WGGA.UI
{
    // カルテ
    public partial class GameUI
    {
        // ───────── カルテ ─────────

        public IEnumerator Karte(string[] studentIds)
        {
            bool done = false;
            var paper = new Color(0.93f, 0.92f, 0.88f);
            var ink = new Color(0.14f, 0.16f, 0.22f);
            var panel = OpenModal("カルテ", new Vector2(1240, 900), paper, ink, out var body, out var root);
            var content = UIFactory.ScrollList(body, 14, 12);

            var targets = new List<string>();
            foreach (var n in state.Karte)
                if (!targets.Contains(n.target)) targets.Add(n.target);

            if (targets.Count == 0)
                UIFactory.Label(content, "まだ何も書いていない。", 30, ink);

            foreach (var id in targets)
            {
                var def = findChar(id);
                UIFactory.Size(UIFactory.Label(content, def != null ? def.name : id, 38, UIFactory.Accent), 56);
                foreach (var n in state.Karte)
                    if (n.target == id)
                        UIFactory.Label(content, "・" + n.text, 30, ink);
            }

            FooterButton(panel, "閉じる", () => done = true);
            while (!done) yield return null;
            CloseModal(root);
        }
    }
}
