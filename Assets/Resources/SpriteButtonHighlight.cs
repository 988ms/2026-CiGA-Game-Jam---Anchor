using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(SpriteRenderer))]
public class SpriteButtonHighlight : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color highlightedColor = new Color(1f, 0.92f, 0.45f, 1f);
    [SerializeField] private Color pressedColor = new Color(0.85f, 0.72f, 0.25f, 1f);

    private SpriteRenderer spriteRenderer;
    private bool isPointerInside;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        ApplyColor(normalColor);
    }

    private void OnEnable()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        isPointerInside = false;
        ApplyColor(normalColor);
    }

    private void OnDisable()
    {
        isPointerInside = false;
        ApplyColor(normalColor);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isPointerInside = true;
        ApplyColor(highlightedColor);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isPointerInside = false;
        ApplyColor(normalColor);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        ApplyColor(pressedColor);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        ApplyColor(isPointerInside ? highlightedColor : normalColor);
    }

    private void ApplyColor(Color color)
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = color;
        }
    }
}
