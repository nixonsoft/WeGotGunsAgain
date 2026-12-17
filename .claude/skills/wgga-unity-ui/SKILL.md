---
name: wgga-unity-ui
description: We Got Guns Again の Unity の画面（プレハブ・シーン・GameUI のコード）を作る・直すとき、または変更をpushしてPRを出すときに使う。プレハブの作り方、コードの置き場所、共有の手順。
---

# We Got Guns Again の画面づくり

会話は日本語で行う。エンジンは Unity 6（チームの環境は 6000.2.7f2）。動作確認は各自のPCで行う。

## 方針

UI はシーン（.unity）とプレハブ（.prefab）で作り、Unity エディタ上で編集できる形にする（チームの方針）。コードは、プレハブに文字や色を入れて、押されたボタンに反応するだけにする。

- シーンは3つだけ: **Title**（タイトル）・**Game**（会話画面。メニューや別画面を含む）・**Ending**（エンディング）。画面を増やすときは、新しいシーンではなく Game の中のプレハブとして足す。
- 部品はすべてプレハブにする。コードの中だけで見た目を組み立てない。
- 実行時に GameObject をまるごと作る作り（DontDestroyOnLoad の常駐オブジェクトなど）は使わない。シーンに置いた物を使う。
- 作業は基本 `main` に向けて行う。`refactor/split-gameui` はチームメンバーのブランチなので触らない。

## 場所

| 何 | どこ |
| --- | --- |
| シーン | `Assets/Scenes/Title.unity` `Game.unity` `Ending.unity` |
| シーンの切り替え | `Assets/Scripts/Core/GameFlow.cs`（Title → Game → Ending → Title） |
| 各シーンの進行役 | `TitleController` / `GameController`（＋`GameUI`）/ `EndingController`（`Assets/Scripts/Core/`） |
| 画面のプレハブ | `Assets/Resources/UI/Screens/`（シーンに置く：GameScreen・TitleScreen・EndingScreen）・`Assets/Resources/UI/Popups/`（ゲーム中に呼び出す：ChapterCard・WarReportScreen・CourseScreen・ItemScreen・DocumentModal・KarteModal・SnsModal） |
| 部品のプレハブ | `Assets/Resources/UI/Parts/`（吹き出し・ボタン・カード・SNS投稿・カルテ欄・反応エフェクトなど） |
| ドラッグ＆ドロップ | `Views/ChoiceDrag.cs`（MeansButton に付く）・`Views/ChoiceDropZone.cs`（GameScreen の Counsel > DropZone）・`GameUI/GameUI.Reaction.cs`（反応エフェクト） |
| 文字・パネルなどの部品を作る共通コード | `Assets/Scripts/UI/Common/UIFactory.cs` |
| プレハブの参照をまとめたコンポーネント | `Assets/Scripts/UI/Views/*View.cs` |
| プレハブの最初の形を組み立てるコード | `Assets/Scripts/UI/UIBuilder.cs` |
| 画面の動き | `Assets/Scripts/UI/GameUI/`（partial class を画面ごとに分割。`GameUI.<画面>.cs`） |
| プレハブを作るエディタメニュー | `Assets/Editor/UIPrefabBaker.cs` |
| 選択肢ポイントと判定の値 | `Assets/Scripts/Core/CounselRules.cs` |
| UI案（デザイン） | https://claude.ai/artifact/CJA3KmXKsthZbNHnes1Bgb |

## プレハブを直すとき

1. メニュー **WGGA > UIプレハブとシーンを作る（足りない物だけ）** で、足りないプレハブとシーンを作る。
   - コマンドラインからは `Unity -batchmode -quit -projectPath <場所> -executeMethod WGGA.EditorTools.UIPrefabBaker.BatchBuildAll`（プレハブとシーンをすべて作り直す。エディタでそのプロジェクトを開いていると動かない）。
2. プレハブを開き、位置・色・フォント・大きさを直して保存する。
3. 一番上の `〜View` コンポーネントの参照欄は切らない。子の名前や並び順は変えてよい。
4. **WGGA > UIプレハブを作り直す（上書き）** と **WGGA > シーンを作り直す** は、手で直した内容を消して最初の形に戻す。チームがエディタで直し始めたら使わない（使う前にチームに確認する）。
5. `UIBuilder` を直しても、できているプレハブは変わらない。見た目の調整はプレハブ側で行う。

## 新しい画面や部品を足すとき

1. `Views/` に `〜View.cs` を作る（1ファイル1クラス。ファイル名とクラス名を同じにする）。
2. `UIBuilder` に組み立て方を書き、`UIBuilder.All` に登録する。
3. `GameUI` から `UIPrefabs.Spawn(パス, 親, UIBuilder.組み立て方)` で出す。ふつうはプレハブが使われる（コードの組み立ては、プレハブを消してしまったときの予備）。
4. 常に出ている物（ドロップ先など）は、GameScreen の中に置き、`GameScreenView` に参照欄を足す。
5. メニューでプレハブを作り、エディタで見た目を整える。

## 共有（push と PR）

- `.meta` ファイルは必ずプレハブやシーンと一緒にコミットする。ないと、ほかの人の環境で参照が切れる。
- Unity が勝手に書き換える `ProjectSettings/ProjectVersion.txt` などは、意図した変更でなければコミットしない。
- 作業ブランチを切ってから push し、`main` に向けて PR を出す。レビューは natopasnato さんに依頼する。
- nixonsoft に Claude GitHub App が入っていないと、クラウドの Claude からは push も PR 作成もできない（403）。その場合は自分のPCから `git push -u origin <ブランチ名>` を実行し、GitHub の画面で PR を作る。
