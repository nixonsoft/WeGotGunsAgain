using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using WGGA.Core;

namespace WGGA.EditorTools
{
    // エディタでの ▶ を分かりやすくする。
    //   ・どのシーンを開いていても、▶ を押すと Title シーンから始まる（メニュー WGGA で切り替えられる）
    //   ・プロジェクトを開いたとき、名前のない空のシーンなら Title シーンを開く
    [InitializeOnLoad]
    public static class PlayFromTitle
    {
        const string TitlePath = "Assets/Scenes/" + GameFlow.TitleScene + ".unity";
        const string PrefKey = "WGGA.PlayFromTitle";
        const string MenuPath = "WGGA/▶ はいつもタイトルから始める";

        static PlayFromTitle()
        {
            EditorApplication.delayCall += () =>
            {
                Apply();
                OpenTitleIfUntitled();
            };
        }

        static bool Enabled
        {
            get => EditorPrefs.GetBool(PrefKey, true);
            set => EditorPrefs.SetBool(PrefKey, value);
        }

        static void Apply()
        {
            var title = AssetDatabase.LoadAssetAtPath<SceneAsset>(TitlePath);
            EditorSceneManager.playModeStartScene = Enabled ? title : null;
        }

        static void OpenTitleIfUntitled()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (SessionState.GetBool("WGGA.OpenedTitle", false)) return;
            SessionState.SetBool("WGGA.OpenedTitle", true);
            var active = SceneManager.GetActiveScene();
            if (!string.IsNullOrEmpty(active.path) || active.isDirty || SceneManager.sceneCount > 1) return;
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(TitlePath) == null) return;
            EditorSceneManager.OpenScene(TitlePath);
        }

        [MenuItem(MenuPath, false, 20)]
        static void Toggle()
        {
            Enabled = !Enabled;
            Apply();
        }

        [MenuItem(MenuPath, true)]
        static bool ToggleValidate()
        {
            Menu.SetChecked(MenuPath, Enabled);
            return true;
        }
    }
}
