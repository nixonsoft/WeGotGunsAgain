using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using WGGA.Core;
using WGGA.UI;

namespace WGGA.EditorTools
{
    // メニュー「WGGA」から、UIのプレハブとゲーム用シーンを作る。
    //   ・プレハブは Assets/Resources/UI/（パーツは UI/Parts/）に保存される。
    //   ・できたプレハブはエディタで自由に直してよい。ゲームはプレハブの見た目を使う。
    //   ・シーンは Assets/Scenes/Game.unity。カメラ・EventSystem・WGGA_Game・GameScreen が入る。
    public static class UIPrefabBaker
    {
        const string Dir = "Assets/Resources/UI";
        const string ScenePath = "Assets/Scenes/Game.unity";

        [MenuItem("WGGA/UIプレハブとシーンを作る（足りない物だけ）", false, 1)]
        static void BakeMissing()
        {
            int made = Bake(false);
            bool scene = !File.Exists(ScenePath) && CreateScene();
            EditorUtility.DisplayDialog("WGGA", $"プレハブを {made} 個作りました。" + (scene ? "\nシーン Game.unity も作りました。" : ""), "OK");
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

        [MenuItem("WGGA/ゲーム用シーンを作り直す", false, 3)]
        static void RebuildScene()
        {
            if (File.Exists(ScenePath) && !EditorUtility.DisplayDialog("シーンを作り直す",
                    ScenePath + " を作り直します。シーンに加えた変更は消えます。よろしいですか？", "作り直す", "やめる"))
                return;
            Bake(false);
            CreateScene();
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

        static bool CreateScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return false;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cam = new GameObject("Main Camera").AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            cam.orthographic = true;

            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
#if ENABLE_LEGACY_INPUT_MANAGER
            es.AddComponent<StandaloneInputModule>();
#else
            var t = System.Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            if (t != null) es.AddComponent(t);
#endif

            var game = new GameObject("WGGA_Game");
            game.AddComponent<GameController>();
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{Dir}/{UIBuilder.GameScreen}.prefab");
            if (prefab != null)
            {
                var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
                inst.transform.SetParent(game.transform, false);
            }

            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            EditorSceneManager.SaveScene(scene, ScenePath);

            // ビルドに入れるシーンの先頭にする
            var list = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            list.RemoveAll(s => s.path == ScenePath);
            list.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = list.ToArray();
            return true;
        }
    }
}
