using UnityEngine;
using WGGA.Data;

namespace WGGA.UI
{
    public partial class GameUI
    {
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
                var point = counselMode ? view.counselPoint : view.talkPoint;
                float h = point.rect.height;
                root.sizeDelta = new Vector2(h * art.rect.width / art.rect.height, h);
                root.anchorMin = root.anchorMax = point.anchorMin;
                root.anchoredPosition = point.anchoredPosition + new Vector2(0, lift * 0.6f);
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
    }
}
