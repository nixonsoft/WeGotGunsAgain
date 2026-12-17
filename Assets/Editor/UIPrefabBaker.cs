using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using WGGA.Core;
using WGGA.UI;

namespace WGGA.EditorTools
{
    // メニュー「WGGA」から、UIのプレハブと3つのシーン（Title / Game / Ending）を作る。
    //   ・プレハブは Assets/Resources/UI/（画面は UI/Screens/、呼び出す画面は UI/Popups/、部品は UI/Parts/）。できたプレハブはエディタで自由に直してよい。
    //   ・シーンは Assets/Scenes/。どのシーンもプレハブを置いただけの形で、中身はエディタで直せる。
    //       Title  : カメラ・EventSystem・Canvas > TitleScreen・TitleController
    //       Game   : カメラ・EventSystem・GameScreen・Game（GameController と GameUI）
    //       Ending : カメラ・EventSystem・Canvas > EndingScreen・EndingController
    //   ・コマンドラインから作るとき: Unity -batchmode -quit -projectPath <場所> -executeMethod WGGA.EditorTools.UIPrefabBaker.BatchBuildAll
    public static class UIPrefabBaker
    {
        const string Dir = "Assets/Resources/UI";
        const string SceneDir = "Assets/Scenes";
        static readonly string[] SceneNames = { GameFlow.TitleScene, GameFlow.GameScene, GameFlow.EndingScene };

        static string ScenePath(string name) { return $"{SceneDir}/{name}.unity"; }

        [MenuItem("WGGA/UIプレハブとシーンを作る（足りない物だけ）", false, 1)]
        static void BakeMissing()
        {
            int made = Bake(false);
            var missing = new List<string>();
            foreach (var n in SceneNames)
                if (!File.Exists(ScenePath(n))) missing.Add(n);
            if (missing.Count > 0 && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) missing.Clear();
            foreach (var n in missing) CreateScene(n);
            UpdateBuildScenes();
            if (missing.Count > 0) EditorSceneManager.OpenScene(ScenePath(GameFlow.TitleScene));
            EditorUtility.DisplayDialog("WGGA", $"プレハブを {made} 個作りました。" + (missing.Count > 0 ? $"\nシーン {string.Join("・", missing)} も作りました。" : ""), "OK");
        }

        [MenuItem("WGGA/UIプレハブを作り直す（上書き）", false, 2)]
        static void BakeAll()
        {
            if (!EditorUtility.DisplayDialog("UIプレハブを作り直す",
                    "Assets/Resources/UI のプレハブをすべて最初の形で上書きします。\nエディタでプレハブに加えた変更は消えます。よろしいですか？",
                    "上書きする", "やめる"))
                return;
            int made = Bake(true);
            EditorUtility.DisplayDialog("WGGA", $"プレハブを {made} 個作り直しました。", "OK");
        }

        [MenuItem("WGGA/シーンを作り直す（Title・Game・Ending）", false, 3)]
        static void RebuildScenes()
        {
            if (!EditorUtility.DisplayDialog("シーンを作り直す",
                    "Assets/Scenes の Title・Game・Ending を作り直します。シーンに加えた変更は消えます。よろしいですか？", "作り直す", "やめる"))
                return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Bake(false);
            foreach (var n in SceneNames) CreateScene(n);
            UpdateBuildScenes();
            EditorSceneManager.OpenScene(ScenePath(GameFlow.TitleScene));
        }

        // コマンドライン用。プレハブとシーンをすべて作り直す（確認なし）。
        public static void BatchBuildAll()
        {
            int made = Bake(true);
            foreach (var n in SceneNames) CreateScene(n);
            UpdateBuildScenes();
            AssetDatabase.SaveAssets();
            Debug.Log($"[WGGA] プレハブ {made} 個とシーン {SceneNames.Length} つを作りました。");
        }

        static int Bake(bool overwrite)
        {
            UIFactory.InitForBake();
            int made = 0;
            foreach (var (path, build) in UIBuilder.All)
            {
                string file = $"{Dir}/{path}.prefab";
                if (!overwrite && File.Exists(file)) continue;
                Directory.CreateDirectory(Path.GetDirectoryName(file));
                var view = build(null);
                var go = view.gameObject;
                go.name = Path.GetFileName(path);
                PrefabUtility.SaveAsPrefabAsset(go, file);
                Object.DestroyImmediate(go);
                made++;
            }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return made;
        }

        static GameObject LoadPrefab(string path)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{Dir}/{path}.prefab");
            if (prefab == null) Debug.LogError($"プレハブ {Dir}/{path}.prefab がありません。");
            return prefab;
        }

        static T PlacePrefab<T>(string path, Scene scene, Transform parent) where T : Component
        {
            var prefab = LoadPrefab(path);
            if (prefab == null) return null;
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            if (parent != null) inst.transform.SetParent(parent, false);
            return inst.GetComponent<T>();
        }

        static void CreateScene(string name)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            AddCamera();
            AddEventSystem();

            if (name == GameFlow.TitleScene)
            {
                var canvas = UIBuilder.BuildCanvas("Canvas");
                var view = PlacePrefab<TitleView>(UIBuilder.TitleScreen, scene, canvas);
                var c = new GameObject("Title").AddComponent<TitleController>();
                c.view = view;
            }
            else if (name == GameFlow.GameScene)
            {
                var screen = PlacePrefab<GameScreenView>(UIBuilder.GameScreen, scene, null);
                var go = new GameObject("Game");
                var ui = go.AddComponent<GameUI>();
                var c = go.AddComponent<GameController>();
                c.screen = screen;
                c.ui = ui;
            }
            else if (name == GameFlow.EndingScene)
            {
                var canvas = UIBuilder.BuildCanvas("Canvas");
                var view = PlacePrefab<EndingView>(UIBuilder.EndingScreen, scene, canvas);
                var c = new GameObject("Ending").AddComponent<EndingController>();
                c.view = view;
            }

            Directory.CreateDirectory(SceneDir);
            EditorSceneManager.SaveScene(scene, ScenePath(name));
        }

        static void AddCamera()
        {
            var cam = new GameObject("Main Camera").AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.orthographic = true;
        }

        static void AddEventSystem()
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
#if ENABLE_LEGACY_INPUT_MANAGER
            es.AddComponent<StandaloneInputModule>();
#else
            // 新しい Input System だけが有効な設定でも動くようにする
            var t = System.Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            if (t != null) es.AddComponent(t);
            else Debug.LogError("UI入力モジュールが見つかりません。Project Settings > Player > Active Input Handling を Both にしてください。");
#endif
        }

        // ビルドのシーン一覧を Title → Game → Ending の順にする（ほかのシーンは後ろに残す）
        static void UpdateBuildScenes()
        {
            var ours = new List<EditorBuildSettingsScene>();
            foreach (var n in SceneNames)
                if (File.Exists(ScenePath(n))) ours.Add(new EditorBuildSettingsScene(ScenePath(n), true));
            var rest = new List<EditorBuildSettingsScene>();
            foreach (var s in EditorBuildSettings.scenes)
                if (!ours.Exists(o => o.path == s.path)) rest.Add(s);
            ours.AddRange(rest);
            EditorBuildSettings.scenes = ours.ToArray();
        }
    }
}
