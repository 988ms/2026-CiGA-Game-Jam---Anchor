using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Collider2D))]
public class ScreenModeButton : MonoBehaviour, IPointerClickHandler
{
    public enum ScreenMode
    {
        Fullscreen,
        Windowed1920x1080
    }

    [SerializeField] private ScreenMode screenMode;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (screenMode == ScreenMode.Fullscreen)
            Screen.SetResolution(Display.main.systemWidth, Display.main.systemHeight, FullScreenMode.FullScreenWindow);
        else
            Screen.SetResolution(1920, 1080, FullScreenMode.Windowed);
    }
}
