using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using WGGA.Data;

namespace WGGA.UI
{
    // カウンセリング画面（UI案「8. 新レイアウト」）
    //   左上: 手段（会話・アイテム・行動のタブ＋選択肢）
    //   左下: 今日の会話（当日分の履歴。黒基調の半透明、四角い吹き出し、理人は右・ほかは左）
    //   右  : キャラの立ち絵。右上に「いまの様子」と「このコマ」の残り回数
    // シナリオの counselStart 〜 counselEnd の間は、台詞も選択肢もこの画面に出る。
    public partial class GameUI
    {
        static readonly string[] TabIds = { "talk", "item", "act" };
        static readonly string[] TabNames = { "会話", "アイテム", "行動" };

        bool counselMode;
        RectTransform meansTabs, meansList, logContent;
        ScrollRect logScroll;
        Image leftShade;
        Text logTitle, logNext, signalHead, signalText, turnText, turnHead;
        GameObject counselRoot, signalBox;
        int turnsLeft;
        string currentTab = "talk";

        void InitCounsel()
        {
            counselRoot = view.counselRoot;
            meansTabs = view.meansTabs;
            meansList = view.meansList;
            logContent = view.logContent;
            logScroll = view.logScroll;
            leftShade = view.leftShade;
            if (leftShade.sprite == null) leftShade.sprite = UIFactory.FadeRight;
            logTitle = view.logTitle;
            logNext = view.logNext;
            signalBox = view.signalBox;
            signalHead = view.signalHead;
            signalText = view.signalText;
            turnHead = view.turnHead;
            turnText = view.turnText;
            InitAffection();
            // 履歴の上をクリックしても会話が進むように
            var relay = logScroll.viewport.GetComponent<ClickRelay>();
            if (relay == null) relay = logScroll.viewport.gameObject.AddComponent<ClickRelay>();
            relay.onClick = () => clicked = true;
            counselMode = true; // EndCounsel で確実に閉じる
            EndCounsel();
        }

        // counselStart: 画面を切り替える。title は履歴の見出し右、signal は最初の様子、turns は働きかけの回数（0なら出さない）
        public void BeginCounsel(string targetName, string title, string signal, int turns, string targetId = null)
        {
            counselMode = true;
            counselTargetName = targetName;
            counselTargetId = targetId;
            HideDialogue();
            UIFactory.Clear(logContent);
            UIFactory.Clear(meansList);
            UIFactory.Clear(meansTabs);
            logTitle.text = !string.IsNullOrEmpty(title) ? title : locationText.text;
            locationText.gameObject.SetActive(false);
            leftShade.gameObject.SetActive(true);
            turnsLeft = Mathf.Max(0, turns);
            turnText.text = "";
            signalText.text = "";
            SetSignal(signal);
            counselRoot.SetActive(true);
            BuildTabs(null);
            ShowIdleMeans();
            RepositionCharacters();
        }

        // counselEnd: ふつうの会話画面（下に会話ウィンドウ）に戻す
        public void EndCounsel()
        {
            if (!counselMode) return;
            counselMode = false;
            counselRoot.SetActive(false);
            leftShade.gameObject.SetActive(false);
            locationText.gameObject.SetActive(true);
            activeNext = null;
            RepositionCharacters();
        }

        public void SetSignal(string text)
        {
            if (signalText == null) return;
            if (text != null) signalText.text = text;
            UpdateSignalBox();
        }

        void UpdateSignalBox()
        {
            if (turnsLeft > 0) turnText.text = $"あと {turnsLeft} 回、働きかけられる";
            bool hasSignal = !string.IsNullOrEmpty(signalText.text);
            bool hasTurns = turnText.text.Length > 0;
            signalHead.gameObject.SetActive(hasSignal);
            signalText.gameObject.SetActive(hasSignal);
            turnHead.gameObject.SetActive(hasTurns);
            turnText.gameObject.SetActive(hasTurns);
            bool hasAff = UpdateAffection();
            signalBox.SetActive(hasSignal || hasTurns || hasAff);
        }

        void RepositionCharacters()
        {
            var list = new List<KeyValuePair<string, string[]>>(charPose);
            foreach (var kv in list)
            {
                var def = findChar(kv.Key);
                if (def != null) ShowCharacter(def, kv.Value[0], kv.Value[1]);
            }
        }

        // ───────── 今日の会話（履歴） ─────────

        enum LogKind { Them, Rihito, Note }

        Text AddLog(LogKind kind, string who, string fullText)
        {
            BubbleView b;
            if (kind == LogKind.Note) b = UIPrefabs.Spawn(UIBuilder.LogNote, logContent, UIBuilder.BuildLogNote);
            else if (kind == LogKind.Rihito) b = UIPrefabs.Spawn(UIBuilder.BubbleRihito, logContent, p => UIBuilder.BuildBubble(p, true));
            else b = UIPrefabs.Spawn(UIBuilder.BubbleThem, logContent, p => UIBuilder.BuildBubble(p, false));
            if (b.speaker != null && kind == LogKind.Them) b.speaker.text = who ?? "";
            b.body.text = "";
            // 吹き出しの幅は全文で決めておき、文字送りの途中で横に伸び縮みしないようにする
            FitBubble(b, fullText);
            return b.body;
        }

        static void FitBubble(BubbleView b, string fullText)
        {
            if (b.sizer == null) return;
            b.sizer.preferredWidth = Mathf.Min(b.maxWidth, UIFactory.TextWidth(b.body, fullText) + 4) + b.padding;
        }

        IEnumerator CounselSay(string speakerName, string text)
        {
            text = text ?? "";
            LogKind kind = string.IsNullOrEmpty(speakerName) ? LogKind.Note : speakerName == "理人" ? LogKind.Rihito : LogKind.Them;
            var t = AddLog(kind, speakerName, text);

            activeNext = logNext;
            logNext.gameObject.SetActive(false);
            clicked = false;
            float shown = 0;
            while (shown < text.Length)
            {
                if (clicked)
                {
                    clicked = false;
                    break;
                }
                if (modalCount == 0) shown += Time.unscaledDeltaTime * TypeSpeed;
                t.text = text.Substring(0, Mathf.Min(text.Length, (int)shown));
                ScrollLogToEnd();
                yield return null;
            }
            t.text = text;
            ScrollLogToEnd();
            yield return null;
            ScrollLogToEnd();
            logNext.gameObject.SetActive(true);
            clicked = false;
            while (!clicked) yield return null;
            clicked = false;
            logNext.gameObject.SetActive(false);
        }

        void ScrollLogToEnd()
        {
            Canvas.ForceUpdateCanvases();
            logScroll.verticalNormalizedPosition = 0f;
        }

        // ───────── 手段（選択肢） ─────────

        void BuildTabs(Option[] options)
        {
            UIFactory.Clear(meansTabs);
            for (int i = 0; i < TabIds.Length; i++)
            {
                string id = TabIds[i];
                bool on = id == currentTab;
                bool hasAny = options != null && (CountTab(options, id) > 0 || (id == "item" && state.Inventory.Count > 0));
                var b = UIPrefabs.Spawn(UIBuilder.MeansTab, meansTabs, UIBuilder.BuildMeansTab);
                b.label.text = TabNames[i];
                b.SetLabelColor(on ? UIFactory.GoldLight : hasAny ? UIFactory.Ink : UIFactory.Dim);
                if (b.background != null) b.background.color = on ? new Color(0.79f, 0.64f, 0.36f, 0.16f) : new Color(0, 0, 0, 0);
                if (b.underline != null) b.underline.gameObject.SetActive(on);
                if (options != null)
                {
                    var opts = options;
                    b.button.onClick.AddListener(() =>
                    {
                        currentTab = id;
                        BuildTabs(opts);
                        FillMeans(opts);
                    });
                }
                else b.button.interactable = false;
            }
        }

        static string TabOf(Option o)
        {
            return string.IsNullOrEmpty(o.tab) ? "talk" : o.tab;
        }

        static int CountTab(Option[] options, string tab)
        {
            int n = 0;
            foreach (var o in options)
                if (TabOf(o) == tab) n++;
            return n;
        }

        // 選択肢を待っていないとき
        void ShowIdleMeans()
        {
            UIFactory.Clear(meansList);
            string msg = turnsLeft == 0 && turnText.text.Length > 0 ? "このコマの面談は終わった。" : "（相手の話を聞いている）";
            UIFactory.Label(meansList, msg, 21, UIFactory.Dim);
        }

        Result<int> pendingChoice;

        void FillMeans(Option[] options)
        {
            UIFactory.Clear(meansList);
            int shown = 0;
            for (int i = 0; i < options.Length; i++)
            {
                var o = options[i];
                if (TabOf(o) != currentTab) continue;
                int idx = i;
                MeansButton(o.text, string.IsNullOrEmpty(o.hint) ? TabNames[System.Array.IndexOf(TabIds, currentTab)] : o.hint, true, () => pendingChoice.value = idx);
                shown++;
            }

            if (currentTab == "item")
            {
                // 持ち物のうち、この場面で反応が書かれていない品も並べる（ロック中は理由だけ出す）
                foreach (var itemId in state.Inventory)
                {
                    bool covered = false;
                    foreach (var o in options)
                        if (TabOf(o) == "item" && o.item == itemId) covered = true;
                    if (covered) continue;
                    var def = findItem(itemId);
                    string why = !IsItemUsable(def)
                        ? (def != null && !string.IsNullOrEmpty(def.lockedText) ? def.lockedText : "今はまだ、使える雰囲気ではない。")
                        : "今は出す場面ではない。";
                    MeansButton(def != null ? def.name : itemId, why, false, null);
                    shown++;
                }
            }

            if (shown == 0)
                UIFactory.Label(meansList, "（ここで取れる手段はない）", 21, UIFactory.Dim);
        }

        void MeansButton(string label, string hint, bool enabled, System.Action onClick)
        {
            var b = UIPrefabs.Spawn(UIBuilder.MeansButton, meansList, UIBuilder.BuildMeansButton);
            b.label.text = label;
            if (b.sub != null)
            {
                b.sub.text = hint ?? "";
                // ロック理由のような長い補足は幅を広げる
                var le = b.sub.GetComponent<LayoutElement>();
                if (le != null && !enabled) le.preferredWidth = le.minWidth = 260;
            }
            if (onClick != null) b.button.onClick.AddListener(() => onClick());
            b.SetInteractable(enabled);
            // 立ち絵へドラッグ＆ドロップでも選べる（UI案「9.」）
            var drag = b.GetComponent<ChoiceDrag>();
            if (drag != null)
            {
                drag.dragLayer = dragLayer;
                drag.zone = view.dropZone;
                drag.onDropped = enabled && onClick != null ? onClick : null;
            }
            if (b.frame != null && !enabled) UIFactory.SetFrameColor(b.frame, new Color(0.93f, 0.90f, 0.85f, 0.10f));
        }

        IEnumerator CounselChoice(Option[] options, Result<int> result)
        {
            result.value = -1;
            pendingChoice = result;
            clickCatcher.SetActive(false);
            activeNext = logNext;
            logNext.gameObject.SetActive(false);

            // 最初は選択肢がいちばん多いタブ（ふつうは会話）を開く
            currentTab = "talk";
            if (CountTab(options, "talk") == 0)
                foreach (var id in TabIds)
                    if (CountTab(options, id) > 0) { currentTab = id; break; }
            BuildTabs(options);
            FillMeans(options);

            while (result.value < 0) yield return null;
            pendingChoice = null;

            var o = options[result.value];
            if (turnsLeft > 0)
            {
                turnsLeft--;
                if (turnsLeft == 0) turnText.text = "面談は終わった";
            }
            if (!string.IsNullOrEmpty(o.signal)) signalText.text = o.signal;
            UpdateSignalBox();
            PlayReaction(o);

            BuildTabs(null);
            ShowIdleMeans();
            clickCatcher.SetActive(true);
            clicked = false;

            // 選んだ手段を履歴に残す
            string line = o.log;
            if (line != "-")
            {
                if (string.IsNullOrEmpty(line)) line = o.text ?? "";
                if (line.StartsWith("「") && line.EndsWith("」"))
                    AddLog(LogKind.Rihito, "理人", "").text = Trim(line);
                else if (line.StartsWith("（") && line.EndsWith("）"))
                    AddLog(LogKind.Note, null, "").text = Trim(line);
                else
                    AddLog(LogKind.Note, null, "").text = line;
                FixLastWidth(line);
                ScrollLogToEnd();
            }
        }

        static string Trim(string s)
        {
            return s.Length >= 2 ? s.Substring(1, s.Length - 2) : s;
        }

        // AddLog は全文で幅を決めるので、あとから文字を入れた行の幅を直す
        void FixLastWidth(string fullText)
        {
            var b = logContent.GetChild(logContent.childCount - 1).GetComponent<BubbleView>();
            if (b != null) FitBubble(b, b.body.text);
        }
    }
}
