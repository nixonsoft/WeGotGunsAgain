using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using WGGA.Core;
using WGGA.Data;

namespace WGGA.UI
{
    // 進路の提案
    public partial class GameUI
    {
        // ───────── 進路の提案 ─────────

        public IEnumerator Course(string targetName, string prompt, Option[] options, Result<int> result)
        {
            result.value = -1;
            var panel = OpenModal($"進路の提案　{targetName}", new Vector2(1300, 980), UIFactory.PanelBg, UIFactory.Ink, out var body, out var root);
            var content = UIFactory.ScrollList(body, 14, 10);

            // 3つの戦線の状況だけは見せる（生徒の数値は見せない）
            var fronts = UIFactory.Rect("Fronts", content);
            var h = fronts.gameObject.AddComponent<HorizontalLayoutGroup>();
            h.spacing = 12;
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = true;
            UIFactory.Size(fronts, 70, 70);
            for (int i = 0; i < GameState.FrontIds.Length; i++)
            {
                int st = state.Fronts[GameState.FrontIds[i]];
                var b = UIFactory.Panel(fronts, "Front", UIFactory.StatusColor(st), false);
                var t = UIFactory.Label(b.transform, $"{GameState.FrontNames[i]}：{GameState.StatusNames[st]}", 28, Color.white, TextAnchor.MiddleCenter);
                UIFactory.Stretch(t.rectTransform);
            }

            if (!string.IsNullOrEmpty(prompt))
                UIFactory.Label(content, prompt, 30, UIFactory.Dim);

            for (int i = 0; i < options.Length; i++)
            {
                int idx = i;
                var o = options[i];
                string label = string.IsNullOrEmpty(o.desc) ? o.text : $"{o.text}\n{o.desc}";
                var btn = UIFactory.Btn(content, label, 28, () => result.value = idx);
                var txt = btn.GetComponentInChildren<Text>();
                txt.alignment = TextAnchor.MiddleLeft;
                UIFactory.Size(btn, 110);
            }

            while (result.value < 0) yield return null;
            CloseModal(root);
        }
    }
}
