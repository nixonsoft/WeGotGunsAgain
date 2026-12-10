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

    // 画面の動き（会話・選択肢・メニューなど）。見た目は UI/ のプレハブ（なければ UIBuilder が組み立てる）。
    public partial class GameUI : MonoBehaviour
    {
        const float TypeSpeed = 45f; // 1秒あたりの文字数

        GameScreenView view;
        RectTransform canvasRt, stageLayer, charLayer, choiceLayer, menuLayer, modalLayer, cardLayer, fxLayer, dragLayer;
        Image bgImage, bgAccent;
        Text locationText, nameText, bodyText, nextMark;
        GameObject namePlate, dialogueBox, clickCatcher;
        readonly Dictionary<string, RectTransform> charViews = new Dictionary<string, RectTransform>();
        readonly Dictionary<string, string[]> charPose = new Dictionary<string, string[]>(); // id -> {pos, face}
        Text activeNext; // いま点滅させている「▼」

        bool clicked;
        int modalCount;

        GameState state;
        Func<string, CharacterDef> findChar;
        Func<string, ItemDef> findItem;

        // screen: Game シーンに置いた GameScreen（プレハブのインスタンス）。
        public void Build(GameState s, Func<string, CharacterDef> charLookup, Func<string, ItemDef> itemLookup, GameScreenView screen = null)
        {
            state = s;
            findChar = charLookup;
            findItem = itemLookup;
            UIFactory.Init();

            // ふつうは Game シーンに置いた GameScreen を使う。置き忘れたときだけプレハブから出す。
            if (screen == null) screen = FindAnyObjectByType<GameScreenView>();
            view = screen != null ? screen : UIPrefabs.Spawn(UIBuilder.GameScreen, transform, UIBuilder.BuildGameScreen);
            UIFactory.ApplyFont(view.gameObject);
            canvasRt = (RectTransform)view.transform;
            stageLayer = view.stageLayer;
            bgImage = view.background;
            bgAccent = view.floor;
            locationText = view.location;
            charLayer = view.characterLayer;
            clickCatcher = view.clickCatcher.gameObject;
            view.clickCatcher.onClick.RemoveAllListeners();
            view.clickCatcher.onClick.AddListener(() => clicked = true);
            dialogueBox = view.dialogueBox;
            bodyText = view.body;
            nextMark = view.next;
            namePlate = view.namePlate;
            nameText = view.speaker;
            choiceLayer = view.choiceLayer;
            menuLayer = view.menuLayer;
            modalLayer = view.modalLayer;
            cardLayer = view.cardLayer;
            fxLayer = view.fxLayer != null ? view.fxLayer : cardLayer;
            dragLayer = view.dragLayer != null ? view.dragLayer : cardLayer;
            InitCounsel();

            // 前回の遊びで残ったものを片づける（シーンに置いた画面を使い回すとき）
            UIFactory.Clear(charLayer);
            UIFactory.Clear(cardLayer);
            ResetStage();
        }

        void Update()
        {
            var mark = activeNext != null ? activeNext : nextMark;
            if (mark != null && mark.gameObject.activeSelf)
                mark.color = new Color(mark.color.r, mark.color.g, mark.color.b, 0.4f + 0.6f * Mathf.PingPong(Time.unscaledTime * 1.5f, 1f));
        }

        // ───────── 章扉 ─────────
        // タイトル画面は GameUI.Screens.cs

        public IEnumerator Card(string title, string sub)
        {
            HideDialogue();
            bool done = false;
            var v = UIPrefabs.Spawn(UIBuilder.ChapterCard, cardLayer, UIBuilder.BuildCard);
            UIFactory.Stretch((RectTransform)v.transform);
            if (v.title != null) v.title.text = title ?? "";
            if (v.sub != null) v.sub.text = sub ?? "";
            v.button.onClick.AddListener(() => done = true);
            while (!done) yield return null;
            Destroy(v.gameObject);
        }

        // ───────── 舞台 ─────────

        public void ResetStage()
        {
            foreach (var kv in charViews) Destroy(kv.Value.gameObject);
            charViews.Clear();
            locationText.text = "";
            bgImage.sprite = null;
            bgImage.color = new Color(0.1f, 0.1f, 0.12f);
            bgAccent.gameObject.SetActive(true);
            bgAccent.color = new Color(0.15f, 0.15f, 0.17f);
            charPose.Clear();
            EndCounsel();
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
            bgImage.sprite = null;
            bgAccent.gameObject.SetActive(true);
            bgImage.color = UIFactory.Hex(bg.color, new Color(0.1f, 0.1f, 0.12f));
            bgAccent.color = UIFactory.Hex(bg.accent, bgImage.color * 1.2f);
        }

        public void ShowCharacter(CharacterDef def, string pos, string face)
        {
            HideCharacter(def.id);
            charPose[def.id] = new[] { pos, face };
            float x = 0.5f;
            float lift = 0f;
            switch (pos)
            {
                case "left": x = 0.27f; break;
                case "right": x = 0.73f; break;
                case "high": lift = 150f; break; // 手すり越しに見上げる構図
            }
            if (counselMode)
            {
                // カウンセリング画面では、左に「手段」と会話履歴があるので右側に寄せる
                switch (pos)
                {
                    case "left": x = 0.55f; break;
                    case "right": x = 0.85f; break;
                    default: x = 0.68f; break;
                }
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
                charPose.Clear();
                return;
            }
            if (id != null && charViews.TryGetValue(id, out var rt))
            {
                Destroy(rt.gameObject);
                charViews.Remove(id);
                charPose.Remove(id);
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
            if (counselMode)
            {
                yield return CounselSay(speakerName, text);
                yield break;
            }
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
            if (counselMode)
            {
                yield return CounselChoice(options, result);
                yield break;
            }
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
                var b = UIPrefabs.Spawn(UIBuilder.ChoiceButton, list, UIBuilder.BuildChoiceButton);
                b.label.text = options[i].text;
                b.button.onClick.AddListener(() => result.value = idx);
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

            if (state.Unlocked.Contains("karte")) MenuButton(bar, "カルテ", () => StartCoroutine(Karte(null)));
            if (state.Unlocked.Contains("war")) MenuButton(bar, "戦況", () => StartCoroutine(WarReport("戦況報告", null, null, null, null)));
            if (state.Unlocked.Contains("items")) MenuButton(bar, "持ち物", () => StartCoroutine(ItemSelect(null, false, new Result<string>())));
        }

        void MenuButton(Transform parent, string text, Action onClick)
        {
            var b = UIPrefabs.Spawn(UIBuilder.MenuButton, parent, UIBuilder.BuildMenuButton);
            b.label.text = text;
            b.button.onClick.AddListener(() => onClick());
        }

        // ───────── 小窓（新聞・カルテ・SNS）共通 ─────────
        // 見た目は DocumentModal / KarteModal / SnsModal プレハブ。

        ModalView OpenModal(string path, System.Func<Transform, ModalView> build, out bool[] done)
        {
            modalCount++;
            var v = UIPrefabs.Spawn(path, modalLayer, build);
            UIFactory.Stretch((RectTransform)v.transform);
            var flag = new bool[1];
            done = flag;
            if (v.closeButton != null) v.closeButton.onClick.AddListener(() => flag[0] = true);
            return v;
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
            var v = OpenModal(UIBuilder.DocumentModal, UIBuilder.BuildDocumentModal, out var done);
            if (v.title != null) v.title.text = paperName ?? "";
            if (v.headline != null) v.headline.text = headline ?? "";
            if (v.body != null) v.body.text = lines != null ? string.Join("\n", lines) : "";
            while (!done[0]) yield return null;
            CloseModal(v.gameObject);
        }

        // 戦況報告・アイテム・進路の提案は GameUI.Screens.cs

        // ───────── カルテ ─────────

        public IEnumerator Karte(string[] studentIds)
        {
            var v = OpenModal(UIBuilder.KarteModal, UIBuilder.BuildKarteModal, out var done);

            var targets = new List<string>();
            foreach (var n in state.Karte)
                if (!targets.Contains(n.target)) targets.Add(n.target);
            if (v.emptyText != null) v.emptyText.gameObject.SetActive(targets.Count == 0);

            foreach (var id in targets)
            {
                var def = findChar(id);
                var e = UIPrefabs.Spawn(UIBuilder.KarteEntry, v.content, UIBuilder.BuildKarteEntry);
                if (e.studentName != null) e.studentName.text = def != null ? def.name : id;
                var lines = new List<string>();
                foreach (var n in state.Karte)
                    if (n.target == id) lines.Add("・" + n.text);
                if (e.notes != null) e.notes.text = string.Join("\n", lines);
            }

            while (!done[0]) yield return null;
            CloseModal(v.gameObject);
        }

        // ───────── SNS ─────────

        public IEnumerator Sns(string title, Post[] posts)
        {
            var v = OpenModal(UIBuilder.SnsModal, UIBuilder.BuildSnsModal, out var done);
            if (v.title != null && !string.IsNullOrEmpty(title)) v.title.text = title;
            if (v.emptyText != null) v.emptyText.gameObject.SetActive(posts == null || posts.Length == 0);

            if (posts != null)
                foreach (var p in posts)
                {
                    var post = p;
                    var c = UIPrefabs.Spawn(UIBuilder.SnsPost, v.content, UIBuilder.BuildSnsPost);
                    if (c.author != null) c.author.text = $"{p.author}　{p.handle}";
                    if (c.text != null) c.text.text = p.text;
                    bool hasPhoto = !string.IsNullOrEmpty(p.photo);
                    if (c.photo != null)
                    {
                        c.photo.gameObject.SetActive(hasPhoto);
                        if (hasPhoto) c.photo.color = UIFactory.Hex(p.photoColor, c.photo.color);
                    }
                    if (c.photoCaption != null) c.photoCaption.text = hasPhoto ? "［写真］" + p.photo : "";
                    bool canNote = !string.IsNullOrEmpty(p.noteText);
                    if (c.noted != null) c.noted.gameObject.SetActive(false);
                    if (c.noteButton != null)
                    {
                        c.noteButton.gameObject.SetActive(canNote);
                        var card = c;
                        c.noteButton.onClick.AddListener(() =>
                        {
                            state.AddNote(post.noteTarget, post.noteText);
                            card.noteButton.gameObject.SetActive(false);
                            if (card.noted != null)
                            {
                                card.noted.text = "（カルテに書き留めた）" + post.noteText;
                                card.noted.gameObject.SetActive(true);
                            }
                        });
                    }
                }

            while (!done[0]) yield return null;
            CloseModal(v.gameObject);
        }
    }
}
