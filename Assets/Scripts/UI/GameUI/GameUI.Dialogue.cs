using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using WGGA.Core;
using WGGA.Data;

namespace WGGA.UI
{
    // 台詞欄と選択肢
    public partial class GameUI
    {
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
    }
}
