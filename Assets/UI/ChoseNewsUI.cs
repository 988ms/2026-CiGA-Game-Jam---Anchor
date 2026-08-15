using UnityEngine;
using UnityEngine.EventSystems;
using static BroadcastOptionHoverArea;

public class ChoseNewsUI : MonoBehaviour, IPointerClickHandler
{
    public ChoosingDraftUI UI;
    [SerializeField] private OptionKind optionKind;
    public void OnPointerClick(PointerEventData eventData)
    {
        if (optionKind == OptionKind.TrueOption)
            UI.OnTrueButtonClicked();
        else 
            UI.OnFalseButtonClicked();
    }
    
}
