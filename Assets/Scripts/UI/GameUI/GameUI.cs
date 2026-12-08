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
    // このファイルは土台。各画面は GameUI.*.cs に分けてある。
    public partial class GameUI : MonoBehaviour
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

        void Update()
        {
            if (nextMark != null && nextMark.gameObject.activeSelf)
                nextMark.color = new Color(UIFactory.Dim.r, UIFactory.Dim.g, UIFactory.Dim.b, 0.4f + 0.6f * Mathf.PingPong(Time.unscaledTime * 1.5f, 1f));
        }
    }
}
