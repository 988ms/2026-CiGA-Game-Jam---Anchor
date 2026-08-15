using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Collider2D))]
public class MainMenuClickAction : MonoBehaviour, IPointerClickHandler
{
    public enum ClickAction
    {
        LoadScene,
        QuitGame
    }

    [SerializeField] private ClickAction action;
    [SerializeField] private string sceneName = "Main";
    public bool StartGame;//游戏进入的时候刷新一次
    public void OnPointerClick(PointerEventData eventData)
    {
        ExecuteAction();
    }

    public void OnPointerClickFromEvent(BaseEventData eventData)
    {
        ExecuteAction();
    }
    private void Start()
    {
        if (StartGame)

            GameState.Inited = false;
    }
    private void ExecuteAction()
    {
        switch (action)
        {
            case ClickAction.LoadScene:
                ScreenFadeController.LoadSceneWithFade(sceneName);
                break;
            case ClickAction.QuitGame:
                QuitGame();
                break;
        }
    }

    private static void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
