using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Collider2D))]
public class MainMenuHoverSpriteAnimator : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Animator targetAnimator;
    [SerializeField] private string normalStateName = "NormalLoop";
    [SerializeField] private string hoverStateName = "HoverOnce";
    [SerializeField] private int layerIndex;

    private void Reset()
    {
        targetAnimator = GetComponent<Animator>();
    }

    private void Awake()
    {
        if (targetAnimator == null)
            targetAnimator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        PlayState(normalStateName);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        PlayState(hoverStateName);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        PlayState(normalStateName);
    }

    private void PlayState(string stateName)
    {
        if (targetAnimator == null || string.IsNullOrEmpty(stateName))
            return;

        targetAnimator.Play(stateName, layerIndex, 0f);
    }
}
