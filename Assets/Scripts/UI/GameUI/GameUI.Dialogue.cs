using System.Collections;
using UnityEngine;
using WGGA.Data;

namespace WGGA.UI
{
    public partial class GameUI
    {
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
    }
}
