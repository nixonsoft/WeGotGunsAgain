using System.Collections.Generic;
using UnityEngine;

namespace WGGA.Core
{
    public class KarteNote
    {
        public string target;
        public string text;
    }

    // ゲーム中の状態。数値（好感度など）は画面に出さず、Console にだけ出す。
    public partial class GameState
    {
        public static readonly string[] FrontIds = { "front", "support", "defense" };
        public static readonly string[] FrontNames = { "前線", "後方支援", "防衛部隊" };
        public static readonly string[] FrontRoles = { "敵拠点制圧", "物資供給など", "政府拠点守備" };
        public static readonly string[] StatusNames = { "優勢", "拮抗", "苦戦", "危機" };

        readonly Dictionary<string, int> vars = new Dictionary<string, int>();
        readonly Dictionary<string, string> strings = new Dictionary<string, string>();
        public readonly List<string> Inventory = new List<string>();
        public readonly List<KarteNote> Karte = new List<KarteNote>();
        public readonly Dictionary<string, int> Fronts = new Dictionary<string, int>
        {
            { "front", 1 }, { "support", 1 }, { "defense", 1 },
        };
        public readonly HashSet<string> Unlocked = new HashSet<string>();
        // 戦線ごとの報告文など（war 命令で書いたもの）。数値ではなく言葉だけ。
        public readonly Dictionary<string, WGGA.Data.FrontSet> FrontInfo = new Dictionary<string, WGGA.Data.FrontSet>();

        public int Get(string key)
        {
            return key != null && vars.TryGetValue(key, out var v) ? v : 0;
        }

        public void Set(string key, int value)
        {
            if (string.IsNullOrEmpty(key)) return;
            vars[key] = value;
            Debug.Log($"[隠し数値] {key} = {value}");
        }

        public void Add(string key, int delta)
        {
            Set(key, Get(key) + delta);
        }

        public void SetString(string key, string value)
        {
            if (string.IsNullOrEmpty(key)) return;
            strings[key] = value;
            Debug.Log($"[記録] {key} = {value}");
        }

        public string GetString(string key)
        {
            return key != null && strings.TryGetValue(key, out var v) ? v : null;
        }

        public void AddNote(string target, string text)
        {
            if (string.IsNullOrEmpty(text)) return;
            foreach (var n in Karte)
                if (n.target == target && n.text == text) return;
            Karte.Add(new KarteNote { target = target, text = text });
        }

        public void SetFront(string front, string status)
        {
            int idx = System.Array.IndexOf(StatusNames, status);
            if (idx < 0 || !Fronts.ContainsKey(front))
            {
                Debug.LogWarning($"戦線の指定が読めません: {front} / {status}");
                return;
            }
            Fronts[front] = idx;
        }

        // war 命令の1行を反映する。書いていない欄は前の値を残す。
        public void ApplyFront(WGGA.Data.FrontSet f)
        {
            if (f == null) return;
            if (!string.IsNullOrEmpty(f.status)) SetFront(f.front, f.status);
            if (!Fronts.ContainsKey(f.front ?? "")) return;
            if (!FrontInfo.TryGetValue(f.front, out var info))
            {
                info = new WGGA.Data.FrontSet { front = f.front };
                FrontInfo[f.front] = info;
            }
            if (!string.IsNullOrEmpty(f.trend)) info.trend = f.trend;
            if (!string.IsNullOrEmpty(f.report)) info.report = f.report;
            if (!string.IsNullOrEmpty(f.students)) info.students = f.students;
            if (!string.IsNullOrEmpty(f.wanted)) info.wanted = f.wanted;
        }

        public WGGA.Data.FrontSet Info(string front)
        {
            return front != null && FrontInfo.TryGetValue(front, out var f) ? f : null;
        }

        public string FrontStatus(string front)
        {
            return StatusNames[Mathf.Clamp(Fronts[front], 0, StatusNames.Length - 1)];
        }

        public static bool Compare(int a, string cmp, int b)
        {
            switch (cmp)
            {
                case ">": return a > b;
                case "<=": return a <= b;
                case "<": return a < b;
                case "==": return a == b;
                case "!=": return a != b;
                default: return a >= b;
            }
        }
    }
}
