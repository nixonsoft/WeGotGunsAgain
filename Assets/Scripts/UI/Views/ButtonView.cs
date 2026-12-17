using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace WGGA.UI
{
    // 文字つきボタン（選択肢・手段・タブ・メニューなど）。プレハブ: Assets/Resources/UI/Parts/
    // マウスを重ねると文字が hoverColor になる。
    public class ButtonView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public Button button;
        public Image background;
        public Text label;
        public Text sub;          // 右側などの小さな補足（ないボタンもある）
        public Image underline;   // 選択中の印（タブ）
        public RectTransform frame; // 枠線（ないボタンもある）
        public Color labelColor = new Color(0.925f, 0.902f, 0.855f);
        public Color hoverColor = new Color(0.886f, 0.761f, 0.498f);
        public Color disabledColor = new Color(0.663f, 0.635f, 0.576f);

        public void SetLabelColor(Color c)
        {
            labelColor = c;
            Refresh(false);
        }

        public void SetInteractable(bool on)
        {
            if (button != null) button.interactable = on;
            Refresh(false);
        }

        void Refresh(bool hover)
        {
            if (label == null) return;
            bool on = button == null || button.interactable;
            label.color = !on ? disabledColor : hover ? hoverColor : labelColor;
        }

        public void OnPointerEnter(PointerEventData e) { Refresh(true); }
        public void OnPointerExit(PointerEventData e) { Refresh(false); }
    }
}
