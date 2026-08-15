using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Collider2D))]
public class ClickTriggerAnimator : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Animator targetAnimator;
    [SerializeField] private string triggerName = "Talk";

    private int triggerHash;

    private void Reset()
    {
        targetAnimator = GetComponent<Animator>();
    }

    private void Awake()
    {
        if (targetAnimator == null)
            targetAnimator = GetComponent<Animator>();

        triggerHash = Animator.StringToHash(triggerName);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (targetAnimator == null || string.IsNullOrEmpty(triggerName))
            return;

        targetAnimator.ResetTrigger(triggerHash);
        targetAnimator.SetTrigger(triggerHash);
    }
}
