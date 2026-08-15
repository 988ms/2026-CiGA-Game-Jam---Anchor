using UnityEngine;

public class TemporarySceneButton : MonoBehaviour
{
    [SerializeField] private string targetSceneName = "EndingA";

    public void LoadTargetScene()
    {
        if (string.IsNullOrEmpty(targetSceneName))
            return;

        ScreenFadeController.LoadSceneWithFade(targetSceneName);
    }
}
