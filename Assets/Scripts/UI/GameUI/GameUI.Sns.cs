using System.Collections;
using UnityEngine;
using WGGA.Core;
using WGGA.Data;

namespace WGGA.UI
{
    public partial class GameUI
    {
        // ───────── SNS ─────────

        public IEnumerator Sns(string title, Post[] posts)
        {
            var v = OpenModal(UIBuilder.SnsModal, UIBuilder.BuildSnsModal, out var done);
            if (v.title != null && !string.IsNullOrEmpty(title)) v.title.text = title;
            if (v.emptyText != null) v.emptyText.gameObject.SetActive(posts == null || posts.Length == 0);

            if (posts != null)
                foreach (var p in posts)
                {
                    var post = p;
                    var c = UIPrefabs.Spawn(UIBuilder.SnsPost, v.content, UIBuilder.BuildSnsPost);
                    if (c.author != null) c.author.text = $"{p.author}　{p.handle}";
                    if (c.text != null) c.text.text = p.text;
                    bool hasPhoto = !string.IsNullOrEmpty(p.photo);
                    if (c.photo != null)
                    {
                        c.photo.gameObject.SetActive(hasPhoto);
                        if (hasPhoto) c.photo.color = UIFactory.Hex(p.photoColor, c.photo.color);
                    }
                    if (c.photoCaption != null) c.photoCaption.text = hasPhoto ? "［写真］" + p.photo : "";
                    bool canNote = !string.IsNullOrEmpty(p.noteText);
                    if (c.noted != null) c.noted.gameObject.SetActive(false);
                    if (c.noteButton != null)
                    {
                        c.noteButton.gameObject.SetActive(canNote);
                        var card = c;
                        c.noteButton.onClick.AddListener(() =>
                        {
                            state.AddNote(post.noteTarget, post.noteText);
                            card.noteButton.gameObject.SetActive(false);
                            if (card.noted != null)
                            {
                                card.noted.text = "（カルテに書き留めた）" + post.noteText;
                                card.noted.gameObject.SetActive(true);
                            }
                        });
                    }
                }

            while (!done[0]) yield return null;
            CloseModal(v.gameObject);
        }
    }
}
