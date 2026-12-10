using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using WGGA.Core;

namespace WGGA.UI
{
    // 好感度・ポイントの表示と、面談／1日の判定結果（2026-12-09 仕様）。
    // 好感度はテストのため表示中。CounselRules.ShowAffection を false にすると数値は出なくなる。
    public partial class GameUI
    {
        Text affectionText;
        string counselTargetName;

        void InitAffection()
        {
            affectionText = view.affectionText;
            if (affectionText == null && view.signalBox != null)
            {
                // 古いプレハブ（欄がない）でも出せるように、その場で足す
                affectionText = UIFactory.Label(view.signalBox.transform, "", 19, UIFactory.Rgb(0x8F, 0xB0, 0xD4));
                affectionText.name = "Affection";
            }
        }

        // 右上の「いまの様子」の下に好感度を出す。出したら true。
        bool UpdateAffection()
        {
            if (affectionText == null) return false;
            bool show = CounselRules.ShowAffection && state != null && counselMode;
            affectionText.gameObject.SetActive(show);
            if (!show) return false;
            string who = string.IsNullOrEmpty(counselTargetName) ? "生徒" : counselTargetName;
            string line = $"好感度（テスト表示）\n{who} {Signed(state.InSession ? state.Affection(state.SessionTarget) : 0)}　助手 {Signed(state.AssistantAffection)}";
            if (state.InSession)
                line += $"\nこの面談 {Signed(state.SessionPoints)} / 必要 {state.SessionNeed}" + (state.SessionTaboo > 0 ? $"　禁忌 {state.SessionTaboo}" : "");
            affectionText.text = line;
            return true;
        }

        static string Signed(int v) { return v > 0 ? "+" + v : v.ToString(); }

        // 選択肢を選んだ直後。今回のポイントを履歴に小さく残す。
        public void ShowPoints(int student, int assistant, bool taboo)
        {
            if (!counselMode) return;
            if (CounselRules.ShowAffection)
            {
                string who = string.IsNullOrEmpty(counselTargetName) ? "生徒" : counselTargetName;
                var t = AddLog(LogKind.Note, null, "");
                t.text = $"〔{who} {Signed(student)}／助手 {Signed(assistant)}{(taboo ? "　禁忌肢" : "")}〕";
                t.color = taboo ? UIFactory.Rgb(0xE5, 0x8F, 0x74) : UIFactory.Rgb(0x8F, 0xB0, 0xD4);
                FixLastWidth(t.text);
                ScrollLogToEnd();
            }
            UpdateSignalBox();
        }

        static string FrontName(string id)
        {
            int i = System.Array.IndexOf(GameState.FrontIds, id);
            return i >= 0 ? GameState.FrontNames[i] : id;
        }

        public IEnumerator SessionResultCard(string name, SessionResult r)
        {
            if (!CounselRules.ShowAffection && !r.worsened) yield break;
            string text = CounselRules.ShowAffection ? $"{name}　獲得 {Signed(r.points)} / 必要 {r.need}" + (r.taboo > 0 ? $"　禁忌肢 {r.taboo}回" : "") + "\n" : "";
            text += r.worsened ? $"手応えが足りなかった。戦況が悪化した（{FrontName(r.front)}：{r.before} → {r.after}）" : "戦況は変わらない。";
            yield return Card("面談の結果", text);
        }

        public IEnumerator DayResultCard(DayResult r)
        {
            if (r.students == 0) yield break;
            if (!CounselRules.ShowAffection && !r.worsened) yield break;
            string text = CounselRules.ShowAffection ? $"今日の面談 {r.students}人　合計 {Signed(r.points)} / 必要 {r.need}\n" : "";
            if (r.worsened)
            {
                text += $"戦況が悪化した（{FrontName(r.front)}：{r.before} → {r.after}）";
                if (CounselRules.ShowAffection) text += $"\n" + (CounselRules.RebellionNeedsConsecutive ? "続けて" : "通算で") + $"届かなかった日 {r.badDays} / {CounselRules.BadDaysForRebellion}";
            }
            else text += "戦況は持ちこたえた。";
            if (r.rebellion) text += "\n生徒たちの不満が、限界を越えた。";
            yield return Card("一日の終わり", text);
        }
    }
}
