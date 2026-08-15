using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Collider2D))]
public class MainSettingsPanelOpenTrigger : MonoBehaviour, IPointerClickHandler
{
    public enum PanelKind
    {
        Audio,
        Window
    }

    [SerializeField] private MainSettingsModalController controller;
    [SerializeField] private PanelKind panelKind;

    private void Awake()
    {
        if (controller == null)
            controller = FindFirstObjectByType<MainSettingsModalController>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (controller == null)
            return;

        if (panelKind == PanelKind.Audio)
            controller.OpenAudioPanel();
        else
            controller.OpenWindowPanel();
    }
}
