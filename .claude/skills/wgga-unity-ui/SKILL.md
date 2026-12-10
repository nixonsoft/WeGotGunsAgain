---
name: wgga-unity-ui
description: We Got Guns Again の Unity の画面（プレハブ・シーン・GameUI のコード）を作る・直すとき、または変更をpushしてPRを出すときに使う。プレハブの作り方、コードの置き場所、共有の手順。
---

# We Got Guns Again の画面づくり

会話は日本語で行う。エンジンは Unity 6（チームの環境は 6000.2.7f2）。動作確認は各自のPCで行う。

## 方針

UI はシーン（.unity）とプレハブ（.prefab）で作り、Unity エディタ上で編集できる形にする（チームの方針）。コードは、プレハブに文字や色を入れて、押されたボタンに反応するだけにする。

## 場所

| 何 | どこ |
| --- | --- |
| 画面のプレハブ | `Assets/Resources/UI/`（GameScreen・TitleScreen・WarReportScreen・CourseScreen・ItemScreen） |
| 部品のプレハブ | `Assets/Resources/UI/Parts/`（吹き出し・ボタン・カードなど） |
| ゲーム用シーン | `Assets/Scenes/Game.unity` |
| プレハブの参照をまとめたコンポーネント | `Assets/Scripts/UI/Views/*View.cs` |
| プレハブの最初の形を組み立てるコード | `Assets/Scripts/UI/UIBuilder.cs` |
| 画面の動き | `Assets/Scripts/UI/GameUI*.cs`（partial class） |
| プレハブを作るエディタメニュー | `Assets/Editor/UIPrefabBaker.cs` |
| 選択肢ポイントと判定の値 | `Assets/Scripts/Core/CounselRules.cs` |
| UI案（デザイン） | https://claude.ai/artifact/CJA3KmXKsthZbNHnes1Bgb |

## プレハブを直すとき

1. メニュー **WGGA > UIプレハブとシーンを作る（足りない物だけ）** で、足りないプレハブとシーンを作る。
2. プレハブを開き、位置・色・フォント・大きさを直して保存する。
3. 一番上の `〜View` コンポーネントの参照欄は切らない。子の名前や並び順は変えてよい。
4. **WGGA > UIプレハブを作り直す（上書き）** は、手で直した内容を消して最初の形に戻す。使う前にチームに確認する。

## 新しい画面や部品を足すとき

1. `Views/` に `〜View.cs` を作る（1ファイル1クラス。ファイル名とクラス名を同じにする）。
2. `UIBuilder` に組み立て方を書き、`UIBuilder.All` に登録する。
3. `GameUI` から `UIPrefabs.Spawn(パス, 親, UIBuilder.組み立て方)` で出す。プレハブがあればプレハブを、なければコードで組み立てたものを使う。
4. メニューでプレハブを作り、エディタで見た目を整える。

## 共有（push と PR）

- `.meta` ファイルは必ずプレハブやシーンと一緒にコミットする。ないと、ほかの人の環境で参照が切れる。
- Unity が勝手に書き換える `ProjectSettings/ProjectVersion.txt` などは、意図した変更でなければコミットしない。
- 作業ブランチを切ってから push し、`main` に向けて PR を出す。レビューは natopasnato さんに依頼する。
- nixonsoft に Claude GitHub App が入っていないと、クラウドの Claude からは push も PR 作成もできない（403）。その場合は自分のPCから `git push -u origin <ブランチ名>` を実行し、GitHub の画面で PR を作る。
