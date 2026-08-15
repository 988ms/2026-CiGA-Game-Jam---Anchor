using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class EndingReturnToStartOnClick : MonoBehaviour
{
    [Header("Return")]
    [Tooltip("Scene loaded when the player clicks after this ending is finished.")]
    [SerializeField] private string returnSceneName = "Start";
    [Tooltip("Seconds to wait before clicks can return to the start scene. Set this to the time when ending audio has fully faded out.")]
    [SerializeField] private float unlockDelay = 0f;

    private bool canReturn;
    private bool loading;

    private IEnumerator Start()
    {
        if (unlockDelay > 0f)
        {
            yield return new WaitForSeconds(unlockDelay);
        }

        canReturn = true;
    }

    private void Update()
    {
        if (!canReturn || loading || !WasPrimaryPressedThisFrame())
        {
            return;
        }

        loading = true;
        SceneManager.LoadScene(returnSceneName);
    }

    private static bool WasPrimaryPressedThisFrame()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            return true;
        }

        return Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame;
    }
}
