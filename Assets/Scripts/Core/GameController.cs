using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WGGA.Data;
using WGGA.UI;

namespace WGGA.Core
{
    // Game シーンに置く（シーン: Assets/Scenes/Game.unity の「Game」）。
    // シナリオを最初から流し、end 命令まで来たら Ending シーンへ移る。
    // Game シーンを直接再生してもよい（タイトルを飛ばして試せる）。
    public class GameController : MonoBehaviour
    {
        // 読み込むシナリオ（Assets/Resources/Scenario/ 以下のファイル名、拡張子なし）
        public string scenarioPath = "Scenario/prologue";
        public const string ItemsPath = "Data/items";

        public GameScreenView screen; // シーンに置いた GameScreen
        public GameUI ui;             // 同じオブジェクトに付いている GameUI

        readonly Dictionary<string, ItemDef> items = new Dictionary<string, ItemDef>();

        void Start()
        {
            LoadItems();
            StartCoroutine(Play());
        }

        IEnumerator Play()
        {
            var asset = Resources.Load<TextAsset>(scenarioPath);
            if (asset == null)
            {
                Debug.LogError("シナリオが見つかりません: Assets/Resources/" + scenarioPath + ".json");
                yield break;
            }
            var file = JsonUtility.FromJson<ScenarioFile>(asset.text);

            var state = new GameState();
            if (ui == null) ui = GetComponent<GameUI>();
            if (ui == null) ui = gameObject.AddComponent<GameUI>();
            ScenarioRunner runner = null;
            ui.Build(state, id => runner != null ? runner.FindCharacter(id) : null, FindItem, screen);
            runner = new ScenarioRunner(file, state, ui);

            yield return runner.Run();
            GameFlow.ToEnding(runner.EndTitle, runner.EndText);
        }

        ItemDef FindItem(string id)
        {
            return id != null && items.TryGetValue(id, out var d) ? d : null;
        }

        void LoadItems()
        {
            var asset = Resources.Load<TextAsset>(ItemsPath);
            if (asset == null) return;
            var f = JsonUtility.FromJson<ItemFile>(asset.text);
            if (f.items == null) return;
            foreach (var it in f.items) items[it.id] = it;
        }
    }
}
