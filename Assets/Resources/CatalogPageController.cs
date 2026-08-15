using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class CatalogPageController : MonoBehaviour
{
    [System.Serializable]
    public class CatalogPage
    {
        public Sprite photo;
        public string chineseName;
        public string englishName;
        [Range(0, 5)] public int dangerLevel;
        [TextArea(1, 3)] public string firstSighting;
        [TextArea(2, 6)] public string appearanceFeatures;
        [TextArea(2, 6)] public string actionMode;
    }

    [Header("Pages")]
    [SerializeField] private CatalogPage[] pages;

    [Header("Display")]
    [SerializeField] private SpriteRenderer photoRenderer;
    [SerializeField] private TMP_Text chineseNameText;
    [SerializeField] private TMP_Text englishNameText;
    [SerializeField] private TMP_Text firstSightingText;
    [SerializeField] private TMP_Text appearanceFeaturesText;
    [SerializeField] private TMP_Text actionModeText;
    [SerializeField] private GameObject arrowLeft;
    [SerializeField] private GameObject arrowRight;
    [SerializeField] private SpriteRenderer[] levelIcons;

    [Header("Scene")]
    [SerializeField] private string startSceneName = "Start";

    private int currentPageIndex;

    private void Awake()
    {
        ShowPage(0);
    }

    public void NextPage()
    {
        ShowPage(currentPageIndex + 1);
    }

    public void NextPageEvent(BaseEventData eventData)
    {
        NextPage();
    }

    public void PreviousPage()
    {
        ShowPage(currentPageIndex - 1);
    }

    public void PreviousPageEvent(BaseEventData eventData)
    {
        PreviousPage();
    }

    public void ExitToStart()
    {
        SceneManager.LoadScene(startSceneName);
    }

    public void ExitToStartEvent(BaseEventData eventData)
    {
        ExitToStart();
    }

    public void ShowPage(int pageIndex)
    {
        if (pages == null || pages.Length == 0)
        {
            return;
        }

        currentPageIndex = Mathf.Clamp(pageIndex, 0, pages.Length - 1);
        CatalogPage page = pages[currentPageIndex];

        if (photoRenderer != null)
        {
            photoRenderer.sprite = page.photo;
        }

        if (chineseNameText != null)
        {
            chineseNameText.text = page.chineseName;
        }

        if (englishNameText != null)
        {
            englishNameText.text = page.englishName;
        }

        if (firstSightingText != null)
        {
            firstSightingText.text = page.firstSighting;
        }

        if (appearanceFeaturesText != null)
        {
            appearanceFeaturesText.text = page.appearanceFeatures;
        }

        if (actionModeText != null)
        {
            actionModeText.text = page.actionMode;
        }

        if (arrowLeft != null)
        {
            arrowLeft.SetActive(currentPageIndex > 0);
        }

        if (arrowRight != null)
        {
            arrowRight.SetActive(currentPageIndex < pages.Length - 1);
        }

        UpdateDangerLevel(page.dangerLevel);
    }

    private void UpdateDangerLevel(int dangerLevel)
    {
        if (levelIcons == null)
        {
            return;
        }

        for (int i = 0; i < levelIcons.Length; i++)
        {
            if (levelIcons[i] != null)
            {
                levelIcons[i].gameObject.SetActive(i < dangerLevel);
            }
        }
    }
}
