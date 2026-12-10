using System;

namespace WGGA.Data
{
    // シナリオJSONの型。JsonUtility で読むので、public フィールドと配列だけを使う。
    // 書き方の説明は Docs/scenario-format.md を参照。

    [Serializable]
    public class ScenarioFile
    {
        public string id;
        public string title;
        public BackgroundDef[] backgrounds;
        public CharacterDef[] characters;
        public Cmd[] commands;
    }

    [Serializable]
    public class BackgroundDef
    {
        public string id;
        public string name;   // 画面左上に出る場所名
        public string color;  // 背景色 (#RRGGBB)
        public string accent; // 床・窓などの帯の色 (#RRGGBB)
    }

    [Serializable]
    public class CharacterDef
    {
        public string id;
        public string name;      // 名前欄に出る名前
        public string bodyColor; // 服の色
        public string hairColor;
        public string skinColor;
        public bool longHair;
        public bool student;     // true ならカルテの対象になる
    }

    [Serializable]
    public class Cmd
    {
        public string op;          // 命令の種類
        public string id;          // label名 / 背景ID / アイテムID / unlock対象
        public string speaker;     // say: 話者のキャラID か 表示名。空なら地の文
        public string text;        // say などの本文
        public string target;      // show/hide/note/course の対象キャラID
        public string pos;         // show: left / center / right / high
        public string face;        // show: 表情差分の名前（今は未使用、将来の差分用）
        public string var;         // add/set/if/course の変数名
        public int value;          // add/set/if の値
        public string cmp;         // if: >= > <= < == !=
        public string jump;        // jump/if の飛び先ラベル
        public string defaultJump; // item: 使わなかった・反応のない品のときの飛び先
        public string title;       // chapter/doc/warReport/sns の見出し
        public string headline;    // doc: 新聞の大見出し / warReport: 今朝の新聞の見出し
        public string quote;       // warReport: 下に出す上官のひとこと
        public string quoteFrom;   // warReport: そのひとことの主（例: 大佐より）
        public int need;           // counselStart: 必要ポイント（0なら回数×4/6）/ dayEnd: 1人あたりの必要ポイント（0なら4×人数）
        public string[] lines;     // doc/warReport の本文行
        public Option[] options;   // choice / course の選択肢
        public ItemReaction[] items; // item: 品ごとの反応
        public Post[] posts;       // sns の投稿
        public FrontSet[] fronts;  // war: 戦線の状況を変える
        public TextVariant[] variants; // say: 条件で台詞を差し替える（上から順に最初に合ったもの）
    }

    [Serializable]
    public class TextVariant
    {
        public string var;
        public string cmp;
        public int value;
        public string text;
    }

    [Serializable]
    public class Option
    {
        public string text;
        public string desc;   // course の説明文
        public string value;  // course で保存する値
        public string jump;
        public Effect[] effects;

        // ── カウンセリング画面（counselStart〜counselEnd の間の choice）で使う ──
        public string tab;    // 手段のどのタブに出すか: talk（会話・既定）/ item（アイテム）/ act（行動）
        public string hint;   // ボタン右の小さな補足
        public string item;   // tab が item のとき、対応するアイテムID（持ち物の欄と結びつける）
        public string log;    // 会話履歴に残す文。省くと text から自動で作る。"-" で残さない
        public string signal; // 選んだあとの「いまの様子」

        // ── ポイント（2026-12-09 仕様）。+1 / 0 / -1 ──
        public int student;   // 生徒への好感度（counselStart 〜 counselEnd の間だけ数える）
        public int assistant; // 助手への好感度
        public bool taboo;    // 禁忌肢（生徒ポイントを書いていなければ -1 として数える）

        // ── 進路の提案（course）で使う ──
        public string note;      // 選んだときに出す「理人の考え」
        public string voiceFrom; // 横に出す声の主（例: 助手のひとこと）
        public string voice;     // その声
    }

    [Serializable]
    public class Effect
    {
        public string var;
        public int add;
    }

    [Serializable]
    public class ItemReaction
    {
        public string item;   // アイテムID。"*" で「その他すべて」
        public string jump;
        public bool consume;  // true なら使うと無くなる
        public Effect[] effects;
    }

    [Serializable]
    public class Post
    {
        public string author;
        public string handle;
        public string text;
        public string photo;      // 写真の説明（仮の図形の上に出す）
        public string photoColor; // 写真の色 (#RRGGBB)
        public string noteTarget; // 「気になる」を押すとカルテに書く対象
        public string noteText;   // そのとき理人が書き留める言葉
    }

    [Serializable]
    public class FrontSet
    {
        public string front;  // front / support / defense
        public string status; // 優勢 / 拮抗 / 苦戦 / 危機
        public string trend;    // 例: 悪化している / 変わらず / 持ち直している（省くと前の値のまま）
        public string report;   // 戦況報告に出す一文
        public string students; // 例: 4名が出陣中
        public string wanted;   // 求める人材
    }

    [Serializable]
    public class ItemFile
    {
        public ItemDef[] items;
    }

    [Serializable]
    public class ItemDef
    {
        public string id;
        public string name;
        public string kind; // 交流 / 記録 / 記憶の品 / 薬
        public string desc;
        public string unlockVar;   // この変数が unlockValue 以上になるまで使えない（空なら最初から使える）
        public int unlockValue;    // 0 のときは 1 として扱う
        public string lockedText;  // 使えない間に出す言葉
    }
}
