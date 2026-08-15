using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Collider2D))]
public class MainSettingsCloseButton : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private MainSettingsModalController controller;

    private void Awake()
    {
        if (controller == null)
            controller = FindFirstObjectByType<MainSettingsModalController>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (controller != null)
            controller.CloseActivePanel();
    }
}
