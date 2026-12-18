using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SlimeColorMaker
{
    /// <summary>
    /// 'R G B' 값 상자(예: 2 0 0, 그림 2·3·5). 채널마다 글자가 하나라 프리팹 배치만 다르게 해서 같이 쓴다:
    /// 가까운 값 표시와 지금 색 표시가 쓴다.
    /// 가까운 값 표시는 앞에 기호 칸이 있다(그림 PanelValueOp): 칸 배경은 값의 색(<see cref="ColorRules.ToColor"/>, 기물 색과 같음),
    /// 그 위에 기물이 하는 일의 기호(+ 더함, − 뺌, = 같아야 함)를 얹는다. 지금 색 표시는 기호 칸이 없어 비워 둔다.
    /// </summary>
    public class ColorValueLabel : MonoBehaviour
    {
        [Tooltip("R, G, B 순서의 글자")]
        [SerializeField] TMP_Text[] channels = new TMP_Text[3];

        [Header("기호 칸 (가까운 값 표시만, 없으면 비워 둠)")]
        [Tooltip("기호 칸 배경. 값의 색으로 칠한다.")]
        [SerializeField] Image operationBackground;

        [Tooltip("기호 그림을 보일 칸")]
        [SerializeField] Image operationIcon;

        [Tooltip("+ 더함(색 원천)")]
        [SerializeField] Sprite addIcon;

        [Tooltip("− 뺌(레이저 벽)")]
        [SerializeField] Sprite subtractIcon;

        [Tooltip("= 같아야 함(문, 목적지)")]
        [SerializeField] Sprite matchIcon;

        public void Show(ColorValue value)
        {
            channels[0].text = value.R.ToString();
            channels[1].text = value.G.ToString();
            channels[2].text = value.B.ToString();
            gameObject.SetActive(true);
        }

        public void Show(ColorValue value, ValueOperation operation)
        {
            Show(value);
            if (operationBackground != null) operationBackground.color = ColorRules.ToColor(value);
            if (operationIcon != null) operationIcon.sprite = operation switch
            {
                ValueOperation.Add => addIcon,
                ValueOperation.Subtract => subtractIcon,
                _ => matchIcon,
            };
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
