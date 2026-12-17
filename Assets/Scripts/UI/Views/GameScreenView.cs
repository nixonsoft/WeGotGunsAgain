using UnityEngine;
using UnityEngine.UI;

namespace WGGA.UI
{
    // ゲーム画面の土台（プレハブ: Assets/Resources/UI/Screens/GameScreen.prefab）。
    // 位置や色、フォントはプレハブ上で自由に変えてよい。ここに入っている参照だけは切らないこと。
    public class GameScreenView : MonoBehaviour
    {
        [Header("舞台")]
        public RectTransform stageLayer;
        public Image background;
        public Image floor;          // 背景画像がないときの仮の床
        public Image leftShade;      // カウンセリング中に左側を暗くする
        public Text location;        // 左上の場所名
        public RectTransform characterLayer;
        public RectTransform talkPoint;
        public RectTransform counselPoint;
        public Button clickCatcher;  // 画面のどこを押しても会話が進む

        [Header("カウンセリング画面（新レイアウト）")]
        public GameObject counselRoot;
        public RectTransform meansTabs;   // 会話・アイテム・行動のタブを並べる場所
        public RectTransform meansList;   // 選択肢ボタンを並べる場所
        public ScrollRect logScroll;
        public RectTransform logContent;  // 吹き出しを並べる場所
        public Text logTitle;
        public Text logNext;
        public GameObject signalBox;
        public Text signalHead;
        public Text signalText;
        public Text turnHead;
        public Text turnText;
        public Text affectionText; // 好感度のテスト表示（CounselRules.ShowAffection が false なら出ない）
        public ChoiceDropZone dropZone; // 手段を落とす場所（立ち絵のあたり）

        [Header("ふつうの会話ウィンドウ")]
        public GameObject dialogueBox;
        public Text body;
        public Text next;
        public GameObject namePlate;
        public Text speaker;

        [Header("重ね順のレイヤー")]
        public RectTransform choiceLayer;
        public RectTransform menuLayer;
        public RectTransform modalLayer;
        public RectTransform cardLayer;
        public RectTransform fxLayer;    // 反応エフェクト（ReactionFx）を出す場所
        public RectTransform dragLayer;  // ドラッグ中の手段を出す場所（いちばん上）
    }
}
