using UnityEngine;
using UnityEngine.SceneManagement;

namespace WGGA.Core
{
    // シーンの行き来（Title → Game → Ending → Title）。
    // シーンは Assets/Scenes/ の Title / Game / Ending。Build Profiles（Build Settings）のシーン一覧に入っている必要がある
    // （メニュー WGGA > UIプレハブとシーンを作る で自動で入る）。
    public static class GameFlow
    {
        public const string TitleScene = "Title";
        public const string GameScene = "Game";
        public const string EndingScene = "Ending";

        // Ending シーンに渡す中身（シナリオの end 命令の title と text）
        public static string EndingTitle;
        public static string EndingText;

        public static void ToTitle() { Load(TitleScene); }

        public static void NewGame()
        {
            EndingTitle = EndingText = null;
            Load(GameScene);
        }

        public static void ToEnding(string title, string text)
        {
            EndingTitle = title;
            EndingText = text;
            Load(EndingScene);
        }

        static void Load(string scene)
        {
            if (!Application.CanStreamedLevelBeLoaded(scene))
            {
                Debug.LogError($"シーン {scene} がビルドの一覧にありません。メニュー WGGA > UIプレハブとシーンを作る を実行するか、Build Profiles に Assets/Scenes/{scene}.unity を足してください。");
                return;
            }
            SceneManager.LoadScene(scene);
        }

        public static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
