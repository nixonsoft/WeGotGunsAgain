using System.Collections;
using UnityEngine;
using WGGA.Core;

namespace WGGA.UI
{
    public partial class GameUI
    {
        // ───────── 新聞・書類 ─────────

        public IEnumerator Document(string paperName, string headline, string[] lines)
        {
            var v = OpenModal(UIBuilder.DocumentModal, UIBuilder.BuildDocumentModal, out var done);
            if (v.title != null) v.title.text = paperName ?? "";
            if (v.headline != null) v.headline.text = headline ?? "";
            if (v.body != null) v.body.text = lines != null ? string.Join("\n", lines) : "";
            while (!done[0]) yield return null;
            CloseModal(v.gameObject);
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
    }
}
