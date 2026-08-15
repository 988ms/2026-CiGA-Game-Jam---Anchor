using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class BroadcastOptionNameDisplay : MonoBehaviour
{
    [SerializeField] private Canvas targetCanvas;
    [SerializeField] private RectTransform contentRoot;
    [SerializeField] private Image frameImage;
    [SerializeField] private Image centerMaskImage;
    [SerializeField] private Text labelText;
    [SerializeField] private Sprite frameSprite;
    [SerializeField] private Camera targetCamera;
    [SerializeField] private Vector2 bottomOffset = new Vector2(0f, 45f);
    [SerializeField] private Vector2 displaySize = new Vector2(1600f, 345f);
    [SerializeField] private Vector2 textPadding = new Vector2(70f, 55f);
    [SerializeField] private int fontSize = 36;
    [SerializeField] private int minFitFontSize = 24;
    [SerializeField] private Color textColor = Color.white;
    [SerializeField] private Color frameColor = Color.white;
    [SerializeField] private Color centerMaskColor = new Color(0.45f, 0.45f, 0.45f, 0.82f);
    [SerializeField] private Vector2 centerMaskInset = new Vector2(42f, 30f);
    [SerializeField] private int sortingOrder = 30000;
    [SerializeField] private float planeDistanceFromCamera = 10f;
    [SerializeField] private float canvasUnitsPerWorldUnit = 100f;

    private BroadcastOptionHoverArea activeOwner;

    public RectTransform ContentRoot => contentRoot;

    private void Awake()
    {
        EnsureLabel();
        Hide(null);
    }

    public void ShowOptionName(BroadcastData broadcastData, BroadcastOptionHoverArea.OptionKind optionKind, BroadcastOptionHoverArea owner)
    {
        EnsureLabel();

        if (broadcastData == null)
        {
            Hide(owner);
            return;
        }

        Option option = optionKind == BroadcastOptionHoverArea.OptionKind.TrueOption
            ? broadcastData.TrueOption
            : broadcastData.FalseOption;

        string optionName = option != null ? option.Name : string.Empty;
        if (string.IsNullOrWhiteSpace(optionName))
        {
            Hide(owner);
            return;
        }

        activeOwner = owner;
        contentRoot.gameObject.SetActive(true);
        labelText.text = optionName;
        labelText.gameObject.SetActive(true);
    }

    public void Hide(BroadcastOptionHoverArea owner)
    {
        if (owner != null && activeOwner != null && activeOwner != owner)
            return;

        activeOwner = null;

        if (contentRoot != null)
            contentRoot.gameObject.SetActive(false);
    }

    private void EnsureLabel()
    {
        if (targetCanvas == null)
            targetCanvas = GetComponentInParent<Canvas>();

        if (targetCanvas == null)
            targetCanvas = gameObject.AddComponent<Canvas>();

        targetCanvas.renderMode = RenderMode.WorldSpace;
        targetCanvas.overrideSorting = true;
        targetCanvas.sortingOrder = sortingOrder;
        AlignCanvasToCamera();

        EnsureContentRoot();
        EnsureFrameImage();
        EnsureCenterMaskImage();

        if (labelText == null)
            labelText = GetComponentInChildren<Text>(true);

        if (labelText == null)
            labelText = CreateLabelText();

        labelText.transform.SetParent(contentRoot, false);

        labelText.raycastTarget = false;
        labelText.alignment = TextAnchor.UpperLeft;
        labelText.fontSize = fontSize;
        labelText.resizeTextForBestFit = true;
        labelText.resizeTextMinSize = minFitFontSize;
        labelText.resizeTextMaxSize = fontSize;
        labelText.color = textColor;
        labelText.horizontalOverflow = HorizontalWrapMode.Wrap;
        labelText.verticalOverflow = VerticalWrapMode.Truncate;

        if (labelText.font == null)
            labelText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        if (labelText.font == null)
            labelText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");

        RectTransform rectTransform = labelText.rectTransform;
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.offsetMin = textPadding;
        rectTransform.offsetMax = -textPadding;
        labelText.transform.SetAsLastSibling();
    }

    private void EnsureContentRoot()
    {
        if (contentRoot == null)
        {
            Transform existingRoot = transform.Find("OptionDisplaySlot");
            if (existingRoot != null)
                contentRoot = existingRoot.GetComponent<RectTransform>();
        }

        if (contentRoot == null)
        {
            GameObject rootObject = new GameObject("OptionDisplaySlot");
            rootObject.transform.SetParent(transform, false);
            contentRoot = rootObject.AddComponent<RectTransform>();
        }

        contentRoot.anchorMin = new Vector2(0.5f, 0f);
        contentRoot.anchorMax = new Vector2(0.5f, 0f);
        contentRoot.pivot = new Vector2(0.5f, 0f);
        contentRoot.anchoredPosition = bottomOffset;
        contentRoot.sizeDelta = displaySize;
    }

    private void EnsureFrameImage()
    {
        if (frameImage == null)
        {
            Transform existingFrame = contentRoot.Find("OptionDisplayFrame");
            if (existingFrame != null)
                frameImage = existingFrame.GetComponent<Image>();
        }

        if (frameImage == null)
        {
            GameObject frameObject = new GameObject("OptionDisplayFrame");
            frameObject.transform.SetParent(contentRoot, false);
            frameObject.AddComponent<RectTransform>();
            frameImage = frameObject.AddComponent<Image>();
        }

        frameImage.sprite = frameSprite;
        frameImage.color = frameColor;
        frameImage.preserveAspect = false;
        frameImage.raycastTarget = false;

        RectTransform rectTransform = frameImage.rectTransform;
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;
        frameImage.transform.SetAsFirstSibling();
    }

    private void EnsureCenterMaskImage()
    {
        if (centerMaskImage == null)
        {
            Transform existingMask = contentRoot.Find("OptionDisplayGrayMask");
            if (existingMask != null)
                centerMaskImage = existingMask.GetComponent<Image>();
        }

        if (centerMaskImage == null)
        {
            GameObject maskObject = new GameObject("OptionDisplayGrayMask");
            maskObject.transform.SetParent(contentRoot, false);
            maskObject.AddComponent<RectTransform>();
            centerMaskImage = maskObject.AddComponent<Image>();
        }

        centerMaskImage.sprite = null;
        centerMaskImage.color = centerMaskColor;
        centerMaskImage.raycastTarget = false;

        RectTransform rectTransform = centerMaskImage.rectTransform;
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.offsetMin = centerMaskInset;
        rectTransform.offsetMax = -centerMaskInset;
        centerMaskImage.transform.SetSiblingIndex(1);
    }

    private Text CreateLabelText()
    {
        GameObject labelObject = new GameObject("OptionNameLabel");
        labelObject.transform.SetParent(contentRoot != null ? contentRoot : transform, false);
        labelObject.AddComponent<RectTransform>();
        return labelObject.AddComponent<Text>();
    }

    private void AlignCanvasToCamera()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;

        if (targetCamera == null)
            return;

        RectTransform canvasRect = targetCanvas.GetComponent<RectTransform>();
        if (canvasRect == null)
            return;

        float distance = Mathf.Max(0.01f, planeDistanceFromCamera);
        float height = targetCamera.orthographic
            ? targetCamera.orthographicSize * 2f
            : 2f * distance * Mathf.Tan(targetCamera.fieldOfView * 0.5f * Mathf.Deg2Rad);
        float width = height * targetCamera.aspect;

        targetCanvas.worldCamera = targetCamera;
        transform.position = targetCamera.transform.position + targetCamera.transform.forward * distance;
        transform.rotation = targetCamera.transform.rotation;
        transform.localScale = Vector3.one / Mathf.Max(1f, canvasUnitsPerWorldUnit);

        canvasRect.anchorMin = new Vector2(0.5f, 0.5f);
        canvasRect.anchorMax = new Vector2(0.5f, 0.5f);
        canvasRect.pivot = new Vector2(0.5f, 0.5f);
        canvasRect.sizeDelta = new Vector2(width, height) * canvasUnitsPerWorldUnit;
        canvasRect.anchoredPosition = Vector2.zero;
    }
}
