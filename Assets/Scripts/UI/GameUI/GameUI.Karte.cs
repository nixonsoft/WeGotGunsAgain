using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WGGA.Core;

namespace WGGA.UI
{
    public partial class GameUI
    {
        // ───────── カルテ ─────────

        public IEnumerator Karte(string[] studentIds)
        {
            var v = OpenModal(UIBuilder.KarteModal, UIBuilder.BuildKarteModal, out var done);

            var targets = new List<string>();
            foreach (var n in state.Karte)
                if (!targets.Contains(n.target)) targets.Add(n.target);
            if (v.emptyText != null) v.emptyText.gameObject.SetActive(targets.Count == 0);

            foreach (var id in targets)
            {
                var def = findChar(id);
                var e = UIPrefabs.Spawn(UIBuilder.KarteEntry, v.content, UIBuilder.BuildKarteEntry);
                if (e.studentName != null) e.studentName.text = def != null ? def.name : id;
                var lines = new List<string>();
                foreach (var n in state.Karte)
                    if (n.target == id) lines.Add("・" + n.text);
                if (e.notes != null) e.notes.text = string.Join("\n", lines);
            }

            while (!done[0]) yield return null;
            CloseModal(v.gameObject);
        }
    }
}
