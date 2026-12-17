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
    }
}
