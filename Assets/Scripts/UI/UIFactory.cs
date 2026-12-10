using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace WGGA.UI
{
    // uGUI の部品をコードで組み立てるための小道具。
    public static class UIFactory
    {
        public static Font MainFont;
        static Sprite white, circle;

        // 色はUI案（Designキャンバス）にそろえる。黒基調＋金。
        public static readonly Color Ink = Rgb(0xEC, 0xE6, 0xDA);       // 本文
        public static readonly Color Sub = Rgb(0xCF, 0xC7, 0xB8);       // 補足
        public static readonly Color Dim = Rgb(0xA9, 0xA2, 0x93);       // さらに弱い文字
        public static readonly Color Gold = Rgb(0xC9, 0xA4, 0x5C);      // 強調・ボタン
        public static readonly Color GoldLight = Rgb(0xE2, 0xC2, 0x7F); // 見出し・選択中
        public static readonly Color GoldDark = Rgb(0x6B, 0x5A, 0x2E);  // 明るい紙の上の見出し
        public static readonly Color OnGold = Rgb(0x14, 0x14, 0x13);    // 金の上の文字
        public static readonly Color Night = Rgb(0x12, 0x18, 0x22);     // 全画面の画面の地
        public static readonly Color PanelBg = new Color(12 / 255f, 16 / 255f, 25 / 255f, 0.94f);
        public static readonly Color Glass = new Color(8 / 255f, 10 / 255f, 14 / 255f, 0.62f); // 半透明パネル
        public static readonly Color Line = new Color(236 / 255f, 230 / 255f, 218 / 255f, 0.18f);
        public static readonly Color Tint = new Color(236 / 255f, 230 / 255f, 218 / 255f, 0.05f); // うすい面
        public static readonly Color ButtonBg = new Color(0.16f, 0.18f, 0.21f, 1f);
        public static readonly Color Accent = Gold;

        public static Color Rgb(int r, int g, int b, float a = 1f)
        {
            return new Color(r / 255f, g / 255f, b / 255f, a);
        }

        // エディタでプレハブを作るときは、プロジェクト内の資産フォントだけを使う（OSフォントは保存できない）
        public static void InitForBake()
        {
            var custom = Resources.LoadAll<Font>("Fonts");
            MainFont = custom != null && custom.Length > 0 ? custom[0] : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        // プレハブから出した画面の文字に、使うフォントを当てる。
        // チームがプレハブで別のフォントを指定した場合はそれを残す。
        public static void ApplyFont(GameObject root)
        {
            foreach (var t in root.GetComponentsInChildren<Text>(true))
                if (t.font == null || t.font.name == "LegacyRuntime" || t.font.name == "Arial")
                    t.font = MainFont;
        }

        public static void Init()
        {
            // シーンをまたいでも同じフォントを使い回す
            if (MainFont != null && MainFont.name != "LegacyRuntime") return;
            // 素材の置き場所: Assets/Resources/Fonts/ に .ttf / .otf を1つ置くとそれを使う。
            var custom = Resources.LoadAll<Font>("Fonts");
            if (custom != null && custom.Length > 0)
            {
                MainFont = custom[0];
                return;
            }
            // なければ、OSに入っている日本語フォントを探して使う。
            string[] wanted =
            {
                "Yu Gothic UI", "Yu Gothic", "Meiryo UI", "Meiryo", "Hiragino Sans",
                "Hiragino Kaku Gothic ProN", "Noto Sans CJK JP", "Noto Sans JP", "MS Gothic",
            };
            var installed = new HashSet<string>(Font.GetOSInstalledFontNames());
            var use = new List<string>();
            foreach (var n in wanted)
                if (installed.Contains(n)) use.Add(n);
            MainFont = use.Count > 0
                ? Font.CreateDynamicFontFromOSFont(use.ToArray(), 32)
                : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        public static Sprite White
        {
            get
            {
                if (white == null)
                {
                    var tex = new Texture2D(4, 4);
                    var px = new Color[16];
                    for (int i = 0; i < px.Length; i++) px[i] = Color.white;
                    tex.SetPixels(px);
                    tex.Apply();
                    white = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f));
                }
                return white;
            }
        }

        public static Sprite Circle
        {
            get
            {
                if (circle == null)
                {
                    const int size = 128;
                    var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                    float r = size / 2f;
                    for (int y = 0; y < size; y++)
                    for (int x = 0; x < size; x++)
                    {
                        float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                        float a = Mathf.Clamp01(r - d);
                        tex.SetPixel(x, y, new Color(1, 1, 1, a));
                    }
                    tex.Apply();
                    circle = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
                }
                return circle;
            }
        }

        // Resources から画像を読む。Texture Type が Sprite でも Default でも使えるようにする。
        public static Sprite LoadArt(string path)
        {
            var sp = Resources.Load<Sprite>(path);
            if (sp != null) return sp;
            var tex = Resources.Load<Texture2D>(path);
            if (tex == null) return null;
            return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
        }

        public static Color Hex(string hex, Color fallback)
        {
            if (!string.IsNullOrEmpty(hex) && ColorUtility.TryParseHtmlString(hex, out var c)) return c;
            return fallback;
        }

        public static RectTransform Rect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        public static void Stretch(RectTransform rt, float left = 0, float bottom = 0, float right = 0, float top = 0)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
        }

        public static void Place(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
        }

        public static Image Panel(Transform parent, string name, Color color, bool raycast = true)
        {
            var rt = Rect(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            // sprite は付けない（なしでも単色の四角になる）。プレハブに保存しても参照が切れないように。
            img.color = color;
            img.raycastTarget = raycast;
            return img;
        }

        public static Text Label(Transform parent, string text, int size, Color color, TextAnchor anchor = TextAnchor.UpperLeft)
        {
            var rt = Rect("Text", parent);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = MainFont;
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = anchor;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.supportRichText = false;
            t.raycastTarget = false;
            t.lineSpacing = 1.15f;
            return t;
        }

        public static Button Btn(Transform parent, string text, int size, Action onClick, Color? bg = null, Color? fg = null)
        {
            var img = Panel(parent, "Button", bg ?? ButtonBg);
            var btn = img.gameObject.AddComponent<Button>();
            var colors = btn.colors;
            colors.highlightedColor = new Color(1.25f, 1.25f, 1.25f, 1f);
            colors.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
            colors.disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.6f);
            btn.colors = colors;
            var label = Label(img.transform, text, size, fg ?? Ink, TextAnchor.MiddleCenter);
            label.name = "Label";
            Stretch(label.rectTransform, 16, 6, 16, 6);
            if (onClick != null) btn.onClick.AddListener(() => onClick());
            return btn;
        }

        public static LayoutElement Size(Component c, float minHeight = -1, float preferredHeight = -1, float preferredWidth = -1)
        {
            var le = c.gameObject.GetComponent<LayoutElement>();
            if (le == null) le = c.gameObject.AddComponent<LayoutElement>();
            if (minHeight >= 0) le.minHeight = minHeight;
            if (preferredHeight >= 0) le.preferredHeight = preferredHeight;
            if (preferredWidth >= 0) le.preferredWidth = preferredWidth;
            return le;
        }

        public static VerticalLayoutGroup VList(GameObject go, float spacing, int padding)
        {
            var v = go.AddComponent<VerticalLayoutGroup>();
            v.spacing = spacing;
            v.padding = new RectOffset(padding, padding, padding, padding);
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            return v;
        }

        // 縦スクロールのリスト。戻り値は中身を並べる Content。
        public static RectTransform ScrollList(Transform parent, float spacing, int padding)
        {
            var root = Rect("Scroll", parent);
            Stretch(root);
            var sr = root.gameObject.AddComponent<ScrollRect>();
            sr.horizontal = false;
            sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Clamped;
            sr.scrollSensitivity = 40f;

            var viewport = Panel(root, "Viewport", new Color(0, 0, 0, 0.001f));
            Stretch(viewport.rectTransform);
            viewport.gameObject.AddComponent<RectMask2D>();

            var content = Rect("Content", viewport.transform);
            content.anchorMin = new Vector2(0, 1);
            content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1);
            content.offsetMin = Vector2.zero;
            content.offsetMax = Vector2.zero;
            VList(content.gameObject, spacing, padding);
            var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            sr.viewport = viewport.rectTransform;
            sr.content = content;
            return content;
        }

        public static void Clear(Transform t)
        {
            for (int i = t.childCount - 1; i >= 0; i--)
                UnityEngine.Object.Destroy(t.GetChild(i).gameObject);
        }

        // 優勢・拮抗・苦戦・危機の色（UI案の戦況報告と同じ）。上に載せる文字は OnGold。
        public static Color StatusColor(int status)
        {
            switch (status)
            {
                case 0: return Rgb(0x9C, 0xC5, 0x9A);
                case 1: return Rgb(0x8F, 0xB0, 0xD4);
                case 2: return Rgb(0xE2, 0xC2, 0x7F);
                default: return Rgb(0xE5, 0x8F, 0x74);
            }
        }

        // 四角い枠線。レイアウトには影響しない。
        // 戻り値は4辺をまとめた "Frame"。色を変えるときは SetFrameColor。
        public static RectTransform Border(Transform target, Color color, float width = 1.5f, bool top = true, bool bottom = true, bool left = true, bool right = true)
        {
            var frame = Rect("Frame", target);
            Stretch(frame);
            frame.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            if (top) Edge(frame, color, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -width), Vector2.zero);
            if (bottom) Edge(frame, color, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, width));
            if (left) Edge(frame, color, Vector2.zero, new Vector2(0, 1), Vector2.zero, new Vector2(width, 0));
            if (right) Edge(frame, color, new Vector2(1, 0), Vector2.one, new Vector2(-width, 0), Vector2.zero);
            return frame;
        }

        static void Edge(Transform target, Color color, Vector2 aMin, Vector2 aMax, Vector2 oMin, Vector2 oMax)
        {
            var img = Panel(target, "Edge", color, false);
            Place(img.rectTransform, aMin, aMax, oMin, oMax);
        }

        public static void SetFrameColor(Transform frame, Color color)
        {
            if (frame == null) return;
            foreach (var img in frame.GetComponentsInChildren<Image>(true)) img.color = color;
        }

        static Sprite fadeRight;

        // 左が濃く右へ消える横グラデーション（白。色は Image.color で付ける）
        public static Sprite FadeRight
        {
            get
            {
                if (fadeRight == null)
                {
                    const int w = 256;
                    var tex = new Texture2D(w, 1, TextureFormat.RGBA32, false);
                    tex.wrapMode = TextureWrapMode.Clamp;
                    for (int x = 0; x < w; x++)
                    {
                        float t = x / (float)(w - 1);
                        float a = 1f - Mathf.SmoothStep(0f, 1f, t);
                        tex.SetPixel(x, 0, new Color(1, 1, 1, a));
                    }
                    tex.Apply();
                    fadeRight = Sprite.Create(tex, new Rect(0, 0, w, 1), new Vector2(0.5f, 0.5f));
                }
                return fadeRight;
            }
        }

        static Sprite glow, ring;

        // 中心が明るく外へ消える丸（反応エフェクトの光）
        public static Sprite Glow
        {
            get
            {
                if (glow == null) glow = RadialSprite(d => Mathf.Pow(1f - Mathf.Clamp01(d), 2f));
                return glow;
            }
        }

        // 細い輪（反応エフェクトの波紋）
        public static Sprite Ring
        {
            get
            {
                if (ring == null) ring = RadialSprite(d => Mathf.Clamp01(1f - Mathf.Abs(d - 0.9f) / 0.07f));
                return ring;
            }
        }

        // d は中心0〜縁1の距離。返り値がその点の不透明度。
        static Sprite RadialSprite(Func<float, float> alpha)
        {
            const int size = 256;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            float r = size / 2f;
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r)) / r;
                tex.SetPixel(x, y, new Color(1, 1, 1, d > 1f ? 0f : alpha(d)));
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }

        // 1行で書いたときの文字幅（折り返し前）
        public static float TextWidth(Text t, string s)
        {
            var settings = t.GetGenerationSettings(Vector2.zero);
            return t.cachedTextGeneratorForLayout.GetPreferredWidth(s ?? "", settings) / t.pixelsPerUnit;
        }

        // 横並びのレイアウト
        public static HorizontalLayoutGroup HList(GameObject go, float spacing, int padding, bool expandWidth = true)
        {
            var h = go.AddComponent<HorizontalLayoutGroup>();
            h.spacing = spacing;
            h.padding = new RectOffset(padding, padding, padding, padding);
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = expandWidth;
            h.childForceExpandHeight = true;
            return h;
        }
    }
}
