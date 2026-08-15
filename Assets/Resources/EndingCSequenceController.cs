using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class EndingCSequenceController : MonoBehaviour
{
    [Header("动画")]
    [Tooltip("角色动画器。进入场景后先播放出场动画，随后由 Animator 自动进入循环。")]
    [SerializeField] private Animator playerAnimator;
    [Tooltip("雪花屏动画器。玩家点击后触发。")]
    [SerializeField] private Animator glitchAnimator;
    [Tooltip("最终黑屏与 BELIEF 字样动画器。第二段文字结束后触发。")]
    [SerializeField] private Animator finalOverlayAnimator;

    [Header("UI")]
    [Tooltip("第一段对话框。角色出场后显示，玩家点击前保持显示。")]
    [SerializeField] private CanvasGroup firstDialogue;
    [Tooltip("第二段对话框。玩家点击后，雪花屏出现时显示。")]
    [SerializeField] private CanvasGroup secondDialogue;

    [Header("Audio")]
    [Tooltip("TV static audio source. It starts looping when the player clicks and fades out with the final black screen.")]
    [SerializeField] private AudioSource staticAudioSource;
    [Tooltip("Volume used when the TV static starts.")]
    [SerializeField] private float staticAudioVolume = 1f;
    [Tooltip("How long the TV static takes to fade out after the second dialogue ends.")]
    [SerializeField] private float staticAudioFadeOutDuration = 2.5f;

    [Header("时间")]
    [Tooltip("进入场景后等待多久显示第一段对话框。通常与角色出场动画长度一致。")]
    [SerializeField] private float firstDialogueDelay = 3.8f;
    [Tooltip("玩家点击后，第二段对话框保持显示多久，然后进入黑屏结尾。")]
    [SerializeField] private float secondDialogueDuration = 7.5f;

    [Header("触发参数")]
    [Tooltip("雪花屏 Animator 中用于播放雪花动画的 Trigger 名称。")]
    [SerializeField] private string glitchTriggerName = "PlayGlitch";
    [Tooltip("最终黑屏 Animator 中用于播放 BELIEF 淡入的 Trigger 名称。")]
    [SerializeField] private string finalTriggerName = "FadeToBelief";

    [Header("Return")]
    [Tooltip("Allow clicking back to the start scene after the final audio fade is complete.")]
    [SerializeField] private bool allowReturnToStartAfterAudioFade = true;
    [Tooltip("Scene loaded after the ending can return.")]
    [SerializeField] private string returnSceneName = "Start";

    private bool waitingForClick;
    private bool sequenceAdvanced;
    private bool returnReady;
    private bool loadingReturnScene;

    private void Awake()
    {
        SetCanvasGroup(firstDialogue, 0f);
        SetCanvasGroup(secondDialogue, 0f);

        if (staticAudioSource != null)
        {
            staticAudioSource.playOnAwake = false;
            staticAudioSource.loop = true;
            staticAudioSource.volume = staticAudioVolume;
            staticAudioSource.Stop();
        }
    }

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(firstDialogueDelay);
        SetCanvasGroup(firstDialogue, 1f);
        waitingForClick = true;
    }

    private void Update()
    {
        if (returnReady)
        {
            if (!loadingReturnScene && WasPrimaryPressedThisFrame())
            {
                loadingReturnScene = true;
                SceneManager.LoadScene(returnSceneName);
            }

            return;
        }

        if (!waitingForClick || sequenceAdvanced)
        {
            return;
        }

        if (WasPrimaryPressedThisFrame())
        {
            StartCoroutine(AdvanceSequence());
        }
    }

    private IEnumerator AdvanceSequence()
    {
        sequenceAdvanced = true;
        waitingForClick = false;

        SetCanvasGroup(firstDialogue, 0f);

        if (glitchAnimator != null && !string.IsNullOrEmpty(glitchTriggerName))
        {
            glitchAnimator.SetTrigger(glitchTriggerName);
        }

        PlayStaticAudio();
        SetCanvasGroup(secondDialogue, 1f);
        yield return new WaitForSeconds(secondDialogueDuration);

        SetCanvasGroup(secondDialogue, 0f);

        if (finalOverlayAnimator != null && !string.IsNullOrEmpty(finalTriggerName))
        {
            finalOverlayAnimator.SetTrigger(finalTriggerName);
        }

        yield return FadeOutStaticAudio();

        if (allowReturnToStartAfterAudioFade)
        {
            returnReady = true;
        }
    }

    private void PlayStaticAudio()
    {
        if (staticAudioSource == null)
        {
            return;
        }

        staticAudioSource.Stop();
        staticAudioSource.loop = true;
        staticAudioSource.volume = staticAudioVolume;
        staticAudioSource.Play();
    }

    private IEnumerator FadeOutStaticAudio()
    {
        if (staticAudioSource == null || !staticAudioSource.isPlaying)
        {
            yield break;
        }

        float duration = Mathf.Max(0.01f, staticAudioFadeOutDuration);
        float startVolume = staticAudioSource.volume;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            staticAudioSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / duration);
            yield return null;
        }

        staticAudioSource.Stop();
        staticAudioSource.volume = staticAudioVolume;
    }

    private static bool WasPrimaryPressedThisFrame()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            return true;
        }

        return Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame;
    }

    private static void SetCanvasGroup(CanvasGroup group, float alpha)
    {
        if (group == null)
        {
            return;
        }

        group.alpha = alpha;
        group.interactable = alpha > 0f;
        group.blocksRaycasts = false;
    }
}
