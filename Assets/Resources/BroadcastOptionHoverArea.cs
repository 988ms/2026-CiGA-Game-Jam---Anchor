using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Collider2D))]
public class BroadcastOptionHoverArea : MonoBehaviour, IPointerEnterHandler, IPointerMoveHandler, IPointerExitHandler
{
    public enum OptionKind
    {
        TrueOption,
        FalseOption
    }

    [SerializeField] public BroadcastData broadcastData;
    [SerializeField] private OptionKind optionKind;
    [SerializeField] private BroadcastOptionNameDisplay optionNameDisplay;
    [SerializeField] private bool hideOnExit = true;

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;

        if (optionNameDisplay == null)
            optionNameDisplay = FindFirstObjectByType<BroadcastOptionNameDisplay>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        ShowOptionName();
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        ShowOptionName();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (hideOnExit)
            HideOptionName();
    }

    public void ShowOptionNameFromEvent(BaseEventData eventData)
    {
        ShowOptionName();
    }

    public void HideOptionNameFromEvent(BaseEventData eventData)
    {
        if (hideOnExit)
            HideOptionName();
    }

    public void SetBroadcastData(BroadcastData data)
    {
        broadcastData = data;
    }

    public void SetOptionKind(OptionKind kind)
    {
        optionKind = kind;
    }

    public void SetOptionNameDisplay(BroadcastOptionNameDisplay display)
    {
        optionNameDisplay = display;
    }

    public void ShowOptionName()
    {
        if (optionNameDisplay == null)
            return;

        optionNameDisplay.ShowOptionName(broadcastData, optionKind, this);
    }

    public void HideOptionName()
    {
        if (optionNameDisplay != null)
            optionNameDisplay.Hide(this);
    }

    public string GetOptionName()
    {
        if (broadcastData == null)
            return string.Empty;

        Option option = optionKind == OptionKind.TrueOption
            ? broadcastData.TrueOption
            : broadcastData.FalseOption;

        return option != null ? option.Name : string.Empty;
    }
}
