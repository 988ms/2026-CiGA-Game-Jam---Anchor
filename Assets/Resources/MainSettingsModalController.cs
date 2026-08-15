using System.Collections.Generic;
using UnityEngine;

public class MainSettingsModalController : MonoBehaviour
{
    [SerializeField] private GameObject audioPanel;
    [SerializeField] private GameObject windowPanel;
    [SerializeField] private GameObject modalInputBlocker;

    private readonly List<Collider2D> disabledColliders = new List<Collider2D>();
    private GameObject activePanel;

    private void Awake()
    {
        if (audioPanel != null)
            audioPanel.SetActive(false);

        if (windowPanel != null)
            windowPanel.SetActive(false);

        SetModalBlocked(false);
    }

    private void Update()
    {
        if (activePanel != null && !activePanel.activeInHierarchy)
            CloseActivePanel();
    }

    public void OpenAudioPanel()
    {
        OpenPanel(audioPanel);
    }

    public void OpenWindowPanel()
    {
        OpenPanel(windowPanel);
    }

    public void CloseActivePanel()
    {
        if (activePanel != null)
            activePanel.SetActive(false);

        activePanel = null;
        RestoreSceneColliders();
        SetModalBlocked(false);
    }

    private void OpenPanel(GameObject panel)
    {
        if (panel == null)
            return;

        if (audioPanel != null && audioPanel != panel)
            audioPanel.SetActive(false);

        if (windowPanel != null && windowPanel != panel)
            windowPanel.SetActive(false);

        panel.SetActive(true);
        activePanel = panel;
        SetModalBlocked(true);
        DisableSceneCollidersOutside(panel.transform);
    }

    private void SetModalBlocked(bool blocked)
    {
        if (modalInputBlocker != null)
            modalInputBlocker.SetActive(blocked);
    }

    private void DisableSceneCollidersOutside(Transform allowedRoot)
    {
        RestoreSceneColliders();

        Collider2D[] colliders = FindObjectsByType<Collider2D>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < colliders.Length; i++)
        {
            Collider2D collider = colliders[i];
            if (collider == null || !collider.enabled || collider.transform.IsChildOf(allowedRoot))
                continue;

            SpriteRenderer spriteRenderer = collider.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
                spriteRenderer.color = Color.white;

            collider.enabled = false;
            disabledColliders.Add(collider);
        }
    }

    private void RestoreSceneColliders()
    {
        for (int i = 0; i < disabledColliders.Count; i++)
        {
            if (disabledColliders[i] != null)
                disabledColliders[i].enabled = true;
        }

        disabledColliders.Clear();
    }
}
