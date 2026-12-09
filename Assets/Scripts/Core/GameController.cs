using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using WGGA.Data;
using WGGA.UI;

namespace WGGA.Core
{
    // 再生ボタンを押すと自動で起動する。シーンに何も置かなくてよい。
    public class GameController : MonoBehaviour
    {
        // 読み込むシナリオ（Assets/Resources/Scenario/ 以下のファイル名、拡張子なし）
        public const string ScenarioPath = "Scenario/prologue";
        public const string ItemsPath = "Data/items";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (FindAnyObjectByType<GameController>() != null) return;
            var go = new GameObject("WGGA_Game");
            DontDestroyOnLoad(go);
            go.AddComponent<GameController>();
        }

        readonly Dictionary<string, ItemDef> items = new Dictionary<string, ItemDef>();

        void Start()
        {
            EnsureCamera();
            EnsureEventSystem();
            LoadItems();
            StartCoroutine(MainLoop());
        }

        IEnumerator MainLoop()
        {
            while (true)
            {
                var asset = Resources.Load<TextAsset>(ScenarioPath);
                if (asset == null)
                {
                    Debug.LogError("シナリオが見つかりません: Assets/Resources/" + ScenarioPath + ".json");
                    yield break;
                }
                var file = JsonUtility.FromJson<ScenarioFile>(asset.text);

                var state = new GameState();
                // シーンに GameScreen（プレハブ）を置いていればそれを使う。なければプレハブから出す。
                var sceneScreen = FindAnyObjectByType<GameScreenView>();
                var oldUi = GetComponent<GameUI>();
                if (oldUi != null)
                {
                    foreach (Transform child in transform)
                        if (sceneScreen == null || child != sceneScreen.transform) Destroy(child.gameObject);
                    Destroy(oldUi);
                    yield return null;
                    sceneScreen = FindAnyObjectByType<GameScreenView>();
                }
                var ui = gameObject.AddComponent<GameUI>();
                ScenarioRunner runner = null;
                ui.Build(state, id => runner != null ? runner.FindCharacter(id) : null, FindItem, sceneScreen);
                runner = new ScenarioRunner(file, state, ui);

                yield return ui.Title();
                yield return runner.Run();
            }
        }

        ItemDef FindItem(string id)
        {
            return id != null && items.TryGetValue(id, out var d) ? d : null;
        }

        void LoadItems()
        {
            var asset = Resources.Load<TextAsset>(ItemsPath);
            if (asset == null) return;
            var f = JsonUtility.FromJson<ItemFile>(asset.text);
            if (f.items == null) return;
            foreach (var it in f.items) items[it.id] = it;
        }

        static void EnsureCamera()
        {
            if (Camera.main != null) return;
            var cam = new GameObject("Main Camera").AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
        }

        static void EnsureEventSystem()
        {
            if (FindAnyObjectByType<EventSystem>() != null) return;
            var go = new GameObject("EventSystem");
            DontDestroyOnLoad(go);
            go.AddComponent<EventSystem>();
#if ENABLE_LEGACY_INPUT_MANAGER
            go.AddComponent<StandaloneInputModule>();
#else
            // 新しい Input System だけが有効な設定でも動くようにする
            var t = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            if (t != null) go.AddComponent(t);
            else Debug.LogError("UI入力モジュールが見つかりません。Project Settings > Player > Active Input Handling を Both にしてください。");
#endif
        }
    }
}
