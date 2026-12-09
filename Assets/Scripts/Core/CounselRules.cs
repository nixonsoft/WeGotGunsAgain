using System.Collections.Generic;
using UnityEngine;

namespace WGGA.Core
{
    // 選択肢のポイントと、面談・1日の判定（2026-12-09 仕様）
    //   ・選択肢には「生徒への好感度」と「助手への好感度」のポイント（+1 / 0 / -1）が付く
    //   ・3択のうち1つは禁忌肢
    //   ・1人の面談（6回選ぶ想定）で 4ポイントに届かないと戦況が悪化
    //   ・その日の面談の合計が「人数 × 4」に届かないと戦況が悪化。これが続くと謀反エンド
    // 「仮」と書いた値は未確定。ここを変えれば全体に効く。
    public static class CounselRules
    {
        // 好感度を画面に出すか（テスト用。false にすれば数値は一切出なくなる）
        public static bool ShowAffection = true;

        public const int TurnsPerSession = 6;   // 1人あたりの選択回数（想定）
        public const int NeedPerSession = 4;    // その回数で必要なポイント
        // 謀反エンドの条件（2026-12-09 ANOUZ 了承。今後変わる可能性あり）
        public static int BadDaysForRebellion = 2;           // 何日届かなかったら謀反エンドか
        public static bool RebellionNeedsConsecutive = true; // true: 連続した日数で数える / false: 通算で数える
        public const int TabooStudentDefault = -1; // 禁忌肢にポイントを書いていないときの生徒ポイント（面談は続く。確定）
        public const string DefaultFront = "front"; // 悪化させる戦線（確定: 前線。counselStart の id で変えられる）

        // 選ぶ回数が6回でない面談は、同じ割合（4/6）で必要ポイントを決める（例: 3回なら2）
        public static int NeedFor(int turns)
        {
            if (turns <= 0) turns = TurnsPerSession;
            return Mathf.Max(1, Mathf.RoundToInt(NeedPerSession * turns / (float)TurnsPerSession));
        }

        public static string AffVar(string target) { return "aff_" + target; }
        public const string AssistantVar = "aff_assistant";
    }

    public class SessionResult
    {
        public string target;
        public int points, need, taboo;
        public bool worsened;
        public string front, before, after;
    }

    public class DayResult
    {
        public int points, need, students, badDays;
        public bool worsened, rebellion;
        public string front, before, after;
    }

    // GameState に持たせる面談の記録
    public partial class GameState
    {
        public string SessionTarget { get; private set; }
        public int SessionPoints { get; private set; }
        public int SessionNeed { get; private set; }
        public int SessionTaboo { get; private set; }
        string sessionFront;
        public int DayPoints { get; private set; }
        public int DayStudents { get; private set; }
        public int DayNeed { get; private set; }
        public int BadDays { get; private set; }

        public bool InSession { get { return !string.IsNullOrEmpty(SessionTarget); } }

        public void BeginSession(string target, int turns, int need, string front)
        {
            SessionTarget = target;
            SessionPoints = 0;
            SessionTaboo = 0;
            SessionNeed = need > 0 ? need : CounselRules.NeedFor(turns);
            sessionFront = string.IsNullOrEmpty(front) ? CounselRules.DefaultFront : front;
        }

        // 選択肢のポイントを入れる。戻り値は実際に入った生徒ポイント。
        public int AddPoints(int student, int assistant, bool taboo)
        {
            if (taboo && student == 0) student = CounselRules.TabooStudentDefault;
            if (InSession)
            {
                SessionPoints += student;
                if (taboo) SessionTaboo++;
                Add(CounselRules.AffVar(SessionTarget), student);
            }
            Add(CounselRules.AssistantVar, assistant);
            return student;
        }

        public SessionResult EndSession()
        {
            if (!InSession) return null;
            var r = new SessionResult
            {
                target = SessionTarget, points = SessionPoints, need = SessionNeed, taboo = SessionTaboo,
                front = sessionFront,
            };
            DayPoints += SessionPoints;
            DayNeed += SessionNeed;
            DayStudents++;
            if (SessionPoints < SessionNeed) Worsen(sessionFront, out r.before, out r.after, out r.worsened);
            Debug.Log($"[面談判定] {r.target} {r.points}/{r.need} 禁忌{r.taboo} 悪化={r.worsened}");
            SessionTarget = null;
            return r;
        }

        // その日の判定。needPerStudent が 0 なら面談ごとの必要ポイントの合計を使う（6回の面談なら1人4）。
        public DayResult EndDay(int needPerStudent, string front)
        {
            var r = new DayResult
            {
                points = DayPoints,
                students = DayStudents,
                need = needPerStudent > 0 ? needPerStudent * DayStudents : DayNeed,
                front = string.IsNullOrEmpty(front) ? CounselRules.DefaultFront : front,
            };
            if (r.students > 0 && r.points < r.need)
            {
                BadDays++;
                Worsen(r.front, out r.before, out r.after, out r.worsened);
            }
            else if (r.students > 0 && CounselRules.RebellionNeedsConsecutive)
            {
                BadDays = 0; // 基準を満たした日があれば数え直す
            }
            r.badDays = BadDays;
            r.rebellion = BadDays >= CounselRules.BadDaysForRebellion;
            Debug.Log($"[1日の判定] {r.points}/{r.need}（{r.students}人） 届かなかった日={BadDays} 謀反={r.rebellion}");
            DayPoints = DayStudents = DayNeed = 0;
            return r;
        }

        void Worsen(string front, out string before, out string after, out bool worsened)
        {
            if (!Fronts.ContainsKey(front)) front = CounselRules.DefaultFront;
            before = FrontStatus(front);
            Fronts[front] = Mathf.Min(StatusNames.Length - 1, Fronts[front] + 1);
            after = FrontStatus(front);
            worsened = true;
        }

        public int Affection(string target) { return Get(CounselRules.AffVar(target)); }
        public int AssistantAffection { get { return Get(CounselRules.AssistantVar); } }
    }
}
