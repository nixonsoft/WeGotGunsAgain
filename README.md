# We Got Guns Again

内戦下の日本、軍事高等学校のカウンセラー・理人が、戦地へ向かうことを拒む生徒と向き合うカウンセリング・シミュレーション。

いまは **序章を通しで遊べる試作版** です。立ち絵と背景は仮の図形で、素材を置けば自動で差し替わります。

## 開き方（Unity 6）

1. Unity Hub の「Add（追加）」→「Add project from disk」で、このフォルダを選ぶ。
2. エディタのバージョンが違うと言われたら、手元の Unity 6 を選んで開く（6000.0 以降ならどれでも動く想定です）。
3. 開いたら、そのまま再生ボタン（▶）を押す。シーンの準備はいりません。空のシーンでも自動でゲームが起動します。

Game ビューの解像度は 1920×1080（16:9）がおすすめです。

## 遊び方

- クリックで会話が進みます（文字送り中のクリックで全文表示）。
- 選択肢はクリックで選びます。
- 右上の「カルテ」「戦況」「持ち物」はいつでも開けます（序章の途中で使えるようになります）。
- 夜の SNS では、気になる投稿の「気になる」を押すと、理人の気づきがカルテに書き留められます。
- 生徒の数値（親密度など）は画面に出しません。確認したいときは Unity の Console に `[隠し数値]` として出ています。

序章の流れ: 朝刊「鬼神殉職」→ 助手と戦況報告・カルテ → カウンセリング室で真白と面談（選択肢2回・アイテム1回）→ 夜の SNS → カルテ → 配属の下書き（進路の提案）→ 序章 終。

## フォルダ構成

| 場所 | 中身 |
| --- | --- |
| `Assets/Resources/Scenario/prologue.json` | 序章のシナリオ（台詞・選択肢・分岐すべて） |
| `Assets/Resources/Data/items.json` | アイテムの定義 |
| `Assets/Resources/Art/` | 立ち絵・背景・タイトルロゴの置き場所 |
| `Assets/Resources/Fonts/` | フォントの置き場所 |
| `Assets/Scripts/` | ゲームの仕組み（会話・選択肢・カルテ・戦況・SNS など） |
| `Docs/scenario-format.md` | シナリオJSONの書き方 |

## 素材の差し替え

ファイル名を合わせて置くだけで差し替わります。置いていない物は仮の図形のままです。

| 素材 | 置き場所とファイル名 |
| --- | --- |
| 背景 | `Assets/Resources/Art/Backgrounds/<背景ID>.png`（`room_morning` `corridor` `counsel` `room_night`）。いま `counsel` と `room_night` は本番素材、`room_morning` と `corridor` は仮の図形 |
| 立ち絵 | `Assets/Resources/Art/Characters/<キャラID>.png`（`mashiro` `assistant` `julia` `riht`）。表情差分は `mashiro_smile.png` のように `_表情名` を付ける |
| タイトルロゴ | `Assets/Resources/Art/UI/title_logo.png` |
| フォント | `Assets/Resources/Fonts/` に .ttf か .otf を1つ |

背景は 1920×1080、立ち絵は背景を透過した縦長の PNG を想定しています。フォントを置かない場合は、PC に入っている日本語フォント（游ゴシック、メイリオ、ヒラギノなど）を使います。
