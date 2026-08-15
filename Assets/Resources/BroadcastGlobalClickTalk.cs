using UnityEngine;
using UnityEngine.InputSystem;

public class BroadcastGlobalClickTalk : MonoBehaviour
{
    [SerializeField] private Animator targetAnimator;
    [SerializeField] private string talkTriggerName = "Talk";
    [SerializeField] private bool triggerAnimationOnClick = true;
    [SerializeField] private AudioSource talkAudioSource;

    private void Update()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
        {
            return;
        }

        if (triggerAnimationOnClick && targetAnimator != null && !string.IsNullOrEmpty(talkTriggerName))
        {
            targetAnimator.SetTrigger(talkTriggerName);
        }

        if (talkAudioSource != null)
        {
            talkAudioSource.Stop();
            talkAudioSource.Play();
        }
    }

    public void SetTriggerAnimationOnClick(bool enabled)
    {
        triggerAnimationOnClick = enabled;
    }
}
