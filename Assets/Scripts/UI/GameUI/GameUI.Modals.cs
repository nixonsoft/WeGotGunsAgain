using System;
using UnityEngine;

namespace WGGA.UI
{
    public partial class GameUI
    {
        // ───────── 小窓（新聞・カルテ・SNS）共通 ─────────
        // 見た目は DocumentModal / KarteModal / SnsModal プレハブ。

        ModalView OpenModal(string path, System.Func<Transform, ModalView> build, out bool[] done)
        {
            modalCount++;
            var v = UIPrefabs.Spawn(path, modalLayer, build);
            UIFactory.Stretch((RectTransform)v.transform);
            var flag = new bool[1];
            done = flag;
            if (v.closeButton != null) v.closeButton.onClick.AddListener(() => flag[0] = true);
            return v;
        }

        void CloseModal(GameObject root)
        {
            modalCount = Mathf.Max(0, modalCount - 1);
            Destroy(root);
            clicked = false;
        }

        T OpenScreen<T>(string path, System.Func<Transform, T> build) where T : Component
        {
            modalCount++;
            var v = UIPrefabs.Spawn(path, modalLayer, build);
            var rt = (RectTransform)v.transform;
            UIFactory.Stretch(rt);
            return v;
        }
    }
}
