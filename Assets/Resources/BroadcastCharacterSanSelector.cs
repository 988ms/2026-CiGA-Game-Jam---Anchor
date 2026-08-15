using UnityEngine;

[System.Serializable]
public class BroadcastCharacterSanState
{
    public string label;
    [Range(0, 100)] public int minSan;
    [Range(0, 100)] public int maxSan = 100;
    public RuntimeAnimatorController animatorController;
    public Sprite defaultSprite;
    public bool triggerTalkAnimationOnClick = true;
}

public class BroadcastCharacterSanSelector : MonoBehaviour
{
    [SerializeField] private Animator targetAnimator;
    [SerializeField] private SpriteRenderer targetSpriteRenderer;
    [SerializeField] private BoxCollider2D targetCollider;
    [SerializeField] private BroadcastGlobalClickTalk globalClickTalk;
    [SerializeField, Range(0, 100)] private int fallbackSanValue = 50;
    [SerializeField] private BroadcastCharacterSanState[] states;

    private void Awake()
    {
        ApplyCurrentSanState();
    }

    public void ApplyCurrentSanState()
    {
        int san = GameState.Data != null ? GameState.Data.San : fallbackSanValue;
        BroadcastCharacterSanState state = FindState(san);
        if (state == null)
        {
            return;
        }

        if (targetAnimator != null && state.animatorController != null)
        {
            targetAnimator.runtimeAnimatorController = state.animatorController;
        }

        if (targetSpriteRenderer != null && state.defaultSprite != null)
        {
            targetSpriteRenderer.sprite = state.defaultSprite;
        }

        if (targetCollider != null && targetSpriteRenderer != null && targetSpriteRenderer.sprite != null)
        {
            targetCollider.offset = targetSpriteRenderer.sprite.bounds.center;
            targetCollider.size = targetSpriteRenderer.sprite.bounds.size;
        }

        if (globalClickTalk != null)
        {
            globalClickTalk.SetTriggerAnimationOnClick(state.triggerTalkAnimationOnClick);
        }
    }

    private BroadcastCharacterSanState FindState(int san)
    {
        if (states == null)
        {
            return null;
        }

        for (int i = 0; i < states.Length; i++)
        {
            BroadcastCharacterSanState state = states[i];
            if (state != null && san >= state.minSan && san <= state.maxSan)
            {
                return state;
            }
        }

        return null;
    }
}
