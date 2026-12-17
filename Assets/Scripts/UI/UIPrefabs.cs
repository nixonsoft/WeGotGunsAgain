using System;
using System.Collections.Generic;
using UnityEngine;

namespace WGGA.UI
{
    // 画面やパーツを出す窓口。
    // Assets/Resources/UI/<path>.prefab があればそれを複製し、なければ UIBuilder で組み立てる。
    public static class UIPrefabs
    {
        static readonly Dictionary<string, GameObject> cache = new Dictionary<string, GameObject>();
        static readonly HashSet<string> warned = new HashSet<string>();

        public static T Spawn<T>(string path, Transform parent, Func<Transform, T> build) where T : Component
        {
            if (!cache.TryGetValue(path, out var prefab))
            {
                prefab = Resources.Load<GameObject>("UI/" + path);
                cache[path] = prefab;
            }

            T view = null;
            if (prefab != null)
            {
                var go = UnityEngine.Object.Instantiate(prefab, parent, false);
                go.name = prefab.name;
                view = go.GetComponent<T>();
                if (view == null)
                {
                    Debug.LogError($"プレハブ UI/{path} に {typeof(T).Name} が付いていません。コードの組み立てに切り替えます。");
                    UnityEngine.Object.Destroy(go);
                }
            }
            else if (warned.Add(path))
            {
                Debug.Log($"[UI] プレハブ UI/{path} がないので、コードで組み立てます（メニュー WGGA > UIプレハブとシーンを作る で作れます）");
            }

            if (view == null) view = build(parent);
            UIFactory.ApplyFont(view.gameObject);
            return view;
        }
    }
}
