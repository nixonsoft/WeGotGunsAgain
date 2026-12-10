using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WGGA.Data;
using WGGA.UI;

namespace WGGA.Core
{
    // シナリオJSONの命令を上から順に実行する。
    public class ScenarioRunner
    {
        readonly GameState state;
        readonly GameUI ui;
        readonly ScenarioFile file;
        readonly Dictionary<string, int> labels = new Dictionary<string, int>();
        readonly Dictionary<string, BackgroundDef> backgrounds = new Dictionary<string, BackgroundDef>();
        readonly Dictionary<string, CharacterDef> characters = new Dictionary<string, CharacterDef>();

        // end 命令で渡されたエンディングの題と文（Ending シーンに出す）
        public string EndTitle { get; private set; }
        public string EndText { get; private set; }

        public ScenarioRunner(ScenarioFile file, GameState state, GameUI ui)
        {
            this.file = file;
            this.state = state;
            this.ui = ui;
            if (file.backgrounds != null)
                foreach (var b in file.backgrounds) backgrounds[b.id] = b;
            if (file.characters != null)
                foreach (var c in file.characters) characters[c.id] = c;
            for (int i = 0; i < file.commands.Length; i++)
                if (file.commands[i].op == "label" && !string.IsNullOrEmpty(file.commands[i].id))
                    labels[file.commands[i].id] = i;
        }

        public CharacterDef FindCharacter(string id)
        {
            return id != null && characters.TryGetValue(id, out var c) ? c : null;
        }

        string SpeakerName(string speaker)
        {
            if (string.IsNullOrEmpty(speaker)) return null;
            var c = FindCharacter(speaker);
            return c != null ? c.name : speaker;
        }

        void Apply(Effect[] effects)
        {
            if (effects == null) return;
            foreach (var e in effects) state.Add(e.var, e.add);
        }

        // variants があれば、条件に合った最初の台詞を使う（口調の変化など）
        string PickText(Cmd c)
        {
            if (c.variants != null)
                foreach (var v in c.variants)
                    if (GameState.Compare(state.Get(v.var), v.cmp, v.value)) return v.text;
            return c.text;
        }

        public IEnumerator Run()
        {
            var cmds = file.commands;
            int pc = 0;
            while (pc < cmds.Length)
            {
                var c = cmds[pc];
                pc++;
                string jumpTo = null;

                switch (c.op)
                {
                    case "label":
                        break;

                    case "chapter":
                        yield return ui.Card(c.title, c.text);
                        break;

                    case "bg":
                        if (backgrounds.TryGetValue(c.id, out var bg)) ui.SetBackground(bg);
                        else Debug.LogWarning("背景IDが見つかりません: " + c.id);
                        break;

                    case "show":
                        var def = FindCharacter(c.target);
                        if (def != null) ui.ShowCharacter(def, c.pos, c.face);
                        else Debug.LogWarning("キャラIDが見つかりません: " + c.target);
                        break;

                    case "hide":
                        ui.HideCharacter(string.IsNullOrEmpty(c.target) ? "all" : c.target);
                        break;

                    case "say":
                        yield return ui.Say(SpeakerName(c.speaker), PickText(c));
                        break;

                    case "choice":
                    {
                        if (!string.IsNullOrEmpty(c.text)) yield return ui.Say(SpeakerName(c.speaker), PickText(c));
                        var r = new Result<int>();
                        yield return ui.Choice(c.options, r);
                        var o = c.options[r.value];
                        Debug.Log($"[選択] {o.text}");
                        Apply(o.effects);
                        int got = state.AddPoints(o.student, o.assistant, o.taboo);
                        ui.ShowPoints(got, o.assistant, o.taboo);
                        jumpTo = o.jump;
                        break;
                    }

                    case "jump":
                        jumpTo = c.jump;
                        break;

                    case "set":
                        state.Set(c.var, c.value);
                        break;

                    case "add":
                        state.Add(c.var, c.value);
                        break;

                    case "if":
                        if (GameState.Compare(state.Get(c.var), c.cmp, c.value)) jumpTo = c.jump;
                        break;

                    case "ifCourse":
                        // course で選んだ値（value 文字列）で分岐する。text に比べる値を書く。
                        if (state.GetString(c.var) == c.text) jumpTo = c.jump;
                        break;

                    case "give":
                        if (!state.Inventory.Contains(c.id)) state.Inventory.Add(c.id);
                        break;

                    case "unlock":
                        state.Unlocked.Add(c.id);
                        ui.RefreshMenu();
                        break;

                    case "note":
                        state.AddNote(c.target, c.text);
                        break;

                    case "karte":
                        yield return ui.Karte(null);
                        break;

                    case "war":
                        if (c.fronts != null)
                            foreach (var f in c.fronts) state.ApplyFront(f);
                        break;

                    case "warReport":
                        ui.HideDialogue();
                        yield return ui.WarReport(c.title, c.lines, c.headline, c.quote, c.quoteFrom);
                        break;

                    case "counselStart":
                    {
                        // カウンセリング画面（左上に手段、左下に今日の会話、右に立ち絵）に切り替える
                        var who = FindCharacter(c.target);
                        // id: 点が足りないとき悪化させる戦線（front / support / defense。省くと前線）
                        state.BeginSession(c.target, c.value, c.need, c.id);
                        ui.BeginCounsel(who != null ? who.name : c.target, c.title, c.text, c.value, c.target);
                        break;
                    }

                    case "counselEnd":
                    {
                        var res = state.EndSession();
                        if (res != null)
                        {
                            var who = FindCharacter(res.target);
                            yield return ui.SessionResultCard(who != null ? who.name : res.target, res);
                        }
                        ui.EndCounsel();
                        break;
                    }

                    case "dayEnd":
                    {
                        // その日の面談の合計で判定。jump: 謀反エンドの飛び先
                        var res = state.EndDay(c.need, c.id);
                        yield return ui.DayResultCard(res);
                        if (res.rebellion) jumpTo = c.jump;
                        break;
                    }

                    case "signal":
                        ui.SetSignal(c.text);
                        break;

                    case "doc":
                        yield return ui.Document(c.title, c.headline, c.lines);
                        break;

                    case "sns":
                        ui.HideDialogue();
                        yield return ui.Sns(c.title, c.posts);
                        break;

                    case "item":
                    {
                        var r = new Result<string>();
                        yield return ui.ItemSelect(c.text, true, r);
                        string used = r.value; // 使えない品は選べないので、ここには来ない
                        ItemReaction hit = null;
                        if (used != null && c.items != null)
                        {
                            foreach (var it in c.items)
                                if (it.item == used) { hit = it; break; }
                            if (hit == null)
                                foreach (var it in c.items)
                                    if (it.item == "*") { hit = it; break; }
                        }
                        Debug.Log("[アイテム] " + (used ?? "使わない"));
                        if (hit != null)
                        {
                            Apply(hit.effects);
                            if (hit.consume) state.Inventory.Remove(used);
                            jumpTo = hit.jump;
                        }
                        else
                        {
                            jumpTo = c.defaultJump;
                        }
                        break;
                    }

                    case "course":
                    {
                        var who = FindCharacter(c.target);
                        var r = new Result<int>();
                        ui.HideDialogue();
                        yield return ui.Course(c.target, who != null ? who.name : c.target, c.title, c.text, c.options, r);
                        var o = c.options[r.value];
                        state.SetString(string.IsNullOrEmpty(c.var) ? "course_" + c.target : c.var, o.value ?? o.text);
                        Apply(o.effects);
                        jumpTo = o.jump;
                        break;
                    }

                    case "end":
                        // Ending シーンへ（GameController が移す）
                        EndTitle = c.title ?? "終";
                        EndText = c.text;
                        yield break;

                    default:
                        Debug.LogWarning("知らない命令です: " + c.op);
                        break;
                }

                if (!string.IsNullOrEmpty(jumpTo))
                {
                    if (labels.TryGetValue(jumpTo, out var target)) pc = target;
                    else
                    {
                        Debug.LogError("ラベルが見つかりません: " + jumpTo);
                        yield break;
                    }
                }
            }
        }
    }
}
