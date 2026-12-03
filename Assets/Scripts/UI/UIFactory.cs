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

        public static readonly Color Ink = new Color(0.92f, 0.92f, 0.90f);
        public static readonly Color Dim = new Color(0.62f, 0.64f, 0.66f);
        public static readonly Color PanelBg = new Color(0.07f, 0.08f, 0.10f, 0.92f);
        public static readonly Color ButtonBg = new Color(0.16f, 0.18f, 0.21f, 1f);
        public static readonly Color Accent = new Color(0.72f, 0.20f, 0.18f, 1f);

        public static void Init()
        {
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
            img.sprite = White;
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

        public static Color StatusColor(int status)
        {
            switch (status)
            {
                case 0: return new Color(0.25f, 0.55f, 0.40f);
                case 1: return new Color(0.45f, 0.48f, 0.52f);
                case 2: return new Color(0.75f, 0.52f, 0.18f);
                default: return new Color(0.75f, 0.18f, 0.16f);
            }
        }
    }
}
