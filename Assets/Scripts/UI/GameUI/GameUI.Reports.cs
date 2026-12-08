using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using WGGA.Core;
using WGGA.Data;

namespace WGGA.UI
{
    // 新聞・書類と戦況報告
    public partial class GameUI
    {
        // ───────── 新聞・書類 ─────────

        public IEnumerator Document(string paperName, string headline, string[] lines)
        {
            bool done = false;
            var ink = new Color(0.12f, 0.11f, 0.10f);
            var panel = OpenModal(paperName ?? "", new Vector2(1200, 860), new Color(0.88f, 0.86f, 0.80f), ink, out var body, out var root);
            UIFactory.VList(body.gameObject, 18, 12);
            var rule = UIFactory.Panel(body, "Rule", ink, false);
            UIFactory.Size(rule, 4, 4);
            UIFactory.Size(UIFactory.Label(body, headline ?? "", 72, ink, TextAnchor.MiddleLeft), 100);
            if (lines != null)
                foreach (var l in lines)
                    UIFactory.Label(body, l, 30, ink);
            FooterButton(panel, "閉じる", () => done = true);
            while (!done) yield return null;
            CloseModal(root);
        }

        // ───────── 戦況報告 ─────────

        public IEnumerator WarReport(string title, string[] lines)
        {
            bool done = false;
            var panel = OpenModal(title ?? "戦況報告", new Vector2(1240, 860), UIFactory.PanelBg, UIFactory.Ink, out var body, out var root);
            UIFactory.VList(body.gameObject, 16, 10);

            for (int i = 0; i < GameState.FrontIds.Length; i++)
            {
                int st = state.Fronts[GameState.FrontIds[i]];
                var row = UIFactory.Panel(body, "Front", new Color(0.13f, 0.14f, 0.17f), false);
                UIFactory.Size(row, 96, 96);
                var name = UIFactory.Label(row.transform, $"{GameState.FrontNames[i]}（{GameState.FrontRoles[i]}）", 34, UIFactory.Ink, TextAnchor.MiddleLeft);
                UIFactory.Stretch(name.rectTransform, 30, 0, 260, 0);
                var badge = UIFactory.Panel(row.transform, "Status", UIFactory.StatusColor(st), false);
                UIFactory.Place(badge.rectTransform, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-230, -32), new Vector2(-30, 32));
                var bt = UIFactory.Label(badge.transform, GameState.StatusNames[st], 32, Color.white, TextAnchor.MiddleCenter);
                UIFactory.Stretch(bt.rectTransform);
            }

            if (lines != null && lines.Length > 0)
            {
                UIFactory.Size(UIFactory.Panel(body, "Space", new Color(0, 0, 0, 0), false), 10, 10);
                foreach (var l in lines)
                    UIFactory.Label(body, l, 30, UIFactory.Ink);
            }

            FooterButton(panel, "閉じる", () => done = true);
            while (!done) yield return null;
            CloseModal(root);
        }
    }
}
