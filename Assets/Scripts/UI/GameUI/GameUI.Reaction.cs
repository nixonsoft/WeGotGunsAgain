using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using WGGA.Data;

namespace WGGA.UI
{
    // 選択肢への反応エフェクト（UI案「9.」）。手段を立ち絵へドロップしても、クリックしても出る。
    //   生徒ポイント +1 = 良い（金の光） / 0 = 中立（白い波紋） / -1 = 悪い（青灰＋ひび） / 禁忌肢 = 暗転＋揺れ
    // 見た目は Parts/ReactionFx プレハブで変えられる。
    public partial class GameUI
    {
        public enum Reaction { Good, Neutral, Bad, Taboo }

        string counselTargetId;

        public static Reaction ReactionOf(Option o)
        {
            if (o.taboo) return Reaction.Taboo;
            if (o.student > 0) return Reaction.Good;
            if (o.student < 0) return Reaction.Bad;
            return Reaction.Neutral;
        }

        void PlayReaction(Option o)
        {
            if (!counselMode || fxLayer == null) return;
            StartCoroutine(ReactionRoutine(ReactionOf(o)));
        }

        // 立ち絵の中心（相手が見つからなければ落とす場所の中心）
        bool TargetCenter(out Vector3 world)
        {
            RectTransform target = null;
            if (!string.IsNullOrEmpty(counselTargetId)) charViews.TryGetValue(counselTargetId, out target);
            if (target == null)
                foreach (var kv in charViews) { target = kv.Value; break; }
            if (target == null && view.dropZone != null) target = (RectTransform)view.dropZone.transform;
            world = Vector3.zero;
            if (target == null) return false;
            var r = target.rect;
            // 立ち絵は顔〜胸のあたりに出す
            world = target.TransformPoint(new Vector3(r.center.x, r.yMin + r.height * 0.62f, 0));
            return true;
        }

        IEnumerator ReactionRoutine(Reaction kind)
        {
            var fx = UIPrefabs.Spawn(UIBuilder.ReactionFx, fxLayer, UIBuilder.BuildReactionFx);
            UIFactory.Stretch((RectTransform)fx.transform);
            if (fx.glow != null && fx.glow.sprite == null) fx.glow.sprite = UIFactory.Glow;
            if (fx.chill != null && fx.chill.sprite == null) fx.chill.sprite = UIFactory.Glow;
            if (fx.ripple != null && fx.ripple.sprite == null) fx.ripple.sprite = UIFactory.Ring;
            if (fx.anchor != null && TargetCenter(out var world)) fx.anchor.position = world;

            switch (kind)
            {
                case Reaction.Good: yield return Pulse(fx.glow, fx.goodTime, 0.4f, 1.15f, true); break;
                case Reaction.Neutral: yield return Pulse(fx.ripple, fx.neutralTime, 0.2f, 1.6f, false); break;
                case Reaction.Bad: yield return Bad(fx); break;
                case Reaction.Taboo: yield return Taboo(fx); break;
            }
            if (fx != null) Destroy(fx.gameObject);
        }

        // 出てきて広がりながら消える。swell なら一度ふくらんでから消える
        static IEnumerator Pulse(Graphic g, float time, float fromScale, float toScale, bool swell)
        {
            if (g == null) yield break;
            g.gameObject.SetActive(true);
            float a0 = g.color.a;
            var rt = g.rectTransform;
            for (float t = 0; t < time; t += Time.unscaledDeltaTime)
            {
                float k = t / time;
                rt.localScale = Vector3.one * Mathf.Lerp(fromScale, toScale, 1f - (1f - k) * (1f - k));
                float a = swell ? Mathf.Sin(k * Mathf.PI) : 1f - k;
                SetAlpha(g, a0 * a);
                yield return null;
            }
            g.gameObject.SetActive(false);
            SetAlpha(g, a0);
        }

        static IEnumerator Bad(ReactionFxView fx)
        {
            Graphic[] lines = fx.cracks != null ? fx.cracks.GetComponentsInChildren<Graphic>(true) : new Graphic[0];
            float[] a0 = new float[lines.Length];
            for (int i = 0; i < lines.Length; i++) a0[i] = lines[i].color.a;
            if (fx.cracks != null) fx.cracks.gameObject.SetActive(true);
            float chillA = fx.chill != null ? fx.chill.color.a : 0f;
            if (fx.chill != null) fx.chill.gameObject.SetActive(true);

            float time = fx.badTime;
            for (float t = 0; t < time; t += Time.unscaledDeltaTime)
            {
                float k = t / time;
                // ひびは最初の2割で走り、後半で消える
                float grow = Mathf.Clamp01(k / 0.2f);
                float fade = k < 0.55f ? 1f : 1f - (k - 0.55f) / 0.45f;
                for (int i = 0; i < lines.Length; i++)
                {
                    lines[i].rectTransform.localScale = new Vector3(grow, 1, 1);
                    SetAlpha(lines[i], a0[i] * fade);
                }
                if (fx.chill != null)
                {
                    fx.chill.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.8f, 1.05f, k);
                    SetAlpha(fx.chill, chillA * Mathf.Sin(Mathf.Min(1f, k * 1.4f) * Mathf.PI));
                }
                yield return null;
            }
        }

        IEnumerator Taboo(ReactionFxView fx)
        {
            if (fx.dim == null) yield break;
            fx.dim.gameObject.SetActive(true);
            float a0 = fx.dim.color.a;
            // 舞台と立ち絵を揺らす
            var shakeTargets = new[] { stageLayer, charLayer };
            var basePos = new Vector2[shakeTargets.Length];
            for (int i = 0; i < shakeTargets.Length; i++) basePos[i] = shakeTargets[i].anchoredPosition;

            float time = fx.tabooTime;
            for (float t = 0; t < time; t += Time.unscaledDeltaTime)
            {
                float k = t / time;
                float a = k < 0.15f ? k / 0.15f : k < 0.6f ? 1f : 1f - (k - 0.6f) / 0.4f;
                SetAlpha(fx.dim, a0 * a);
                float s = k < 0.5f ? fx.shake * (1f - k / 0.5f) : 0f;
                var off = new Vector2(Random.Range(-s, s), Random.Range(-s, s) * 0.5f);
                for (int i = 0; i < shakeTargets.Length; i++) shakeTargets[i].anchoredPosition = basePos[i] + off;
                yield return null;
            }
            for (int i = 0; i < shakeTargets.Length; i++) shakeTargets[i].anchoredPosition = basePos[i];
        }

        static void SetAlpha(Graphic g, float a)
        {
            var c = g.color;
            c.a = Mathf.Clamp01(a);
            g.color = c;
        }
    }
}
