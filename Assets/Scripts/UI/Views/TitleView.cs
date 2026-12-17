using UnityEngine;
using UnityEngine.UI;

namespace WGGA.UI
{
    // タイトル画面。プレハブ: Assets/Resources/UI/Screens/TitleScreen.prefab
    public class TitleView : MonoBehaviour
    {
        public Image background;  // Art/UI/title_bg.png があれば使う（なければカウンセリング室の背景）
        public Image shade;       // 左から右へ消える暗がり（ゲーム中にグラデーション画像を当てる）
        public Image logo;        // Art/UI/title_logo.png があれば文字の代わりに出す
        public Text titleText;
        public Button startButton;
        public Button continueButton;
        public Button recordButton;
        public Button settingsButton;
        public Button quitButton;
    }
}
