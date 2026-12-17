# We Got Guns Again

内戦下の日本、軍事高等学校のカウンセラー・理人が、戦地へ向かうことを拒む生徒と向き合うカウンセリング・シミュレーション。

いまは **第1章の冒頭（旧・序章）を通しで遊べる試作版** です。立ち絵と背景は仮の図形で、素材を置けば自動で差し替わります。

## 開き方（Unity 6）

1. Unity Hub の「Add（追加）」→「Add project from disk」で、このフォルダを選ぶ。
2. エディタのバージョンが違うと言われたら、手元の Unity 6 を選んで開く（6000.0 以降ならどれでも動く想定です）。
3. 再生ボタン（▶）を押す。どのシーンを開いていても Title シーンから始まります。
   - プロジェクトを開いたときに空のシーン（Untitled）だった場合は、自動で `Assets/Scenes/Title.unity` が開きます。
   - 会話から直接試したいときは、メニュー **WGGA > ▶ はいつもタイトルから始める** のチェックを外し、`Game.unity` を開いて ▶。
   - シーンがまだないときは、先にメニュー **WGGA > UIプレハブとシーンを作る（足りない物だけ）** を押す。

Game ビューの解像度は 1920×1080（16:9）がおすすめです。

## UIの作り方（シーンとプレハブ）

画面はシーンとプレハブでできていて、Unity エディタ上で編集できます。

| シーン（`Assets/Scenes/`） | 中身 |
| --- | --- |
| `Title.unity` | タイトル画面。Canvas > TitleScreen と、ボタンをつなぐ TitleController |
| `Game.unity` | 会話画面（メニューや別画面を含む）。GameScreen と、シナリオを流す Game（GameController・GameUI） |
| `Ending.unity` | エンディング。Canvas > EndingScreen と EndingController |

流れは Title →（はじめから）→ Game →（シナリオの `end`）→ Ending →（タイトルへ）→ Title です。

1. メニュー **WGGA > UIプレハブとシーンを作る（足りない物だけ）** を押すと、足りないプレハブとシーンができます。
2. 見た目を変えたいときは、プレハブを開いて位置・色・フォント・大きさを直して保存。次の ▶ から反映されます。
3. シーンに物を足すときは、シーンを開いて置くだけです（例: タイトルに効果音の再生役を足す）。

| プレハブ（`Assets/Resources/UI/`。シーンに置く3つは `Screens/`、ゲーム中に呼び出す画面は `Popups/`、部品は `Parts/`） | 中身 |
| --- | --- |
| `GameScreen` | ゲーム画面の土台（背景・立ち絵・会話ウィンドウ・カウンセリング画面・メニュー・ドロップ先） |
| `TitleScreen` `EndingScreen` | タイトル・エンディング |
| `ChapterCard` | 章扉と結果カード（黒地に題） |
| `WarReportScreen` `CourseScreen` `ItemScreen` | 戦況報告・進路の提案・所持品 |
| `DocumentModal` `KarteModal` `SnsModal` | 新聞・カルテ・SNS の小窓 |
| `Parts/BubbleThem` `BubbleRihito` `LogNote` | 会話履歴の吹き出し（相手・理人・地の文） |
| `Parts/MeansTab` `MeansButton` | 手段のタブと選択肢（MeansButton はドラッグできる） |
| `Parts/ReactionFx` | 選択肢を渡したときの反応エフェクト |
| `Parts/SnsPost` `KarteEntry` `ChoiceButton` `MenuButton` `CourseCard` `ItemSlot` `ItemTab` | そのほかの部品 |

注意:
- 各プレハブの一番上に付いている `〜View` コンポーネントの参照（Inspector の欄）は切らないでください。コードはそこを通して文字や色を入れます。子の名前や並びは変えて大丈夫です。
- **WGGA > UIプレハブを作り直す（上書き）** と **WGGA > シーンを作り直す** は、エディタで加えた変更を消して最初の形に戻します。
- プレハブとシーンを共有するときは、`.meta` ファイルも一緒にコミットしてください（ないと他の人の環境で参照が切れます）。
- 立ち絵・背景はシナリオに合わせてゲーム中に置きます（素材は `Assets/Resources/Art/`）。

## 遊び方

- クリックで会話が進みます（文字送り中のクリックで全文表示）。
- カウンセリング室では、左上の「手段」（会話・アイテム・行動）から働きかけ、左下に今日の会話が残ります。右上に「いまの様子」と、このコマであと何回働きかけられるかが出ます。
- 選択肢はクリックで選ぶか、手段を右の立ち絵へドラッグして離します（UI案「9.」）。選ぶと相手の反応がエフェクトで出ます。
  - 良い = 金の光、中立 = 白い波紋、悪い = 青灰の光とひび、禁忌肢 = 暗転と揺れ（赤と緑は使っていません）
  - どれになるかは選択肢の生徒ポイント（+1 / 0 / -1、禁忌肢）で決まります。
- 右上の「カルテ」「戦況」「持ち物」はいつでも開けます（第1章の途中で使えるようになります）。
- アイテムは信頼が育つまでロックされています（第1章の冒頭では持ち物を見るだけ）。
- 夜の SNS では、気になる投稿の「気になる」を押すと、理人の気づきがカルテに書き留められます。
- 生徒の数値（親密度など）は画面に出しません。確認したいときは Unity の Console に `[隠し数値]` として出ています。

第1章冒頭の流れ: 朝刊「鬼神殉職」→ 助手と戦況報告・カルテ → カウンセリング室で真白と面談（選択肢3回）→ 夜の SNS → カルテ → 配属の下書き（進路の提案）→ 試作版はここまで。

## フォルダ構成

| 場所 | 中身 |
| --- | --- |
| `Assets/Resources/Scenario/prologue.json` | 第1章冒頭のシナリオ（台詞・選択肢・分岐すべて。ファイル名は旧・序章のまま） |
| `Assets/Resources/Data/items.json` | アイテムの定義 |
| `Assets/Resources/Art/` | 立ち絵・背景・タイトルロゴの置き場所 |
| `Assets/Resources/Fonts/` | フォントの置き場所 |
| `Assets/Scripts/` | ゲームの仕組み（会話・選択肢・カルテ・戦況・SNS など） |
| `Docs/scenario-format.md` | シナリオJSONの書き方 |

## 素材の差し替え

ファイル名を合わせて置くだけで差し替わります。置いていない物は仮の図形のままです。

| 素材 | 置き場所とファイル名 |
| --- | --- |
| 背景 | `Assets/Resources/Art/Backgrounds/<背景ID>.png`（`room_morning` `corridor` `counsel` `room_night`）。4枚とも本番素材が入っています |
| 立ち絵 | `Assets/Resources/Art/Characters/<キャラID>.png`（`mashiro` `assistant` `julia` `riht`）。表情差分は `mashiro_smile.png` のように `_表情名` を付ける |
| タイトルロゴ | `Assets/Resources/Art/UI/title_logo.png` |
| フォント | `Assets/Resources/Fonts/` に .ttf か .otf を1つ |

背景は 1920×1080、立ち絵は背景を透過した縦長の PNG を想定しています。フォントを置かない場合は、PC に入っている日本語フォント（游ゴシック、メイリオ、ヒラギノなど）を使います。
