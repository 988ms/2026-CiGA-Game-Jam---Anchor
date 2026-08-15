using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MainSanStatusDisplay : MonoBehaviour
{
    [Tooltip("显示 San 状态底图的 SpriteRenderer。")]
    [SerializeField] private SpriteRenderer statusRenderer;

    [Tooltip("San 大于等于 highSanThreshold 时显示的底图。")]
    [SerializeField] private Sprite highSanSprite;

    [Tooltip("San 大于等于 middleSanThreshold 且小于 highSanThreshold 时显示的底图。")]
    [SerializeField] private Sprite middleSanSprite;

    [Tooltip("San 小于 middleSanThreshold 时显示的底图。")]
    [SerializeField] private Sprite lowSanSprite;

    [Tooltip("高 San 底图阈值。San 大于等于这个值时使用 UI_San_Export1。")]
    [SerializeField, Range(0, 100)] private int highSanThreshold = 70;

    [Tooltip("中 San 底图阈值。San 大于等于这个值且小于高 San 阈值时使用 UI_San_Export2。")]
    [SerializeField, Range(0, 100)] private int middleSanThreshold = 40;

    [Tooltip("GameState.Data 还没有初始化时使用的 San 兜底值。")]
    [SerializeField, Range(0, 100)] private int fallbackSanValue = 50;

    [Tooltip("圆形 San 计量条。脚本会设置为垂直填充，让它随 San 值从上往下亏损。")]
    [SerializeField] private Image sanFillImage;

    [Tooltip("显示 San 数字的文本。")]
    [SerializeField] private Text sanValueText;

    [Tooltip("鼠标悬浮 SanStatus_UI 时显示的左侧对话框根物体。")]
    [SerializeField] private GameObject hoverTooltipRoot;

    [Tooltip("左侧对话框中用于显示 San 状态文案的 Text。")]
    [SerializeField] private Text hoverTooltipText;

    [Tooltip("San 大于等于高 San 阈值时，鼠标悬浮显示的文案。")]
    [TextArea(2, 4)]
    [SerializeField] private string highSanTooltipText = "一切正常，没什么可担心的…吧？";

    [Tooltip("San 大于等于中 San 阈值且小于高 San 阈值时，鼠标悬浮显示的文案。")]
    [TextArea(2, 4)]
    [SerializeField] private string middleSanTooltipText = "状态开始有些不稳定，需要继续观察。";

    [Tooltip("San 小于中 San 阈值时，鼠标悬浮显示的文案。")]
    [TextArea(2, 4)]
    [SerializeField] private string lowSanTooltipText = "情况很糟，理智正在明显崩塌。";

    [Tooltip("高 San 状态下，对话框文案的颜色。")]
    [SerializeField] private Color highSanTooltipColor = Color.white;

    [Tooltip("Middle San 状态下，对话框文案的颜色。")]
    [SerializeField] private Color middleSanTooltipColor = Color.yellow;

    [Tooltip("Low San 状态下，对话框文案的颜色。")]
    [SerializeField] private Color lowSanTooltipColor = Color.red;

    [Tooltip("San 悬浮对话框文案的字体大小。")]
    [SerializeField, Range(8, 60)] private int hoverTooltipFontSize = 24;

    private int lastDisplayedSan = -1;

    private void Awake()
    {
        if (hoverTooltipRoot != null)
        {
            hoverTooltipRoot.SetActive(false);
        }

        ApplyCurrentSan();
    }

    private void Update()
    {
        int currentSan = GetCurrentSan();
        if (currentSan != lastDisplayedSan)
        {
            ApplySan(currentSan);
        }
    }

    public void ApplyCurrentSan()
    {
        ApplySan(GetCurrentSan());
    }

    private int GetCurrentSan()
    {
        int san = GameState.Data != null ? GameState.Data.San : fallbackSanValue;
        return Mathf.Clamp(san, 0, 100);
    }

    private void ApplySan(int san)
    {
        lastDisplayedSan = san;

        if (statusRenderer != null)
        {
            statusRenderer.sprite = GetSpriteForSan(san);
        }

        if (sanFillImage != null)
        {
            sanFillImage.type = Image.Type.Filled;
            sanFillImage.fillMethod = Image.FillMethod.Vertical;
            sanFillImage.fillOrigin = (int)Image.OriginVertical.Bottom;
            sanFillImage.fillAmount = san / 100f;
        }

        if (sanValueText != null)
        {
            sanValueText.text = san.ToString();
        }

        if (hoverTooltipRoot != null && hoverTooltipRoot.activeSelf)
        {
            UpdateHoverTooltipText(san);
        }
    }

    private Sprite GetSpriteForSan(int san)
    {
        if (san >= highSanThreshold)
        {
            return highSanSprite;
        }

        if (san >= middleSanThreshold)
        {
            return middleSanSprite;
        }

        return lowSanSprite;
    }

    public void ShowHoverTooltip()
    {
        int san = GetCurrentSan();
        UpdateHoverTooltipText(san);

        if (hoverTooltipRoot != null)
        {
            hoverTooltipRoot.SetActive(true);
        }
    }

    public void HideHoverTooltip()
    {
        if (hoverTooltipRoot != null)
        {
            hoverTooltipRoot.SetActive(false);
        }
    }

    public void ShowHoverTooltipFromEvent(BaseEventData eventData)
    {
        ShowHoverTooltip();
    }

    public void HideHoverTooltipFromEvent(BaseEventData eventData)
    {
        HideHoverTooltip();
    }

    private void UpdateHoverTooltipText(int san)
    {
        if (hoverTooltipText == null)
        {
            return;
        }

        hoverTooltipText.text = GetTooltipTextForSan(san);
        hoverTooltipText.color = GetTooltipColorForSan(san);
        hoverTooltipText.fontSize = hoverTooltipFontSize;
    }

    private string GetTooltipTextForSan(int san)
    {
        if (san >= highSanThreshold)
        {
            return highSanTooltipText;
        }

        if (san >= middleSanThreshold)
        {
            return middleSanTooltipText;
        }

        return lowSanTooltipText;
    }

    private Color GetTooltipColorForSan(int san)
    {
        if (san >= highSanThreshold)
        {
            return highSanTooltipColor;
        }

        if (san >= middleSanThreshold)
        {
            return middleSanTooltipColor;
        }

        return lowSanTooltipColor;
    }
}
