using System;
using UnityEngine;
using UnityEngine.UI;

namespace WGGA.UI
{
    // 画面とパーツの「最初の形」を組み立てる。
    //   ・エディタのメニュー「WGGA > UIプレハブとシーンを作る」は、これでプレハブを作って保存する。
    //   ・ゲームは Assets/Resources/UI/ のプレハブを使う（エディタで直した見た目が出る）。
    //     ここを直してもプレハブは変わらない。見た目の調整はプレハブ側で行う。
    //   ・プレハブを消してしまったときだけ、ゲーム中にこれで組み立てる（予備）。
    // 寸法は 1920×1080 基準（UI案 1280×720 の1.5倍）。
    public static class UIBuilder
    {
        // Resources/UI/ 以下のパス
        public const string GameScreen = "Screens/GameScreen";
        public const string TitleScreen = "Screens/TitleScreen";
        public const string WarReportScreen = "Popups/WarReportScreen";
        public const string CourseScreen = "Popups/CourseScreen";
        public const string ItemScreen = "Popups/ItemScreen";
        public const string ChapterCard = "Popups/ChapterCard";
        public const string EndingScreen = "Screens/EndingScreen";
        public const string DocumentModal = "Popups/DocumentModal";
        public const string KarteModal = "Popups/KarteModal";
        public const string SnsModal = "Popups/SnsModal";
        public const string SnsPost = "Parts/SnsPost";
        public const string KarteEntry = "Parts/KarteEntry";
        public const string ReactionFx = "Parts/ReactionFx";
        public const string ChoiceButton = "Parts/ChoiceButton";
        public const string MeansButton = "Parts/MeansButton";
        public const string MeansTab = "Parts/MeansTab";
        public const string MenuButton = "Parts/MenuButton";
        public const string BubbleThem = "Parts/BubbleThem";
        public const string BubbleRihito = "Parts/BubbleRihito";
        public const string LogNote = "Parts/LogNote";
        public const string CourseCard = "Parts/CourseCard";
        public const string ItemSlot = "Parts/ItemSlot";
        public const string ItemTab = "Parts/ItemTab";

        // プレハブ名 → 組み立て方。エディタのメニューもこの表を使う。
        public static readonly (string path, Func<Transform, Component> build)[] All =
        {
            (GameScreen, p => BuildGameScreen(p)),
            (TitleScreen, p => BuildTitle(p)),
            (WarReportScreen, p => BuildWarReport(p)),
            (CourseScreen, p => BuildCourse(p)),
            (ItemScreen, p => BuildItemScreen(p)),
            (ChapterCard, p => BuildCard(p)),
            (EndingScreen, p => BuildEnding(p)),
            (DocumentModal, p => BuildDocumentModal(p)),
            (KarteModal, p => BuildKarteModal(p)),
            (SnsModal, p => BuildSnsModal(p)),
            (ChoiceButton, p => BuildChoiceButton(p)),
            (MeansButton, p => BuildMeansButton(p)),
            (MeansTab, p => BuildMeansTab(p)),
            (MenuButton, p => BuildMenuButton(p)),
            (BubbleThem, p => BuildBubble(p, false)),
            (BubbleRihito, p => BuildBubble(p, true)),
            (LogNote, p => BuildLogNote(p)),
            (CourseCard, p => BuildCourseCard(p)),
            (ItemSlot, p => BuildItemSlot(p)),
            (ItemTab, p => BuildItemTab(p)),
            (SnsPost, p => BuildSnsPost(p)),
            (KarteEntry, p => BuildKarteEntry(p)),
            (ReactionFx, p => BuildReactionFx(p)),
        };

        static RectTransform Root(string name, Transform parent)
        {
            var rt = UIFactory.Rect(name, parent);
            UIFactory.Stretch(rt);
            return rt;
        }

        static RectTransform Layer(string name, RectTransform parent)
        {
            var rt = UIFactory.Rect(name, parent);
            UIFactory.Stretch(rt);
            return rt;
        }

        static Text Bold(Text t)
        {
            t.fontStyle = FontStyle.Bold;
            return t;
        }

        // ───────── ゲーム画面の土台 ─────────

        public static GameScreenView BuildGameScreen(Transform parent)
        {
            var go = new GameObject("GameScreen", typeof(RectTransform));
            if (parent != null) go.transform.SetParent(parent, false);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            var root = (RectTransform)go.transform;
            var v = go.AddComponent<GameScreenView>();

            // 舞台
            v.stageLayer = Layer("Stage", root);
            v.background = UIFactory.Panel(v.stageLayer, "Background", new Color(0.1f, 0.1f, 0.12f), false);
            UIFactory.Stretch(v.background.rectTransform);
            v.floor = UIFactory.Panel(v.stageLayer, "Floor", new Color(0.15f, 0.15f, 0.17f), false);
            UIFactory.Place(v.floor.rectTransform, Vector2.zero, new Vector2(1, 0.32f), Vector2.zero, Vector2.zero);
            v.leftShade = UIFactory.Panel(v.stageLayer, "LeftShade", new Color(0, 0, 0, 0.6f), false);
            UIFactory.Place(v.leftShade.rectTransform, Vector2.zero, new Vector2(0, 1), Vector2.zero, new Vector2(960, 0));
            v.leftShade.gameObject.SetActive(false);
            v.location = UIFactory.Label(v.stageLayer, "", 30, UIFactory.Ink);
            v.location.name = "Location";
            UIFactory.Place(v.location.rectTransform, new Vector2(0, 1), new Vector2(0.6f, 1), new Vector2(40, -90), new Vector2(0, -30));
            v.characterLayer = Layer("Characters", root);

            var catcher = UIFactory.Panel(root, "ClickCatcher", new Color(0, 0, 0, 0));
            UIFactory.Stretch(catcher.rectTransform);
            v.clickCatcher = catcher.gameObject.AddComponent<Button>();
            v.clickCatcher.transition = Selectable.Transition.None;

            BuildCounselLayer(v, Layer("Counsel", root));
            BuildDialogueLayer(v, Layer("Dialogue", root));
            v.choiceLayer = Layer("Choices", root);
            v.menuLayer = Layer("Menu", root);
            v.fxLayer = Layer("Fx", root);
            v.modalLayer = Layer("Modals", root);
            v.cardLayer = Layer("Cards", root);
            v.dragLayer = Layer("Drag", root);
            return v;
        }

        // タイトル・エンディングのシーンに置く Canvas（GameScreen は自前の Canvas を持つ）
        public static RectTransform BuildCanvas(string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            return (RectTransform)go.transform;
        }

        static void BuildDialogueLayer(GameScreenView v, RectTransform layer)
        {
            var box = UIFactory.Panel(layer, "DialogueBox", UIFactory.PanelBg, false);
            UIFactory.Place(box.rectTransform, Vector2.zero, new Vector2(1, 0), new Vector2(60, 30), new Vector2(-60, 310));
            UIFactory.Border(box.transform, UIFactory.Line);
            v.dialogueBox = box.gameObject;
            v.body = UIFactory.Label(box.transform, "", 36, UIFactory.Ink);
            v.body.name = "Body";
            UIFactory.Stretch(v.body.rectTransform, 56, 40, 56, 40);
            v.next = UIFactory.Label(box.transform, "▼", 26, UIFactory.GoldLight, TextAnchor.LowerRight);
            v.next.name = "Next";
            UIFactory.Stretch(v.next.rectTransform, 0, 16, 28, 0);

            var plate = UIFactory.Panel(layer, "NamePlate", UIFactory.Gold, false);
            UIFactory.Place(plate.rectTransform, Vector2.zero, Vector2.zero, new Vector2(100, 290), new Vector2(420, 356));
            v.speaker = Bold(UIFactory.Label(plate.transform, "", 32, UIFactory.OnGold, TextAnchor.MiddleCenter));
            v.speaker.name = "Speaker";
            UIFactory.Stretch(v.speaker.rectTransform);
            v.namePlate = plate.gameObject;
            v.dialogueBox.SetActive(false);
            v.namePlate.SetActive(false);
        }

        // カウンセリング画面（UI案「8. 新レイアウト」）
        static void BuildCounselLayer(GameScreenView v, RectTransform layer)
        {
            const float colLeft = 24f, colWidth = 660f, meansHeight = 372f;
            v.counselRoot = layer.gameObject;

            // 手段を落とす場所（立ち絵のあたり）。パネルより後ろに置く
            var zoneRt = UIFactory.Rect("DropZone", layer);
            UIFactory.Place(zoneRt, new Vector2(0.4f, 0), Vector2.one, new Vector2(0, 24), new Vector2(-24, -24));
            var zone = zoneRt.gameObject.AddComponent<ChoiceDropZone>();
            zone.area = zoneRt.gameObject.AddComponent<Image>();
            zone.area.color = new Color(0, 0, 0, 0);
            zone.area.raycastTarget = false;
            zone.highlight = UIFactory.Panel(zoneRt, "Highlight", new Color(0.89f, 0.76f, 0.50f, 0.08f), false);
            UIFactory.Stretch(zone.highlight.rectTransform);
            UIFactory.Border(zone.highlight.transform, new Color(0.89f, 0.76f, 0.50f, 0.6f), 2f);
            zone.hint = UIFactory.Label(zone.highlight.transform, "ここで手を離す", 24, UIFactory.GoldLight, TextAnchor.LowerCenter);
            UIFactory.Stretch(zone.hint.rectTransform, 0, 30, 0, 0);
            zone.highlight.gameObject.SetActive(false);
            v.dropZone = zone;

            var col = UIFactory.Rect("LeftColumn", layer);
            UIFactory.Place(col, Vector2.zero, new Vector2(0, 1), new Vector2(colLeft, 24), new Vector2(colLeft + colWidth, -24));

            // 手段
            var means = UIFactory.Panel(col, "Means", UIFactory.Glass, false);
            UIFactory.Place(means.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -meansHeight), Vector2.zero);
            UIFactory.Border(means.transform, UIFactory.Line);
            v.meansTabs = UIFactory.Rect("Tabs", means.transform);
            UIFactory.Place(v.meansTabs, new Vector2(0, 1), new Vector2(1, 1), new Vector2(1.5f, -69), new Vector2(-1.5f, -1.5f));
            UIFactory.HList(v.meansTabs.gameObject, 0, 0);
            var tabLine = UIFactory.Panel(means.transform, "TabLine", new Color(1, 1, 1, 0.15f), false);
            UIFactory.Place(tabLine.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -70.5f), new Vector2(0, -69));
            var listHolder = UIFactory.Rect("List", means.transform);
            UIFactory.Stretch(listHolder, 6, 6, 6, 72);
            v.meansList = UIFactory.ScrollList(listHolder, 12, 14);

            // 今日の会話
            var log = UIFactory.Panel(col, "Log", UIFactory.Glass, false);
            UIFactory.Stretch(log.rectTransform, 0, 0, 0, meansHeight + 18);
            UIFactory.Border(log.transform, UIFactory.Line);
            var head = UIFactory.Rect("Head", log.transform);
            UIFactory.Place(head, new Vector2(0, 1), new Vector2(1, 1), new Vector2(21, -57), new Vector2(-21, 0));
            var headLeft = UIFactory.Label(head, "今日の会話", 19, UIFactory.GoldLight, TextAnchor.MiddleLeft);
            UIFactory.Stretch(headLeft.rectTransform);
            v.logTitle = UIFactory.Label(head, "", 18, UIFactory.Sub, TextAnchor.MiddleRight);
            v.logTitle.name = "Title";
            UIFactory.Stretch(v.logTitle.rectTransform);
            var headLine = UIFactory.Panel(log.transform, "HeadLine", new Color(1, 1, 1, 0.15f), false);
            UIFactory.Place(headLine.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -58.5f), new Vector2(0, -57));
            var logHolder = UIFactory.Rect("History", log.transform);
            UIFactory.Stretch(logHolder, 2, 34, 2, 60);
            v.logContent = UIFactory.ScrollList(logHolder, 15, 18);
            v.logScroll = logHolder.GetComponentInChildren<ScrollRect>();
            v.logScroll.viewport.gameObject.AddComponent<ClickRelay>();
            v.logNext = UIFactory.Label(log.transform, "▼", 22, UIFactory.GoldLight, TextAnchor.LowerRight);
            v.logNext.name = "Next";
            UIFactory.Stretch(v.logNext.rectTransform, 0, 8, 18, 0);
            v.logNext.gameObject.SetActive(false);

            // いまの様子（右上。メニューボタンの下）
            var sig = UIFactory.Panel(layer, "Signal", UIFactory.Glass, false);
            var srt = sig.rectTransform;
            srt.anchorMin = srt.anchorMax = srt.pivot = new Vector2(1, 1);
            srt.anchoredPosition = new Vector2(-30, -120);
            srt.sizeDelta = new Vector2(360, 0);
            UIFactory.Border(sig.transform, UIFactory.Line);
            UIFactory.VList(sig.gameObject, 10, 22);
            sig.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            v.signalHead = UIFactory.Label(sig.transform, "いまの様子", 17, UIFactory.GoldLight);
            v.signalText = UIFactory.Label(sig.transform, "", 23, UIFactory.Ink);
            v.signalText.name = "Signal";
            v.turnHead = UIFactory.Label(sig.transform, "このコマ", 17, UIFactory.GoldLight);
            v.turnText = UIFactory.Label(sig.transform, "", 19, UIFactory.Sub);
            v.turnText.name = "Turns";
            v.affectionText = UIFactory.Label(sig.transform, "", 19, UIFactory.Rgb(0x8F, 0xB0, 0xD4));
            v.affectionText.name = "Affection";
            v.signalBox = sig.gameObject;

            layer.gameObject.SetActive(false);
        }

        // ───────── パーツ ─────────

        static ButtonView MakeButton(Transform parent, string name, Color bg, int size, Color fg, TextAnchor anchor)
        {
            var img = UIFactory.Panel(parent, name, bg);
            var btn = img.gameObject.AddComponent<Button>();
            var colors = btn.colors;
            colors.highlightedColor = new Color(1.25f, 1.25f, 1.25f, 1f);
            colors.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
            colors.disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f);
            btn.colors = colors;
            var v = img.gameObject.AddComponent<ButtonView>();
            v.button = btn;
            v.background = img;
            v.label = UIFactory.Label(img.transform, "", size, fg, anchor);
            v.label.name = "Label";
            v.labelColor = fg;
            return v;
        }

        // ふつうの会話画面の選択肢（画面中央に縦に並ぶ）
        public static ButtonView BuildChoiceButton(Transform parent)
        {
            var v = MakeButton(parent, "ChoiceButton", new Color(0.05f, 0.06f, 0.09f, 0.92f), 34, UIFactory.Ink, TextAnchor.MiddleCenter);
            UIFactory.Stretch(v.label.rectTransform, 24, 6, 24, 6);
            v.frame = UIFactory.Border(v.transform, new Color(0.79f, 0.64f, 0.36f, 0.55f));
            UIFactory.Size(v, 86);
            return v;
        }

        // 手段パネルの選択肢（左に本文、右に小さな補足）
        public static ButtonView BuildMeansButton(Transform parent)
        {
            var v = MakeButton(parent, "MeansButton", new Color(1, 1, 1, 0.04f), 22, UIFactory.Ink, TextAnchor.MiddleLeft);
            v.frame = UIFactory.Border(v.transform, new Color(0.93f, 0.90f, 0.85f, 0.22f));
            var h = UIFactory.HList(v.gameObject, 14, 0, false);
            h.padding = new RectOffset(20, 20, 12, 12);
            h.childAlignment = TextAnchor.MiddleLeft;
            var mle = UIFactory.Size(v.label, -1, -1, 1);
            mle.flexibleWidth = 1;
            v.sub = UIFactory.Label(v.transform, "", 16, UIFactory.Dim, TextAnchor.MiddleRight);
            v.sub.name = "Sub";
            var sle = UIFactory.Size(v.sub, -1, -1, 110);
            sle.minWidth = 110;
            UIFactory.Size(v, 72);
            // 立ち絵へドラッグして選べる
            v.gameObject.AddComponent<ChoiceDrag>().view = v;
            return v;
        }

        // 手段パネルのタブ（会話・アイテム・行動）
        public static ButtonView BuildMeansTab(Transform parent)
        {
            var v = MakeButton(parent, "MeansTab", new Color(0, 0, 0, 0), 25, UIFactory.Ink, TextAnchor.MiddleCenter);
            Bold(v.label);
            UIFactory.Stretch(v.label.rectTransform);
            v.underline = UIFactory.Panel(v.transform, "Underline", UIFactory.Gold, false);
            UIFactory.Place(v.underline.rectTransform, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 3));
            v.underline.gameObject.SetActive(false);
            return v;
        }

        // 右上のメニュー（カルテ・戦況・持ち物）
        public static ButtonView BuildMenuButton(Transform parent)
        {
            var v = MakeButton(parent, "MenuButton", UIFactory.Glass, 28, UIFactory.Ink, TextAnchor.MiddleCenter);
            UIFactory.Stretch(v.label.rectTransform, 12, 4, 12, 4);
            v.frame = UIFactory.Border(v.transform, UIFactory.Line);
            UIFactory.Size(v, -1, -1, 190);
            return v;
        }

        // 会話履歴の吹き出し（四角。理人は右、ほかは左）
        public static BubbleView BuildBubble(Transform parent, bool rihito)
        {
            var row = UIFactory.Rect(rihito ? "BubbleRihito" : "BubbleThem", parent);
            var list = UIFactory.VList(row.gameObject, 4, 0);
            list.childForceExpandWidth = false;
            list.childAlignment = rihito ? TextAnchor.UpperRight : TextAnchor.UpperLeft;
            var v = row.gameObject.AddComponent<BubbleView>();

            v.speaker = UIFactory.Label(row, rihito ? "理人" : "", 17, rihito ? UIFactory.GoldLight : UIFactory.Sub, rihito ? TextAnchor.UpperRight : TextAnchor.UpperLeft);
            v.speaker.name = "Speaker";
            UIFactory.Size(v.speaker, -1, -1, 200);

            var bubble = UIFactory.Panel(row, "Bubble", new Color(0, 0, 0, 0.6f), false);
            UIFactory.Border(bubble.transform, rihito ? new Color(0.79f, 0.64f, 0.36f, 0.6f) : new Color(0.93f, 0.90f, 0.85f, 0.28f));
            var bv = UIFactory.VList(bubble.gameObject, 0, 0);
            bv.padding = new RectOffset(18, 18, 12, 12);
            v.body = UIFactory.Label(bubble.transform, "", 21, UIFactory.Ink);
            v.body.name = "Body";
            v.body.lineSpacing = 1.25f;
            v.sizer = UIFactory.Size(bubble, -1, -1, 120);
            v.maxWidth = 495f;
            v.padding = 36f;
            return v;
        }

        // 会話履歴の地の文（中央・斜体）
        public static BubbleView BuildLogNote(Transform parent)
        {
            var row = UIFactory.Rect("LogNote", parent);
            var list = UIFactory.VList(row.gameObject, 0, 0);
            list.childForceExpandWidth = false;
            list.childAlignment = TextAnchor.UpperCenter;
            var v = row.gameObject.AddComponent<BubbleView>();
            v.body = UIFactory.Label(row, "", 18, UIFactory.Dim, TextAnchor.UpperCenter);
            v.body.name = "Body";
            v.body.fontStyle = FontStyle.Italic;
            v.sizer = UIFactory.Size(v.body, -1, -1, 120);
            v.maxWidth = 540f;
            v.padding = 4f;
            return v;
        }

        public static CourseCardView BuildCourseCard(Transform parent)
        {
            var img = UIFactory.Panel(parent, "CourseCard", new Color(1, 1, 1, 0.04f));
            var v = img.gameObject.AddComponent<CourseCardView>();
            v.background = img;
            v.button = img.gameObject.AddComponent<Button>();
            v.button.transition = Selectable.Transition.None;
            v.frame = UIFactory.Border(img.transform, new Color(0.93f, 0.90f, 0.85f, 0.2f));
            var list = UIFactory.VList(img.gameObject, 8, 0);
            list.padding = new RectOffset(24, 24, 20, 16);
            v.title = Bold(UIFactory.Label(img.transform, "", 28, UIFactory.Ink));
            v.title.name = "Title";
            v.desc = UIFactory.Label(img.transform, "", 18, UIFactory.Sub);
            v.desc.name = "Desc";
            return v;
        }

        public static ItemSlotView BuildItemSlot(Transform parent)
        {
            var img = UIFactory.Panel(parent, "ItemSlot", new Color(12 / 255f, 16 / 255f, 25 / 255f, 0.85f));
            var v = img.gameObject.AddComponent<ItemSlotView>();
            v.background = img;
            v.button = img.gameObject.AddComponent<Button>();
            v.button.transition = Selectable.Transition.None;
            v.group = img.gameObject.AddComponent<CanvasGroup>();
            UIFactory.Border(img.transform, new Color(0.93f, 0.90f, 0.85f, 0.2f));

            v.glyphFrame = UIFactory.Panel(img.transform, "Glyph", new Color(0, 0, 0, 0), false);
            UIFactory.Place(v.glyphFrame.rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(21, -87), new Vector2(87, -21));
            UIFactory.Border(v.glyphFrame.transform, UIFactory.Gold);
            v.glyph = Bold(UIFactory.Label(v.glyphFrame.transform, "", 30, UIFactory.Gold, TextAnchor.MiddleCenter));
            UIFactory.Stretch(v.glyph.rectTransform);
            v.itemName = UIFactory.Label(img.transform, "", 24, UIFactory.Ink);
            v.itemName.name = "Name";
            UIFactory.Place(v.itemName.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(21, -140), new Vector2(-21, -102));
            v.kind = UIFactory.Label(img.transform, "", 18, UIFactory.Sub);
            v.kind.name = "Kind";
            UIFactory.Place(v.kind.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(21, -176), new Vector2(-21, -146));
            return v;
        }

        public static ButtonView BuildItemTab(Transform parent)
        {
            var v = MakeButton(parent, "ItemTab", new Color(12 / 255f, 16 / 255f, 25 / 255f, 0.85f), 21, UIFactory.Ink, TextAnchor.MiddleCenter);
            UIFactory.Stretch(v.label.rectTransform, 12, 2, 12, 2);
            v.frame = UIFactory.Border(v.transform, new Color(0.79f, 0.64f, 0.36f, 0.5f));
            UIFactory.Size(v, 54, 54, 140);
            return v;
        }

        // ───────── タイトル（UI案「5. タイトル画面」） ─────────

        public static TitleView BuildTitle(Transform parent)
        {
            var root = Root("TitleScreen", parent);
            var bgFill = root.gameObject.AddComponent<Image>();
            bgFill.color = UIFactory.Rgb(0x0C, 0x10, 0x18);
            var v = root.gameObject.AddComponent<TitleView>();

            v.background = UIFactory.Panel(root, "Background", new Color(0.55f, 0.55f, 0.58f), false);
            UIFactory.Place(v.background.rectTransform, Vector2.zero, Vector2.one, new Vector2(270, 0), new Vector2(270, 0));
            v.background.preserveAspect = false;
            var shade = UIFactory.Panel(root, "Shade", UIFactory.Rgb(0x0C, 0x10, 0x18), false);
            UIFactory.Place(shade.rectTransform, Vector2.zero, new Vector2(0, 1), Vector2.zero, new Vector2(1350, 0));
            v.shade = shade;
            var shade2 = UIFactory.Panel(root, "ShadeLeft", UIFactory.Rgb(0x0C, 0x10, 0x18), false);
            UIFactory.Place(shade2.rectTransform, Vector2.zero, new Vector2(0, 1), Vector2.zero, new Vector2(300, 0));

            var head = UIFactory.Rect("Head", root);
            UIFactory.Place(head, new Vector2(0, 1), new Vector2(0, 1), new Vector2(132, -560), new Vector2(1100, -144));
            var kicker = UIFactory.Label(head, "内戦下・政府軍事高等学校", 20, UIFactory.Gold);
            UIFactory.Place(kicker.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -30), Vector2.zero);
            v.titleText = Bold(UIFactory.Label(head, "WE GOT\nGUNS AGAIN", 114, UIFactory.Ink));
            v.titleText.name = "Title";
            v.titleText.lineSpacing = 0.95f;
            UIFactory.Place(v.titleText.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -320), new Vector2(0, -54));
            var bar = UIFactory.Panel(head, "Bar", UIFactory.Gold, false);
            UIFactory.Place(bar.rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, -352), new Vector2(96, -349));
            v.logo = UIFactory.Panel(head, "Logo", Color.white, false);
            v.logo.preserveAspect = true;
            UIFactory.Place(v.logo.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -330), new Vector2(0, -40));
            v.logo.gameObject.SetActive(false);

            var nav = UIFactory.Rect("Menu", root);
            UIFactory.Place(nav, Vector2.zero, Vector2.zero, new Vector2(132, 110), new Vector2(560, 470));
            var list = UIFactory.VList(nav.gameObject, 6, 0);
            list.childAlignment = TextAnchor.LowerLeft;
            v.startButton = TitleItem(nav, "はじめから", true);
            v.continueButton = TitleItem(nav, "つづきから", false);
            v.recordButton = TitleItem(nav, "記録", false);
            v.settingsButton = TitleItem(nav, "設定", false);
            v.quitButton = TitleItem(nav, "終了", false);

            var ver = UIFactory.Label(root, "カウンセリング・シミュレーション　試作版", 18, UIFactory.Sub, TextAnchor.LowerRight);
            UIFactory.Place(ver.rectTransform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-900, 44), new Vector2(-60, 90));
            return v;
        }

        static Button TitleItem(Transform parent, string text, bool first)
        {
            var v = MakeButton(parent, "Item_" + text, new Color(0, 0, 0, 0), 33, UIFactory.Ink, TextAnchor.MiddleLeft);
            v.button.transition = Selectable.Transition.None;
            Bold(v.label);
            UIFactory.Stretch(v.label.rectTransform, 48, 0, 0, 0);
            var mark = UIFactory.Panel(v.transform, "Mark", first ? UIFactory.Gold : new Color(0.93f, 0.90f, 0.85f, 0.3f), false);
            UIFactory.Place(mark.rectTransform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, -1), new Vector2(27, 1));
            v.label.text = text;
            UIFactory.Size(v, 66, 66);
            return v.button;
        }

        // ───────── 章扉・エンディング ─────────

        public static CardView BuildCard(Transform parent)
        {
            var root = Root("ChapterCard", parent);
            var bg = root.gameObject.AddComponent<Image>();
            bg.color = Color.black;
            var v = root.gameObject.AddComponent<CardView>();
            v.button = root.gameObject.AddComponent<Button>();
            v.button.transition = Selectable.Transition.None;
            v.title = UIFactory.Label(root, "", 72, UIFactory.Ink, TextAnchor.MiddleCenter);
            v.title.name = "Title";
            UIFactory.Place(v.title.rectTransform, new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(0, -10), new Vector2(0, 120));
            v.sub = UIFactory.Label(root, "", 30, UIFactory.Dim, TextAnchor.UpperCenter);
            v.sub.name = "Sub";
            UIFactory.Place(v.sub.rectTransform, new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(0, -80), new Vector2(0, -30));
            v.hint = UIFactory.Label(root, "クリックで進む", 24, UIFactory.Dim, TextAnchor.LowerCenter);
            v.hint.name = "Hint";
            UIFactory.Place(v.hint.rectTransform, Vector2.zero, new Vector2(1, 0), new Vector2(0, 40), new Vector2(0, 90));
            return v;
        }

        public static EndingView BuildEnding(Transform parent)
        {
            var root = Root("EndingScreen", parent);
            var fill = root.gameObject.AddComponent<Image>();
            fill.color = UIFactory.Rgb(0x0C, 0x10, 0x18);
            var v = root.gameObject.AddComponent<EndingView>();
            v.background = UIFactory.Panel(root, "Background", new Color(1, 1, 1, 0.35f), false);
            UIFactory.Stretch(v.background.rectTransform);
            v.background.gameObject.SetActive(false);

            var col = UIFactory.Rect("Text", root);
            UIFactory.Place(col, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-600, -260), new Vector2(600, 260));
            v.kicker = UIFactory.Label(col, "END", 22, UIFactory.Gold, TextAnchor.UpperCenter);
            v.kicker.name = "Kicker";
            UIFactory.Place(v.kicker.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -40), Vector2.zero);
            v.title = Bold(UIFactory.Label(col, "", 64, UIFactory.Ink, TextAnchor.UpperCenter));
            v.title.name = "Title";
            UIFactory.Place(v.title.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -150), new Vector2(0, -56));
            var bar = UIFactory.Panel(col, "Bar", UIFactory.Gold, false);
            UIFactory.Place(bar.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(-48, -176), new Vector2(48, -173));
            v.body = UIFactory.Label(col, "", 30, UIFactory.Sub, TextAnchor.UpperCenter);
            v.body.name = "Body";
            v.body.lineSpacing = 1.4f;
            UIFactory.Stretch(v.body.rectTransform, 0, 0, 0, 210);

            var b = MakeButton(root, "TitleButton", UIFactory.Gold, 30, UIFactory.OnGold, TextAnchor.MiddleCenter);
            b.label.text = "タイトルへ";
            b.hoverColor = UIFactory.OnGold;
            UIFactory.Stretch(b.label.rectTransform);
            UIFactory.Place((RectTransform)b.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(-180, 90), new Vector2(180, 162));
            v.titleButton = b.button;
            return v;
        }

        // ───────── 小窓（新聞・カルテ・SNS） ─────────

        static ModalView BuildModal(Transform parent, string name, string title, Vector2 size, Color panelColor, Color titleColor, string closeText)
        {
            var dim = Root(name, parent);
            var dimImg = dim.gameObject.AddComponent<Image>();
            dimImg.color = new Color(0, 0, 0, 0.6f);
            var v = dim.gameObject.AddComponent<ModalView>();

            v.panel = UIFactory.Panel(dim, "Panel", panelColor);
            var prt = v.panel.rectTransform;
            prt.anchorMin = prt.anchorMax = new Vector2(0.5f, 0.5f);
            prt.sizeDelta = size;

            v.title = UIFactory.Label(v.panel.transform, title, 40, titleColor, TextAnchor.MiddleLeft);
            v.title.name = "Title";
            UIFactory.Place(v.title.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(40, -90), new Vector2(-40, -20));

            var close = MakeButton(v.panel.transform, "CloseButton", UIFactory.Gold, 30, UIFactory.OnGold, TextAnchor.MiddleCenter);
            close.label.text = closeText;
            close.hoverColor = UIFactory.OnGold;
            UIFactory.Stretch(close.label.rectTransform);
            UIFactory.Place((RectTransform)close.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(-180, 24), new Vector2(180, 96));
            v.closeButton = close.button;
            v.closeLabel = close.label;
            return v;
        }

        static RectTransform ModalBody(ModalView v)
        {
            var body = UIFactory.Rect("Body", v.panel.transform);
            UIFactory.Stretch(body, 30, 120, 30, 100);
            return body;
        }

        public static ModalView BuildDocumentModal(Transform parent)
        {
            var ink = new Color(0.12f, 0.11f, 0.10f);
            var v = BuildModal(parent, "DocumentModal", "", new Vector2(1200, 860), new Color(0.88f, 0.86f, 0.80f), ink, "閉じる");
            var body = ModalBody(v);
            UIFactory.VList(body.gameObject, 18, 12);
            var rule = UIFactory.Panel(body, "Rule", ink, false);
            UIFactory.Size(rule, 4, 4);
            v.headline = UIFactory.Label(body, "", 72, ink, TextAnchor.MiddleLeft);
            v.headline.name = "Headline";
            UIFactory.Size(v.headline, 100);
            v.body = UIFactory.Label(body, "", 30, ink);
            v.body.name = "Text";
            v.body.lineSpacing = 1.3f;
            return v;
        }

        public static ModalView BuildKarteModal(Transform parent)
        {
            var ink = new Color(0.14f, 0.16f, 0.22f);
            var v = BuildModal(parent, "KarteModal", "カルテ", new Vector2(1240, 900), new Color(0.93f, 0.92f, 0.88f), ink, "閉じる");
            v.content = UIFactory.ScrollList(ModalBody(v), 14, 12);
            v.emptyText = UIFactory.Label(v.content, "まだ何も書いていない。", 30, ink);
            v.emptyText.name = "Empty";
            return v;
        }

        public static ModalView BuildSnsModal(Transform parent)
        {
            var v = BuildModal(parent, "SnsModal", "SNS", new Vector2(820, 980), new Color(0.97f, 0.97f, 0.98f), new Color(0.1f, 0.1f, 0.12f), "スマホを置く");
            v.content = UIFactory.ScrollList(ModalBody(v), 18, 6);
            v.emptyText = UIFactory.Label(v.content, "新しい投稿はない。", 28, new Color(0.45f, 0.46f, 0.50f));
            v.emptyText.name = "Empty";
            return v;
        }

        public static KarteEntryView BuildKarteEntry(Transform parent)
        {
            var row = UIFactory.Rect("KarteEntry", parent);
            UIFactory.VList(row.gameObject, 6, 0);
            var v = row.gameObject.AddComponent<KarteEntryView>();
            v.studentName = UIFactory.Label(row, "", 38, UIFactory.GoldDark);
            v.studentName.name = "Name";
            UIFactory.Size(v.studentName, 56);
            v.notes = UIFactory.Label(row, "", 30, new Color(0.14f, 0.16f, 0.22f));
            v.notes.name = "Notes";
            v.notes.lineSpacing = 1.3f;
            return v;
        }

        public static SnsPostView BuildSnsPost(Transform parent)
        {
            var ink = new Color(0.12f, 0.12f, 0.14f);
            var sub = new Color(0.45f, 0.46f, 0.50f);
            var card = UIFactory.Panel(parent, "SnsPost", Color.white, false);
            UIFactory.VList(card.gameObject, 10, 22);
            var v = card.gameObject.AddComponent<SnsPostView>();
            v.author = UIFactory.Label(card.transform, "", 26, sub);
            v.author.name = "Author";
            v.text = UIFactory.Label(card.transform, "", 30, ink);
            v.text.name = "Text";
            v.photo = UIFactory.Panel(card.transform, "Photo", new Color(0.6f, 0.6f, 0.65f), false);
            UIFactory.Size(v.photo, 260, 260);
            v.photoCaption = UIFactory.Label(v.photo.transform, "", 24, new Color(1, 1, 1, 0.9f), TextAnchor.LowerLeft);
            v.photoCaption.name = "Caption";
            UIFactory.Stretch(v.photoCaption.rectTransform, 16, 12, 16, 12);
            var nb = MakeButton(card.transform, "NoteButton", new Color(0.88f, 0.89f, 0.92f), 26, ink, TextAnchor.MiddleCenter);
            nb.label.text = "気になる";
            nb.hoverColor = UIFactory.GoldDark;
            UIFactory.Stretch(nb.label.rectTransform);
            UIFactory.Size(nb, 60);
            v.noteButton = nb.button;
            v.noted = UIFactory.Label(card.transform, "", 26, UIFactory.GoldDark);
            v.noted.name = "Noted";
            return v;
        }

        // ───────── 反応エフェクト（UI案「9.」） ─────────

        public static ReactionFxView BuildReactionFx(Transform parent)
        {
            var root = Root("ReactionFx", parent);
            var v = root.gameObject.AddComponent<ReactionFxView>();
            v.dim = UIFactory.Panel(root, "Dim", new Color(0, 0, 0, 0.75f), false);
            UIFactory.Stretch(v.dim.rectTransform);
            v.anchor = UIFactory.Rect("Anchor", root);
            v.anchor.anchorMin = v.anchor.anchorMax = new Vector2(0.5f, 0.5f);
            v.anchor.sizeDelta = new Vector2(10, 10);
            v.glow = FxImage(v.anchor, "Glow", new Color(0.89f, 0.76f, 0.50f, 0.85f), 760);
            v.ripple = FxImage(v.anchor, "Ripple", new Color(1, 1, 1, 0.8f), 520);
            v.chill = FxImage(v.anchor, "Chill", new Color(0.45f, 0.53f, 0.64f, 0.7f), 720);
            v.cracks = UIFactory.Rect("Cracks", v.anchor);
            v.cracks.sizeDelta = new Vector2(600, 600);
            var crackColor = new Color(0.80f, 0.85f, 0.92f, 0.9f);
            float[] angles = { 12, 58, 103, 147, 196, 241, 288, 330 };
            float[] lengths = { 260, 190, 230, 170, 250, 200, 220, 180 };
            for (int i = 0; i < angles.Length; i++)
            {
                var line = UIFactory.Panel(v.cracks, "Crack", crackColor, false);
                var rt = line.rectTransform;
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0, 0.5f);
                rt.sizeDelta = new Vector2(lengths[i], i % 2 == 0 ? 3f : 2f);
                rt.localRotation = Quaternion.Euler(0, 0, angles[i]);
                rt.anchoredPosition = Vector2.zero;
            }
            foreach (var g in root.GetComponentsInChildren<Graphic>(true)) g.raycastTarget = false;
            v.dim.gameObject.SetActive(false);
            v.glow.gameObject.SetActive(false);
            v.ripple.gameObject.SetActive(false);
            v.chill.gameObject.SetActive(false);
            v.cracks.gameObject.SetActive(false);
            return v;
        }

        static Image FxImage(RectTransform parent, string name, Color color, float size)
        {
            var img = UIFactory.Panel(parent, name, color, false);
            var rt = img.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(size, size);
            return img;
        }

        // ───────── 戦況報告（UI案「6.」） ─────────

        public static WarReportView BuildWarReport(Transform parent)
        {
            var root = Root("WarReportScreen", parent);
            var fill = root.gameObject.AddComponent<Image>();
            fill.color = UIFactory.Night;
            var v = root.gameObject.AddComponent<WarReportView>();

            v.when = UIFactory.Label(root, "", 20, UIFactory.GoldLight);
            v.when.name = "When";
            UIFactory.Place(v.when.rectTransform, new Vector2(0, 1), new Vector2(0.6f, 1), new Vector2(72, -90), new Vector2(0, -60));
            v.heading = Bold(UIFactory.Label(root, "戦況報告", 45, UIFactory.Ink));
            v.heading.name = "Heading";
            UIFactory.Place(v.heading.rectTransform, new Vector2(0, 1), new Vector2(0.6f, 1), new Vector2(72, -160), new Vector2(0, -96));

            var paper = UIFactory.Panel(root, "Paper", new Color(236 / 255f, 230 / 255f, 218 / 255f, 0.92f), false);
            UIFactory.Place(paper.rectTransform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-760, -156), new Vector2(-72, -84));
            var pl = UIFactory.Label(paper.transform, "今朝の新聞", 17, UIFactory.GoldDark, TextAnchor.MiddleLeft);
            Bold(pl);
            UIFactory.Place(pl.rectTransform, Vector2.zero, new Vector2(0, 1), new Vector2(24, 0), new Vector2(150, 0));
            v.headline = Bold(UIFactory.Label(paper.transform, "", 24, UIFactory.Rgb(0x1B, 0x21, 0x30), TextAnchor.MiddleLeft));
            v.headline.name = "Headline";
            UIFactory.Stretch(v.headline.rectTransform, 160, 0, 20, 0);
            v.paper = paper.gameObject;

            var cols = UIFactory.Rect("Columns", root);
            UIFactory.Stretch(cols, 72, 180, 72, 190);
            UIFactory.HList(cols.gameObject, 24, 0);
            for (int i = 0; i < 3; i++) v.columns[i] = BuildFrontColumn(cols);

            var bottom = UIFactory.Rect("Bottom", root);
            UIFactory.Place(bottom, Vector2.zero, new Vector2(1, 0), new Vector2(72, 48), new Vector2(-72, 156));
            var quote = UIFactory.Panel(bottom, "Quote", UIFactory.Tint, false);
            UIFactory.Stretch(quote.rectTransform, 0, 0, 300, 0);
            v.quoteFrom = Bold(UIFactory.Label(quote.transform, "大佐より", 18, UIFactory.GoldLight, TextAnchor.MiddleLeft));
            v.quoteFrom.name = "From";
            UIFactory.Place(v.quoteFrom.rectTransform, Vector2.zero, new Vector2(0, 1), new Vector2(24, 0), new Vector2(170, 0));
            v.quote = UIFactory.Label(quote.transform, "", 21, UIFactory.Ink, TextAnchor.MiddleLeft);
            v.quote.name = "Quote";
            UIFactory.Stretch(v.quote.rectTransform, 180, 0, 24, 0);
            v.quoteRow = quote.gameObject;
            v.extra = UIFactory.Label(root, "", 20, UIFactory.Sub, TextAnchor.LowerLeft);
            v.extra.name = "Extra";
            UIFactory.Place(v.extra.rectTransform, Vector2.zero, new Vector2(1, 0), new Vector2(72, 160), new Vector2(-72, 186));

            var close = MakeButton(bottom, "Close", UIFactory.Gold, 22, UIFactory.OnGold, TextAnchor.MiddleCenter);
            Bold(close.label);
            close.label.text = "閉じる";
            close.hoverColor = UIFactory.OnGold;
            UIFactory.Stretch(close.label.rectTransform);
            UIFactory.Place((RectTransform)close.transform, new Vector2(1, 0), Vector2.one, new Vector2(-270, 18), new Vector2(0, -18));
            v.closeButton = close.button;
            return v;
        }

        static FrontColumnView BuildFrontColumn(Transform parent)
        {
            var col = UIFactory.Panel(parent, "Front", UIFactory.Tint, false);
            var v = col.gameObject.AddComponent<FrontColumnView>();
            var list = UIFactory.VList(col.gameObject, 18, 0);
            list.padding = new RectOffset(33, 33, 33, 24);

            v.topBar = UIFactory.Panel(col.transform, "TopBar", UIFactory.Gold, false);
            UIFactory.Place(v.topBar.rectTransform, new Vector2(0, 1), Vector2.one, new Vector2(0, -4.5f), Vector2.zero);
            v.topBar.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;

            v.frontName = Bold(UIFactory.Label(col.transform, "", 33, UIFactory.Ink));
            v.frontName.name = "Name";
            v.role = UIFactory.Label(col.transform, "", 18, UIFactory.Sub);
            v.role.name = "Role";

            var st = UIFactory.Rect("StatusRow", col.transform);
            var sh = UIFactory.HList(st.gameObject, 18, 0, false);
            sh.childAlignment = TextAnchor.LowerLeft;
            sh.childForceExpandHeight = false;
            v.status = Bold(UIFactory.Label(st, "", 45, UIFactory.Ink));
            v.status.name = "Status";
            v.trend = UIFactory.Label(st, "", 20, UIFactory.Sub, TextAnchor.LowerLeft);
            v.trend.name = "Trend";

            var scale = UIFactory.Rect("Scale", col.transform);
            UIFactory.HList(scale.gameObject, 6, 0);
            UIFactory.Size(scale, 36, 36);
            for (int i = 0; i < 4; i++)
            {
                v.scale[i] = UIFactory.Panel(scale, "Step", new Color(0.93f, 0.90f, 0.85f, 0.08f), false);
                v.scaleLabels[i] = UIFactory.Label(v.scale[i].transform, GameStateNames(i), 17, UIFactory.Dim, TextAnchor.MiddleCenter);
                UIFactory.Stretch(v.scaleLabels[i].rectTransform);
            }

            v.report = UIFactory.Label(col.transform, "", 22, UIFactory.Ink);
            v.report.name = "Report";
            v.report.lineSpacing = 1.35f;
            var spacer = UIFactory.Rect("Spacer", col.transform);
            UIFactory.Size(spacer, 0).flexibleHeight = 1;
            var sep = UIFactory.Panel(col.transform, "Rule", UIFactory.Line, false);
            UIFactory.Size(sep, 1.5f, 1.5f);
            v.studentsRow = KeyValue(col.transform, "本校の生徒", out v.students);
            v.wantedRow = KeyValue(col.transform, "求める人材", out v.wanted);
            return v;
        }

        static string GameStateNames(int i)
        {
            return WGGA.Core.GameState.StatusNames[i];
        }

        static GameObject KeyValue(Transform parent, string key, out Text value)
        {
            var row = UIFactory.Rect("Row_" + key, parent);
            var h = UIFactory.HList(row.gameObject, 15, 0, false);
            h.childForceExpandHeight = false;
            var k = UIFactory.Label(row, key, 19, UIFactory.Sub);
            var kle = UIFactory.Size(k, -1, -1, 126);
            kle.minWidth = 126;
            value = UIFactory.Label(row, "", 19, UIFactory.Ink);
            value.name = "Value";
            UIFactory.Size(value, -1, -1, 1).flexibleWidth = 1;
            return row.gameObject;
        }

        // ───────── 進路の提案（UI案「4.」） ─────────

        public static CourseView BuildCourse(Transform parent)
        {
            var root = Root("CourseScreen", parent);
            var fill = root.gameObject.AddComponent<Image>();
            fill.color = UIFactory.Night;
            var v = root.gameObject.AddComponent<CourseView>();

            // 左：生徒
            var left = UIFactory.Rect("Student", root);
            UIFactory.Place(left, Vector2.zero, new Vector2(0, 1), Vector2.zero, new Vector2(600, 0));
            left.gameObject.AddComponent<RectMask2D>();
            v.portrait = UIFactory.Panel(left, "Portrait", Color.white, false);
            v.portrait.preserveAspect = true;
            UIFactory.Stretch(v.portrait.rectTransform, -60, -40, -60, 40);
            var fade = UIFactory.Panel(left, "Fade", UIFactory.Night, false);
            UIFactory.Place(fade.rectTransform, new Vector2(1, 0), Vector2.one, new Vector2(-40, 0), Vector2.zero);

            var card = UIFactory.Panel(left, "Card", new Color(12 / 255f, 16 / 255f, 25 / 255f, 0.9f), false);
            UIFactory.Place(card.rectTransform, Vector2.zero, new Vector2(1, 0), new Vector2(36, 36), new Vector2(-60, 470));
            var nameRow = UIFactory.Rect("NameRow", card.transform);
            UIFactory.Place(nameRow, new Vector2(0, 1), Vector2.one, new Vector2(27, -72), new Vector2(-27, -18));
            v.studentName = Bold(UIFactory.Label(nameRow, "", 36, UIFactory.Ink, TextAnchor.MiddleLeft));
            v.studentName.name = "Name";
            UIFactory.Stretch(v.studentName.rectTransform);
            var found = UIFactory.Label(nameRow, "見抜けたこと", 18, UIFactory.Sub, TextAnchor.MiddleRight);
            UIFactory.Stretch(found.rectTransform);
            var notesHolder = UIFactory.Rect("Notes", card.transform);
            UIFactory.Stretch(notesHolder, 12, 12, 12, 80);
            v.notesList = UIFactory.ScrollList(notesHolder, 10, 14);

            // 右
            var right = UIFactory.Rect("Main", root);
            UIFactory.Stretch(right, 636, 48, 72, 60);
            v.when = UIFactory.Label(right, "", 20, UIFactory.GoldLight);
            v.when.name = "When";
            UIFactory.Place(v.when.rectTransform, new Vector2(0, 1), Vector2.one, new Vector2(0, -30), Vector2.zero);
            v.heading = Bold(UIFactory.Label(right, "進路を示す", 45, UIFactory.Ink));
            v.heading.name = "Heading";
            UIFactory.Place(v.heading.rectTransform, new Vector2(0, 1), Vector2.one, new Vector2(0, -100), new Vector2(0, -36));
            v.prompt = UIFactory.Label(right, "", 21, UIFactory.Sub);
            v.prompt.name = "Prompt";
            UIFactory.Place(v.prompt.rectTransform, new Vector2(0, 1), Vector2.one, new Vector2(0, -170), new Vector2(0, -112));

            v.frontsRow = UIFactory.Rect("Fronts", right);
            UIFactory.Place(v.frontsRow, new Vector2(0, 1), Vector2.one, new Vector2(0, -232), new Vector2(0, -186));
            var fh = UIFactory.HList(v.frontsRow.gameObject, 15, 0, false);
            fh.childAlignment = TextAnchor.MiddleLeft;

            v.grid = UIFactory.Rect("Courses", right);
            UIFactory.Place(v.grid, new Vector2(0, 1), Vector2.one, new Vector2(0, -560), new Vector2(0, -256));
            var g = v.grid.gameObject.AddComponent<GridLayoutGroup>();
            g.cellSize = new Vector2(392, 138);
            g.spacing = new Vector2(18, 18);
            g.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            g.constraintCount = 3;

            var thoughtBox = UIFactory.Panel(right, "Thought", UIFactory.Tint, false);
            UIFactory.Place(thoughtBox.rectTransform, Vector2.zero, Vector2.one, new Vector2(0, 96), new Vector2(-444, -584));
            var tb = UIFactory.Panel(thoughtBox.transform, "TopBar", UIFactory.Gold, false);
            UIFactory.Place(tb.rectTransform, new Vector2(0, 1), Vector2.one, new Vector2(0, -3), Vector2.zero);
            var th = UIFactory.Label(thoughtBox.transform, "理人の考え", 18, UIFactory.GoldLight);
            UIFactory.Place(th.rectTransform, new Vector2(0, 1), Vector2.one, new Vector2(30, -54), new Vector2(-30, -24));
            v.thought = UIFactory.Label(thoughtBox.transform, "", 27, UIFactory.Ink);
            v.thought.name = "Text";
            v.thought.lineSpacing = 1.35f;
            UIFactory.Stretch(v.thought.rectTransform, 30, 20, 30, 70);

            var voice = UIFactory.Panel(right, "Voice", new Color(236 / 255f, 230 / 255f, 218 / 255f, 0.92f), false);
            UIFactory.Place(voice.rectTransform, new Vector2(1, 0), Vector2.one, new Vector2(-420, 96), new Vector2(0, -584));
            v.voiceFrom = Bold(UIFactory.Label(voice.transform, "", 17, UIFactory.GoldDark));
            v.voiceFrom.name = "From";
            UIFactory.Place(v.voiceFrom.rectTransform, new Vector2(0, 1), Vector2.one, new Vector2(30, -54), new Vector2(-30, -24));
            v.voice = UIFactory.Label(voice.transform, "", 22, UIFactory.Rgb(0x1B, 0x21, 0x30));
            v.voice.name = "Text";
            v.voice.lineSpacing = 1.35f;
            UIFactory.Stretch(v.voice.rectTransform, 30, 20, 30, 70);
            v.voiceBox = voice.gameObject;

            var karte = MakeButton(right, "Karte", new Color(0, 0, 0, 0), 21, UIFactory.Ink, TextAnchor.MiddleCenter);
            karte.label.text = "カルテを見る";
            UIFactory.Stretch(karte.label.rectTransform);
            karte.frame = UIFactory.Border(karte.transform, new Color(0.93f, 0.90f, 0.85f, 0.35f));
            UIFactory.Place((RectTransform)karte.transform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-780, 0), new Vector2(-570, 72));
            v.karteButton = karte.button;

            var ok = MakeButton(right, "Confirm", UIFactory.Gold, 24, UIFactory.OnGold, TextAnchor.MiddleCenter);
            Bold(ok.label);
            ok.hoverColor = UIFactory.OnGold;
            UIFactory.Stretch(ok.label.rectTransform, 12, 0, 12, 0);
            UIFactory.Place((RectTransform)ok.transform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-552, 0), new Vector2(0, 72));
            v.confirmButton = ok.button;
            v.confirmLabel = ok.label;
            return v;
        }

        // ───────── 所持品（UI案「3.」） ─────────

        public static ItemScreenView BuildItemScreen(Transform parent)
        {
            var root = Root("ItemScreen", parent);
            var fill = root.gameObject.AddComponent<Image>();
            fill.color = new Color(10 / 255f, 14 / 255f, 22 / 255f, 0.86f);
            var v = root.gameObject.AddComponent<ItemScreenView>();

            var left = UIFactory.Rect("Left", root);
            UIFactory.Stretch(left, 96, 72, 96 + 540 + 42, 72);
            v.heading = Bold(UIFactory.Label(left, "所持品", 45, UIFactory.Ink, TextAnchor.LowerLeft));
            v.heading.name = "Heading";
            UIFactory.Place(v.heading.rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, -60), new Vector2(240, 0));
            v.prompt = UIFactory.Label(left, "", 20, UIFactory.Sub, TextAnchor.LowerLeft);
            v.prompt.name = "Prompt";
            UIFactory.Place(v.prompt.rectTransform, new Vector2(0, 1), Vector2.one, new Vector2(250, -56), new Vector2(0, -10));
            v.tabs = UIFactory.Rect("Tabs", left);
            UIFactory.Place(v.tabs, new Vector2(0, 1), Vector2.one, new Vector2(0, -141), new Vector2(0, -87));
            var th = UIFactory.HList(v.tabs.gameObject, 9, 0, false);
            th.childAlignment = TextAnchor.MiddleLeft;
            var gridHolder = UIFactory.Rect("Grid", left);
            UIFactory.Stretch(gridHolder, 0, 0, 0, 168);
            v.grid = UIFactory.Rect("Slots", gridHolder);
            v.grid.anchorMin = new Vector2(0, 1);
            v.grid.anchorMax = Vector2.one;
            v.grid.pivot = new Vector2(0.5f, 1);
            v.grid.offsetMin = v.grid.offsetMax = Vector2.zero;
            var g = v.grid.gameObject.AddComponent<GridLayoutGroup>();
            g.cellSize = new Vector2(250, 222);
            g.spacing = new Vector2(18, 18);
            g.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            g.constraintCount = 4;

            var detail = UIFactory.Panel(root, "Detail", new Color(12 / 255f, 16 / 255f, 25 / 255f, 0.92f), false);
            UIFactory.Place(detail.rectTransform, new Vector2(1, 0), Vector2.one, new Vector2(-96 - 540, 72), new Vector2(-96, -72));
            v.detailTopBar = UIFactory.Panel(detail.transform, "TopBar", UIFactory.Gold, false);
            UIFactory.Place(v.detailTopBar.rectTransform, new Vector2(0, 1), Vector2.one, new Vector2(0, -3), Vector2.zero);
            v.glyphFrame = UIFactory.Panel(detail.transform, "Glyph", new Color(0, 0, 0, 0), false);
            UIFactory.Place(v.glyphFrame.rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(42, -126), new Vector2(126, -42));
            UIFactory.Border(v.glyphFrame.transform, UIFactory.Gold);
            v.glyph = Bold(UIFactory.Label(v.glyphFrame.transform, "", 39, UIFactory.Gold, TextAnchor.MiddleCenter));
            UIFactory.Stretch(v.glyph.rectTransform);
            v.itemName = Bold(UIFactory.Label(detail.transform, "", 33, UIFactory.Ink, TextAnchor.LowerLeft));
            v.itemName.name = "Name";
            UIFactory.Place(v.itemName.rectTransform, new Vector2(0, 1), Vector2.one, new Vector2(150, -86), new Vector2(-30, -36));
            v.kind = UIFactory.Label(detail.transform, "", 18, UIFactory.Sub);
            v.kind.name = "Kind";
            UIFactory.Place(v.kind.rectTransform, new Vector2(0, 1), Vector2.one, new Vector2(150, -122), new Vector2(-30, -92));

            var info = UIFactory.Rect("Info", detail.transform);
            UIFactory.Stretch(info, 42, 120, 42, 160);
            UIFactory.VList(info.gameObject, 24, 0);
            v.desc = UIFactory.Label(info, "", 22, UIFactory.Ink);
            v.desc.name = "Desc";
            v.desc.lineSpacing = 1.35f;
            var warn = UIFactory.Panel(info, "Warn", new Color(0, 0, 0, 0), false);
            UIFactory.Border(warn.transform, UIFactory.Rgb(0xD9, 0x78, 0x5C));
            var wl = UIFactory.VList(warn.gameObject, 0, 0);
            wl.padding = new RectOffset(21, 21, 18, 18);
            v.warn = UIFactory.Label(warn.transform, "", 19, UIFactory.Rgb(0xF0, 0xC2, 0xB3));
            v.warn.name = "Text";
            v.warnBox = warn.gameObject;

            var use = MakeButton(detail.transform, "Use", UIFactory.Gold, 24, UIFactory.OnGold, TextAnchor.MiddleCenter);
            Bold(use.label);
            use.hoverColor = UIFactory.OnGold;
            UIFactory.Stretch(use.label.rectTransform);
            UIFactory.Place((RectTransform)use.transform, Vector2.zero, new Vector2(1, 0), new Vector2(42, 42), new Vector2(-42 - 159, 114));
            v.useButton = use.button;
            v.useLabel = use.label;
            var back = MakeButton(detail.transform, "Back", new Color(0, 0, 0, 0), 21, UIFactory.Ink, TextAnchor.MiddleCenter);
            UIFactory.Stretch(back.label.rectTransform);
            back.frame = UIFactory.Border(back.transform, new Color(0.93f, 0.90f, 0.85f, 0.35f));
            UIFactory.Place((RectTransform)back.transform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-42 - 144, 42), new Vector2(-42, 114));
            v.backButton = back.button;
            v.backLabel = back.label;
            return v;
        }
    }
}
