# シナリオJSONの書き方

シナリオは `Assets/Resources/Scenario/` の JSON です。上から順に `commands` の命令を実行します。Unity を開いたまま JSON を書き換えて、もう一度再生すれば反映されます。

## ファイルの形

```json
{
  "id": "prologue",
  "title": "第1章　ベランダの真白",
  "backgrounds": [ { "id": "counsel", "name": "カウンセリング室　夕方", "color": "#8a6a52", "accent": "#4e3c30" } ],
  "characters":  [ { "id": "mashiro", "name": "真白", "bodyColor": "#1f2a44", "hairColor": "#141416", "skinColor": "#f0dccb", "longHair": true, "student": true } ],
  "commands": [ ... ]
}
```

`color` などの色は、画像素材がないときの仮の図形に使います。

## 命令の一覧

| op | 書き方の例 | 内容 |
| --- | --- | --- |
| `chapter` | `{"op":"chapter","title":"第1章　ベランダの真白","text":"副題"}` | 黒い章扉を出す |
| `bg` | `{"op":"bg","id":"counsel"}` | 背景を変える |
| `show` | `{"op":"show","target":"mashiro","pos":"center","face":"smile"}` | 立ち絵を出す。`pos` は `left` `center` `right` `high`（見上げる位置）。`face` は表情差分の画像名 |
| `hide` | `{"op":"hide","target":"mashiro"}` | 立ち絵を消す。`target` を省くと全員 |
| `say` | `{"op":"say","speaker":"mashiro","text":"……"}` | 台詞。`speaker` はキャラIDか表示名（`"理人"`など）。省くと地の文。`variants` で口調を変えられる（下の例） |
| `choice` | 下の例 | 選択肢 |
| `label` | `{"op":"label","id":"c1_end"}` | 飛び先の目印 |
| `jump` | `{"op":"jump","jump":"c1_end"}` | ラベルへ飛ぶ |
| `set` / `add` | `{"op":"add","var":"mashiro_trust","value":5}` | 隠し数値を変える（画面には出ない） |
| `if` | `{"op":"if","var":"mashiro_trust","cmp":">=","value":10,"jump":"open"}` | 条件が合えば飛ぶ。`cmp` は `>=` `>` `<=` `<` `==` `!=` |
| `give` | `{"op":"give","id":"cards"}` | アイテムを持たせる |
| `item` | 下の例 | アイテムを使う場面 |
| `unlock` | `{"op":"unlock","id":"karte"}` | 右上のメニューを出す。`karte` `war` `items` |
| `note` | `{"op":"note","target":"mashiro","text":"……"}` | カルテに理人の気づきを書く |
| `karte` | `{"op":"karte"}` | カルテを開く（閉じるまで待つ） |
| `war` | `{"op":"war","fronts":[{"front":"front","status":"苦戦","trend":"悪化している","report":"……","students":"4名が出陣中","wanted":"恐れずに先頭へ立てる者"}]}` | 戦線の状況を変える。`front` `support` `defense`、`優勢` `拮抗` `苦戦` `危機`。`trend` `report` `students` `wanted` は省略可（書かなければ前の値のまま） |
| `warReport` | `{"op":"warReport","title":"戦況報告　12月3日 朝","headline":"北部戦線、政府軍またも後退","quote":"「……」","quoteFrom":"大佐より","lines":["……"]}` | 戦況報告を開く（3列の画面）。`title` の全角スペースの後ろは見出しの上に小さく出る。`headline`（今朝の新聞）・`quote`・`lines` は省略可 |
| `counselStart` | `{"op":"counselStart","target":"mashiro","title":"第1章　カウンセリング室","text":"煙草を吸っている","value":3}` | カウンセリング画面（新レイアウト）に切り替える。`text` は最初の「いまの様子」、`value` は働きかけの回数（0で非表示） |
| `counselEnd` | `{"op":"counselEnd"}` | ふつうの会話画面に戻す |
| `signal` | `{"op":"signal","text":"窓の外を見たまま、黙っている"}` | 「いまの様子」を書き換える（カウンセリング画面のとき） |
| `dayEnd` | `{"op":"dayEnd","jump":"rebellion_end"}` | その日の判定。面談の合計ポイントが「人数×4」（`need` で1人あたりを変更可）に届かないと戦況が悪化し、届かない日が続くと `jump` へ飛ぶ（謀反エンド） |
| `doc` | `{"op":"doc","title":"帝都日報","headline":"「鬼神」殉職","lines":["……"]}` | 新聞・書類を開く |
| `sns` | 下の例 | SNS を開く |
| `course` | 下の例 | 進路の提案 |
| `ifCourse` | `{"op":"ifCourse","var":"course_mashiro","text":"front","jump":"cr_front"}` | 進路の提案で選んだ値で飛ぶ |
| `end` | `{"op":"end","title":"第1章　終","text":"第2章へ続く"}` | シナリオを終え、Ending シーンに title と text を出す（「タイトルへ」で戻る） |

### choice

```json
{"op":"choice","options":[
  {"text":"「煙草は校則違反だ」","jump":"c1_scold","effects":[{"var":"mashiro_trust","add":-10}]},
  {"text":"「……一本、吸い終わるまで待つよ」","jump":"c1_wait"}
]}
```

### カウンセリング画面（counselStart 〜 counselEnd）

この間は、台詞は左下の「今日の会話」に吹き出しで積み上がり（理人は右、ほかは左、地の文は中央）、選択肢は左上の「手段」に出ます。選択肢には次の欄を足せます（どれも省略可）。

```json
{"op":"choice","options":[
  {"text":"「眠れているか」","jump":"t1"},
  {"text":"（黙って、続きを待つ）","jump":"t2","hint":"会話"},
  {"text":"窓を開ける","tab":"act","jump":"a1","signal":"目を閉じて、風を吸った"},
  {"text":"トランプを出す","tab":"item","item":"cards","jump":"i1"}
]}
```

| 欄 | 内容 |
| --- | --- |
| `tab` | `talk`（会話・既定）/ `item`（アイテム）/ `act`（行動）。どのタブに出すか |
| `hint` | ボタン右の小さな補足（省くとタブ名） |
| `item` | `tab` が `item` のときのアイテムID。アイテムのタブには、反応を書いていない持ち物もロック理由つきで並ぶ |
| `signal` | 選んだあとの「いまの様子」 |
| `log` | 会話履歴に残す文。省くと `text` から作る（「」は理人の吹き出し、（）は地の文）。`"-"` で残さない |

選ぶたびに「このコマ」の残り回数が1つ減ります。

### ポイントと好感度（2026-12-09 仕様）

選択肢には生徒と助手へのポイント（+1 / 0 / -1）を付けます。3択のうち1つは禁忌肢にします。

```json
{"op":"choice","options":[
  {"text":"「……一本、吸い終わるまで待つよ」","jump":"a","student":1,"assistant":1},
  {"text":"「元気そうだな。安心した」","jump":"b","student":0,"assistant":0},
  {"text":"「煙草は校則違反だ。消しなさい」","jump":"c","student":-1,"assistant":-1,"taboo":true}
]}
```

| 欄 | 内容 |
| --- | --- |
| `student` | 生徒への好感度。`counselStart` 〜 `counselEnd` の間だけ、その面談の生徒（`target`）に入る |
| `assistant` | 助手への好感度 |
| `taboo` | 禁忌肢。`student` を書いていなければ -1 として数える |

カウンセリング画面では、選んだときの反応エフェクトもこの欄で決まります（手段を立ち絵へドラッグしても、クリックしても出る）: `student` が +1 なら金の光、0 なら白い波紋、-1 なら青灰の光とひび、`taboo` なら暗転と揺れ。

判定（値は `Assets/Scripts/Core/CounselRules.cs` で変えられます）:
- 面談ごと: 6回選ぶ想定で 4ポイント未満なら戦況が1段階悪化。回数が違う面談は同じ割合で決める（3回なら2）。`counselStart` に `"need":4` で直接指定、`"id":"support"` で悪化させる戦線を指定（省くと前線）。
- 1日ごと: `dayEnd` で判定。1章＝1日なので、章の終わり（`end` の前）に置く。謀反エンドはまだ未実装（`jump` を書かなければ飛ばない）。
- 好感度はテストのため画面右上と会話履歴に表示中。`CounselRules.ShowAffection = false` で消えます。

### course の追加欄

`title` は見出しの上の小さな文字。選択肢には `note`（選んだときの「理人の考え」。省くと `desc`）、`voiceFrom` と `voice`（横に出る声。例: 助手のひとこと）を足せます。左には、カルテに書いた対象生徒の気づきが「見抜けたこと」として出ます。

### say の口調の変化（variants）

```json
{"op":"say","speaker":"mashiro","text":"……はい。では、また来ます。","variants":[
  {"var":"mashiro_trust","cmp":">=","value":40,"text":"じゃ、また来るね。先生。"},
  {"var":"mashiro_trust","cmp":">=","value":20,"text":"……ふふ。じゃあ、また来ますね。"}
]}
```

上から順に見て、最初に条件が合った台詞を使います。合わなければ `text`。信頼が高い順に書いてください。真白は序盤は敬語で、信頼が育つにつれて崩れていく想定です。

### item

```json
{"op":"item","text":"真白に何か渡してみる？","defaultJump":"i_none","items":[
  {"item":"cards","jump":"i_cards","effects":[{"var":"mashiro_trust","add":10}],"consume":false},
  {"item":"*","jump":"i_other"}
]}
```

`"*"` はその他すべての品。使わなかったときと、反応を書いていない品は `defaultJump` へ飛びます。アイテム自体は `Assets/Resources/Data/items.json` で定義します。

### アイテムのロック

`items.json` の品に `unlockVar` を書くと、その変数が `unlockValue` 以上になるまで使えません（持ち物には出ますが、`lockedText` の言葉が出て選べません）。中盤で信頼が育ったら、シナリオ側で解放します。

```json
{"op":"if","var":"mashiro_trust","cmp":">=","value":40,"jump":"open_cards"},
...
{"op":"label","id":"open_cards"},
{"op":"set","var":"unlock_cards","value":1}
```

第1章の冒頭では、トランプ・食事券・検査票の3つともロックしたままです。

### sns

```json
{"op":"sns","title":"SNS　夜","posts":[
  {"author":"真白","handle":"@mashiro_aplus","text":"……","photo":"夕焼けのベランダ","photoColor":"#c27448",
   "noteTarget":"mashiro","noteText":"「気になる」を押したときにカルテへ書く言葉"}
]}
```

### course

```json
{"op":"course","target":"mashiro","var":"course_mashiro","text":"説明文","options":[
  {"text":"前線（敵拠点制圧）","value":"front","desc":"補足"},
  {"text":"除隊","value":"discharge","desc":"補足"}
]}
```

画面の上に3つの戦線の状況が出ます。選んだ `value` が `var` に記録されます。

## 第1章の冒頭で使っている隠し数値（仮）

| 名前 | 意味 |
| --- | --- |
| `mashiro_trust` | 真白の親密度（20以上で別れ際の口調が少しやわらぐ） |
| `mashiro_mine` | 真白の地雷（煙草を咎める）を踏んだ回数 |
| `mashiro_mask` | 真白の明るさを額面どおりに受け取った回数 |
| `assistant_trust` | 助手からの信頼度 |
| `unlock_cards` `unlock_meal` `unlock_report` | アイテムの解放（第1章の冒頭ではすべて0） |
