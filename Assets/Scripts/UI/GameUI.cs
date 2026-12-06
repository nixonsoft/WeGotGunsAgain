using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using WGGA.Core;
using WGGA.Data;

namespace WGGA.UI
{
    public class Result<T>
    {
        public T value;
    }

    // 画面をすべてコードで組み立てる。シーンやプレハブの準備は不要。
    public class GameUI : MonoBehaviour
    {
        const float TypeSpeed = 45f; // 1秒あたりの文字数

        RectTransform canvasRt, stageLayer, charLayer, dialogueLayer, choiceLayer, menuLayer, modalLayer, cardLayer;
        Image bgImage, bgAccent;
        Text locationText, nameText, bodyText, nextMark;
        GameObject namePlate, dialogueBox, clickCatcher;
        readonly Dictionary<string, RectTransform> charViews = new Dictionary<string, RectTransform>();

        bool clicked;
        int modalCount;

        GameState state;
        Func<string, CharacterDef> findChar;
        Func<string, ItemDef> findItem;

        public void Build(GameState s, Func<string, CharacterDef> charLookup, Func<string, ItemDef> itemLookup)
        {
            state = s;
            findChar = charLookup;
            findItem = itemLookup;
            UIFactory.Init();

            var canvasGo = new GameObject("Canvas", typeof(RectTransform));
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();
            canvasRt = (RectTransform)canvasGo.transform;

            stageLayer = Layer("Stage");
            bgImage = UIFactory.Panel(stageLayer, "Background", new Color(0.1f, 0.1f, 0.12f), false);
            UIFactory.Stretch(bgImage.rectTransform);
            bgAccent = UIFactory.Panel(stageLayer, "Floor", new Color(0.15f, 0.15f, 0.17f), false);
            UIFactory.Place(bgAccent.rectTransform, Vector2.zero, new Vector2(1, 0.32f), Vector2.zero, Vector2.zero);
            charLayer = Layer("Characters");
            locationText = UIFactory.Label(stageLayer, "", 30, UIFactory.Ink);
            UIFactory.Place(locationText.rectTransform, new Vector2(0, 1), new Vector2(0.6f, 1), new Vector2(40, -90), new Vector2(0, -30));
            locationText.transform.SetAsLastSibling();

            // 画面のどこをクリックしても会話が進むようにする
            var catcher = UIFactory.Panel(canvasRt, "ClickCatcher", new Color(0, 0, 0, 0));
            UIFactory.Stretch(catcher.rectTransform);
            var cb = catcher.gameObject.AddComponent<Button>();
            cb.transition = Selectable.Transition.None;
            cb.onClick.AddListener(() => clicked = true);
            clickCatcher = catcher.gameObject;

            dialogueLayer = Layer("Dialogue");
            BuildDialogue();
            choiceLayer = Layer("Choices");
            menuLayer = Layer("Menu");
            modalLayer = Layer("Modals");
            cardLayer = Layer("Cards");
            RefreshMenu();
        }

        RectTransform Layer(string name)
        {
            var rt = UIFactory.Rect(name, canvasRt);
            UIFactory.Stretch(rt);
            return rt;
        }

        void BuildDialogue()
        {
            var box = UIFactory.Panel(dialogueLayer, "DialogueBox", UIFactory.PanelBg, false);
            UIFactory.Place(box.rectTransform, Vector2.zero, new Vector2(1, 0), new Vector2(60, 30), new Vector2(-60, 310));
            dialogueBox = box.gameObject;

            bodyText = UIFactory.Label(box.transform, "", 36, UIFactory.Ink);
            UIFactory.Stretch(bodyText.rectTransform, 56, 40, 56, 40);

            nextMark = UIFactory.Label(box.transform, "▼", 26, UIFactory.Dim, TextAnchor.LowerRight);
            UIFactory.Stretch(nextMark.rectTransform, 0, 16, 28, 0);

            var plate = UIFactory.Panel(dialogueLayer, "NamePlate", UIFactory.Accent, false);
            UIFactory.Place(plate.rectTransform, Vector2.zero, Vector2.zero, new Vector2(100, 290), new Vector2(420, 356));
            nameText = UIFactory.Label(plate.transform, "", 32, Color.white, TextAnchor.MiddleCenter);
            UIFactory.Stretch(nameText.rectTransform);
            namePlate = plate.gameObject;

            dialogueBox.SetActive(false);
            namePlate.SetActive(false);
        }

        void Update()
        {
            if (nextMark != null && nextMark.gameObject.activeSelf)
                nextMark.color = new Color(UIFactory.Dim.r, UIFactory.Dim.g, UIFactory.Dim.b, 0.4f + 0.6f * Mathf.PingPong(Time.unscaledTime * 1.5f, 1f));
        }

        // ───────── タイトル・章扉 ─────────

        public IEnumerator Title()
        {
            bool started = false;
            var root = UIFactory.Panel(cardLayer, "Title", new Color(0.04f, 0.04f, 0.05f));
            UIFactory.Stretch(root.rectTransform);

            var stripe = UIFactory.Panel(root.transform, "Stripe", UIFactory.Accent, false);
            UIFactory.Place(stripe.rectTransform, new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(0, 40), new Vector2(0, 46));

            // 素材の置き場所: Assets/Resources/Art/UI/title_logo.png
            var logo = UIFactory.LoadArt("Art/UI/title_logo");
            if (logo != null)
            {
                var li = UIFactory.Panel(root.transform, "Logo", Color.white, false);
                li.sprite = logo;
                li.preserveAspect = true;
                UIFactory.Place(li.rectTransform, new Vector2(0.2f, 0.5f), new Vector2(0.8f, 0.5f), new Vector2(0, 60), new Vector2(0, 400));
            }
            else
            {
                var title = UIFactory.Label(root.transform, "We Got Guns Again", 96, UIFactory.Ink, TextAnchor.LowerCenter);
                UIFactory.Place(title.rectTransform, new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(0, 60), new Vector2(0, 220));
            }
            var sub = UIFactory.Label(root.transform, "カウンセリング・シミュレーション　第1章 試作版", 32, UIFactory.Dim, TextAnchor.UpperCenter);
            UIFactory.Place(sub.rectTransform, new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(0, -20), new Vector2(0, 20));

            var buttons = UIFactory.Rect("Buttons", root.transform);
            UIFactory.Place(buttons, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(-220, 140), new Vector2(220, 360));
            UIFactory.VList(buttons.gameObject, 20, 0);
            UIFactory.Size(UIFactory.Btn(buttons, "はじめから", 36, () => started = true), 90);
            UIFactory.Size(UIFactory.Btn(buttons, "終了", 36, Quit), 90);

            while (!started) yield return null;
            Destroy(root.gameObject);
        }

        static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public IEnumerator Card(string title, string sub)
        {
            HideDialogue();
            bool done = false;
            var root = UIFactory.Panel(cardLayer, "Card", Color.black);
            UIFactory.Stretch(root.rectTransform);
            var t = UIFactory.Label(root.transform, title, 72, UIFactory.Ink, TextAnchor.MiddleCenter);
            UIFactory.Place(t.rectTransform, new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(0, -10), new Vector2(0, 120));
            var s = UIFactory.Label(root.transform, sub ?? "", 30, UIFactory.Dim, TextAnchor.UpperCenter);
            UIFactory.Place(s.rectTransform, new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(0, -80), new Vector2(0, -30));
            var hint = UIFactory.Label(root.transform, "クリックで進む", 24, UIFactory.Dim, TextAnchor.LowerCenter);
            UIFactory.Place(hint.rectTransform, Vector2.zero, new Vector2(1, 0), new Vector2(0, 40), new Vector2(0, 90));
            var b = root.gameObject.AddComponent<Button>();
            b.transition = Selectable.Transition.None;
            b.onClick.AddListener(() => done = true);
            while (!done) yield return null;
            Destroy(root.gameObject);
        }

        // ───────── 舞台 ─────────

        public void ResetStage()
        {
            foreach (var kv in charViews) Destroy(kv.Value.gameObject);
            charViews.Clear();
            locationText.text = "";
            bgImage.sprite = UIFactory.White;
            bgImage.color = new Color(0.1f, 0.1f, 0.12f);
            bgAccent.gameObject.SetActive(true);
            bgAccent.color = new Color(0.15f, 0.15f, 0.17f);
            HideDialogue();
            UIFactory.Clear(choiceLayer);
            UIFactory.Clear(modalLayer);
            modalCount = 0;
            RefreshMenu();
        }

        // 素材の置き場所: Assets/Resources/Art/Backgrounds/<背景ID>.png
        // 画像があればそれを使い、なければ仮の色で描く。
        public void SetBackground(BackgroundDef bg)
        {
            locationText.text = bg.name ?? "";
            var art = UIFactory.LoadArt("Art/Backgrounds/" + bg.id);
            if (art != null)
            {
                bgImage.sprite = art;
                bgImage.color = Color.white;
                bgImage.preserveAspect = false;
                bgAccent.gameObject.SetActive(false);
                return;
            }
            bgImage.sprite = UIFactory.White;
            bgAccent.gameObject.SetActive(true);
            bgImage.color = UIFactory.Hex(bg.color, new Color(0.1f, 0.1f, 0.12f));
            bgAccent.color = UIFactory.Hex(bg.accent, bgImage.color * 1.2f);
        }

        public void ShowCharacter(CharacterDef def, string pos, string face)
        {
            HideCharacter(def.id);
            float x = 0.5f;
            float lift = 0f;
            switch (pos)
            {
                case "left": x = 0.27f; break;
                case "right": x = 0.73f; break;
                case "high": lift = 150f; break; // 手すり越しに見上げる構図
            }

            var root = UIFactory.Rect("Char_" + def.id, charLayer);
            root.anchorMin = root.anchorMax = new Vector2(x, 0);
            root.pivot = new Vector2(0.5f, 0);
            root.sizeDelta = new Vector2(420, 760);
            root.anchoredPosition = new Vector2(0, 60 + lift);

            // 素材の置き場所: Assets/Resources/Art/Characters/<キャラID>.png
            // 表情差分は <キャラID>_<face>.png（例: mashiro_smile.png）。
            var art = !string.IsNullOrEmpty(face) ? UIFactory.LoadArt($"Art/Characters/{def.id}_{face}") : null;
            if (art == null) art = UIFactory.LoadArt("Art/Characters/" + def.id);
            if (art != null)
            {
                float h = 940f; // 腰から上の立ち絵を想定（キャンバスの高さ＝画面の約9割）
                root.sizeDelta = new Vector2(h * art.rect.width / art.rect.height, h);
                root.anchoredPosition = new Vector2(0, lift * 0.6f);
                var img = UIFactory.Panel(root, "Art", Color.white, false);
                img.sprite = art;
                img.preserveAspect = true;
                UIFactory.Stretch(img.rectTransform);
                charViews[def.id] = root;
                return;
            }

            var body = UIFactory.Hex(def.bodyColor, new Color(0.2f, 0.22f, 0.28f));
            var hair = UIFactory.Hex(def.hairColor, new Color(0.08f, 0.08f, 0.09f));
            var skin = UIFactory.Hex(def.skinColor, new Color(0.93f, 0.84f, 0.76f));

            if (def.longHair) Part(root, UIFactory.White, hair, new Vector2(0, 540), new Vector2(250, 360));
            Part(root, UIFactory.White, body, new Vector2(0, 230), new Vector2(300, 460));
            Part(root, UIFactory.White, new Color(body.r * 0.8f, body.g * 0.8f, body.b * 0.8f, 1f), new Vector2(0, 440), new Vector2(110, 40)); // 襟
            Part(root, UIFactory.Circle, hair, new Vector2(0, 618), new Vector2(232, 232));
            Part(root, UIFactory.Circle, skin, new Vector2(0, 588), new Vector2(196, 196));
            Part(root, UIFactory.White, hair, new Vector2(0, 676), new Vector2(200, 54)); // 前髪

            var tag = UIFactory.Label(root, def.name, 26, new Color(1, 1, 1, 0.55f), TextAnchor.MiddleCenter);
            tag.rectTransform.anchorMin = tag.rectTransform.anchorMax = new Vector2(0.5f, 0);
            tag.rectTransform.sizeDelta = new Vector2(300, 40);
            tag.rectTransform.anchoredPosition = new Vector2(0, 300);

            charViews[def.id] = root;
        }

        static void Part(RectTransform parent, Sprite sprite, Color color, Vector2 center, Vector2 size)
        {
            var img = UIFactory.Panel(parent, "Part", color, false);
            img.sprite = sprite;
            var rt = img.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0);
            rt.sizeDelta = size;
            rt.anchoredPosition = center;
        }

        public void HideCharacter(string id)
        {
            if (id == "all")
            {
                foreach (var kv in charViews) Destroy(kv.Value.gameObject);
                charViews.Clear();
                return;
            }
            if (id != null && charViews.TryGetValue(id, out var rt))
            {
                Destroy(rt.gameObject);
                charViews.Remove(id);
            }
        }

        // ───────── 会話 ─────────

        public void HideDialogue()
        {
            if (dialogueBox == null) return;
            dialogueBox.SetActive(false);
            namePlate.SetActive(false);
        }

        public IEnumerator Say(string speakerName, string text)
        {
            dialogueBox.SetActive(true);
            bool hasName = !string.IsNullOrEmpty(speakerName);
            namePlate.SetActive(hasName);
            nameText.text = hasName ? speakerName : "";
            bodyText.color = hasName ? UIFactory.Ink : new Color(0.80f, 0.82f, 0.86f);
            text = text ?? "";

            nextMark.gameObject.SetActive(false);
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
                bodyText.text = text.Substring(0, Mathf.Min(text.Length, (int)shown));
                yield return null;
            }
            bodyText.text = text;
            nextMark.gameObject.SetActive(true);
            clicked = false;
            while (!clicked) yield return null;
            clicked = false;
            nextMark.gameObject.SetActive(false);
        }

        public IEnumerator Choice(Option[] options, Result<int> result)
        {
            result.value = -1;
            nextMark.gameObject.SetActive(false);
            clickCatcher.SetActive(false);

            var list = UIFactory.Rect("ChoiceList", choiceLayer);
            UIFactory.Place(list, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-520, -120), new Vector2(520, 380));
            var v = UIFactory.VList(list.gameObject, 18, 0);
            v.childAlignment = TextAnchor.MiddleCenter;
            for (int i = 0; i < options.Length; i++)
            {
                int idx = i;
                var b = UIFactory.Btn(list, options[i].text, 34, () => result.value = idx, new Color(0.10f, 0.11f, 0.13f, 0.95f));
                UIFactory.Size(b, 86);
            }

            while (result.value < 0) yield return null;
            Destroy(list.gameObject);
            clickCatcher.SetActive(true);
            clicked = false;
        }

        // ───────── メニュー（カルテ・戦況・持ち物） ─────────

        public void RefreshMenu()
        {
            UIFactory.Clear(menuLayer);
            if (state == null) return;
            var bar = UIFactory.Rect("MenuBar", menuLayer);
            UIFactory.Place(bar, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-640, -100), new Vector2(-30, -30));
            var h = bar.gameObject.AddComponent<HorizontalLayoutGroup>();
            h.spacing = 12;
            h.childAlignment = TextAnchor.MiddleRight;
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = false;
            h.childForceExpandHeight = true;

            if (state.Unlocked.Contains("karte"))
                UIFactory.Size(UIFactory.Btn(bar, "カルテ", 28, () => StartCoroutine(Karte(null))), -1, -1, 190);
            if (state.Unlocked.Contains("war"))
                UIFactory.Size(UIFactory.Btn(bar, "戦況", 28, () => StartCoroutine(WarReport("戦況報告", null))), -1, -1, 190);
            if (state.Unlocked.Contains("items"))
                UIFactory.Size(UIFactory.Btn(bar, "持ち物", 28, () => StartCoroutine(ItemSelect(null, false, new Result<string>()))), -1, -1, 190);
        }

        // ───────── モーダル共通 ─────────

        RectTransform OpenModal(string title, Vector2 size, Color panelColor, Color titleColor, out RectTransform body, out GameObject root)
        {
            modalCount++;
            var dim = UIFactory.Panel(modalLayer, "Modal", new Color(0, 0, 0, 0.6f));
            UIFactory.Stretch(dim.rectTransform);
            root = dim.gameObject;

            var panel = UIFactory.Panel(dim.transform, "Panel", panelColor);
            var prt = panel.rectTransform;
            prt.anchorMin = prt.anchorMax = new Vector2(0.5f, 0.5f);
            prt.sizeDelta = size;

            var t = UIFactory.Label(panel.transform, title, 40, titleColor, TextAnchor.MiddleLeft);
            UIFactory.Place(t.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(40, -90), new Vector2(-40, -20));

            body = UIFactory.Rect("Body", panel.transform);
            UIFactory.Stretch(body, 30, 120, 30, 100);
            return prt;
        }

        Button FooterButton(RectTransform panel, string text, Action onClick)
        {
            var b = UIFactory.Btn(panel, text, 30, onClick, UIFactory.Accent, Color.white);
            UIFactory.Place((RectTransform)b.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(-180, 24), new Vector2(180, 96));
            return b;
        }

        void CloseModal(GameObject root)
        {
            modalCount = Mathf.Max(0, modalCount - 1);
            Destroy(root);
            clicked = false;
        }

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

        // ───────── アイテム ─────────

        public IEnumerator ItemSelect(string prompt, bool selectable, Result<string> result)
        {
            result.value = null;
            bool done = false;
            var panel = OpenModal(selectable ? "アイテムを使う" : "持ち物", new Vector2(1240, 900), UIFactory.PanelBg, UIFactory.Ink, out var body, out var root);
            var content = UIFactory.ScrollList(body, 14, 10);
            if (!string.IsNullOrEmpty(prompt))
                UIFactory.Label(content, prompt, 30, UIFactory.Dim);

            if (state.Inventory.Count == 0)
                UIFactory.Label(content, "何も持っていない。", 30, UIFactory.Dim);

            foreach (var itemId in state.Inventory)
            {
                var def = findItem(itemId);
                var row = UIFactory.Panel(content, "Item", new Color(0.13f, 0.14f, 0.17f), false);
                UIFactory.VList(row.gameObject, 6, 20);
                UIFactory.Label(row.transform, def != null ? $"{def.name}　〔{def.kind}〕" : itemId, 32, UIFactory.Ink);
                if (def != null && !string.IsNullOrEmpty(def.desc))
                    UIFactory.Label(row.transform, def.desc, 26, UIFactory.Dim);
                bool usable = IsItemUsable(def);
                if (!usable)
                {
                    // 信頼が育つまでは使えない。数値は出さず、言葉だけで知らせる。
                    string why = def != null && !string.IsNullOrEmpty(def.lockedText) ? def.lockedText : "今はまだ、使える雰囲気ではない。";
                    UIFactory.Label(row.transform, "（" + why + "）", 26, new Color(0.75f, 0.55f, 0.35f));
                }
                else if (selectable)
                {
                    string captured = itemId;
                    UIFactory.Size(UIFactory.Btn(row.transform, "これを使う", 28, () => { result.value = captured; done = true; }, UIFactory.Accent, Color.white), 64);
                }
            }

            FooterButton(panel, selectable ? "使わない" : "閉じる", () => done = true);
            while (!done) yield return null;
            CloseModal(root);
        }

        public bool IsItemUsable(ItemDef def)
        {
            if (def == null || string.IsNullOrEmpty(def.unlockVar)) return true;
            return state.Get(def.unlockVar) >= Mathf.Max(1, def.unlockValue);
        }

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
