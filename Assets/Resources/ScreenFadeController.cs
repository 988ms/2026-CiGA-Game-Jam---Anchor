using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(Canvas))]
[RequireComponent(typeof(CanvasGroup))]
[RequireComponent(typeof(Animator))]
public class ScreenFadeController : MonoBehaviour
{
    public static ScreenFadeController Instance { get; private set; }

    [SerializeField] private Canvas targetCanvas;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private Image overlayImage;
    [SerializeField] private Animator fadeAnimator;
    [SerializeField] private float defaultDuration = 0.5f;
    [SerializeField] private float defaultFadeInDuration = 0.5f;
    [SerializeField] private float startBlackHoldSeconds = 0.2f;
    [SerializeField] private bool matchMainCameraView = true;
    [SerializeField] private float overlayDistanceFromCamera = 1f;
    [SerializeField] private bool persistAcrossScenes;
    [SerializeField] private bool startBlack;
    [SerializeField] private bool fadeInOnStart;
    [SerializeField] private bool blockRaycastsDuringFade = true;
    [SerializeField] private string blackStateName = "Black";
    [SerializeField] private string transparentStateName = "Transparent";
    [SerializeField] private string fadeInStateName = "FadeIn";
    [SerializeField] private string fadeOutStateName = "FadeOut";

    private Coroutine fadeRoutine;
    private static bool sceneTransitionLocked;

    public bool IsFading { get; private set; }
    public static bool IsSceneTransitionLocked => sceneTransitionLocked;

    private void Reset()
    {
        EnsureComponents();
        SetAlpha(startBlack ? 1f : 0f);
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (persistAcrossScenes)
            DontDestroyOnLoad(gameObject);

        EnsureComponents();
        SetAlpha(startBlack ? 1f : canvasGroup.alpha);
        PlayInstantState(startBlack ? blackStateName : transparentStateName);
    }

    private void Start()
    {
        if (fadeInOnStart)
        {
            StartCoroutine(FadeInOnStartRoutine());
        }
        else if (sceneTransitionLocked)
        {
            ReleaseInputLock();
        }
    }

    private void LateUpdate()
    {
        if (matchMainCameraView)
            AlignToCameraView();
    }

    public static Coroutine FadeOutScene(float duration = -1f)
    {
        return EnsureInstance().FadeOut(duration);
    }

    public static Coroutine FadeInScene(float duration = -1f)
    {
        return EnsureInstance().FadeIn(duration);
    }

    public static Coroutine LoadSceneWithFade(string sceneName, float fadeOutDuration = -1f, float fadeInDuration = -1f)
    {
        if (sceneTransitionLocked)
            return null;

        ScreenFadeController controller = EnsureInstance();
        sceneTransitionLocked = true;
        controller.LockInput();
        return controller.StartCoroutine(controller.LoadSceneRoutine(sceneName, fadeOutDuration, fadeInDuration));
    }

    public static Coroutine LoadSceneWithFade(int buildIndex, float fadeOutDuration = -1f, float fadeInDuration = -1f)
    {
        if (sceneTransitionLocked)
            return null;

        ScreenFadeController controller = EnsureInstance();
        sceneTransitionLocked = true;
        controller.LockInput();
        return controller.StartCoroutine(controller.LoadSceneRoutine(buildIndex, fadeOutDuration, fadeInDuration));
    }

    public Coroutine FadeOut(float duration = -1f)
    {
        return PlayFadeAnimation(fadeOutStateName, duration >= 0f ? duration : defaultDuration);
    }

    public Coroutine FadeIn(float duration = -1f)
    {
        return PlayFadeAnimation(fadeInStateName, duration >= 0f ? duration : defaultFadeInDuration);
    }

    public Coroutine FadeTo(float targetAlpha, float duration = -1f)
    {
        return targetAlpha >= 0.5f ? FadeOut(duration) : FadeIn(duration);
    }

    public void SetAlpha(float alpha)
    {
        EnsureComponents();

        canvasGroup.alpha = Mathf.Clamp01(alpha);
        canvasGroup.blocksRaycasts = blockRaycastsDuringFade && canvasGroup.alpha > 0f;
        canvasGroup.interactable = canvasGroup.blocksRaycasts;
    }

    private void LockInput()
    {
        EnsureComponents();

        canvasGroup.blocksRaycasts = blockRaycastsDuringFade;
        canvasGroup.interactable = blockRaycastsDuringFade;

        if (overlayImage != null)
            overlayImage.raycastTarget = true;
    }

    private void ReleaseInputLock()
    {
        sceneTransitionLocked = false;

        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
        }
    }

    private static ScreenFadeController EnsureInstance()
    {
        if (Instance != null)
            return Instance;

        ScreenFadeController existing = FindFirstObjectByType<ScreenFadeController>();
        if (existing != null)
            return existing;

        ScreenFadeController prefab = Resources.Load<ScreenFadeController>("ScreenFadeCanvas");
        if (prefab == null)
            prefab = Resources.Load<ScreenFadeController>("prefab/ScreenFadeCanvas");

        if (prefab != null)
            return Instantiate(prefab);

        GameObject fadeObject = new GameObject("ScreenFadeCanvas");
        return fadeObject.AddComponent<ScreenFadeController>();
    }

    private Coroutine PlayFadeAnimation(string stateName, float duration)
    {
        EnsureComponents();

        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        fadeRoutine = StartCoroutine(PlayFadeAnimationRoutine(stateName, duration));
        return fadeRoutine;
    }

    private IEnumerator PlayFadeAnimationRoutine(string stateName, float duration)
    {
        IsFading = true;
        LockInput();

        if (fadeAnimator == null || fadeAnimator.runtimeAnimatorController == null)
        {
            SetAlpha(stateName == fadeOutStateName ? 1f : 0f);
        }
        else
        {
            float requestedDuration = Mathf.Max(0.01f, duration);
            float clipLength = GetAnimationClipLength(stateName, requestedDuration);
            fadeAnimator.speed = clipLength / requestedDuration;
            fadeAnimator.Play(stateName, 0, 0f);
            fadeAnimator.Update(0f);

            float elapsed = 0f;
            float timeout = requestedDuration + 0.25f;
            while (elapsed < timeout)
            {
                AnimatorStateInfo stateInfo = fadeAnimator.GetCurrentAnimatorStateInfo(0);
                if (stateInfo.IsName(stateName) && stateInfo.normalizedTime >= 1f)
                    break;

                yield return null;
                elapsed += Time.unscaledDeltaTime;
            }

            fadeAnimator.speed = 1f;
        }

        bool isFadeOut = stateName == fadeOutStateName;
        canvasGroup.blocksRaycasts = blockRaycastsDuringFade && (isFadeOut || sceneTransitionLocked);
        canvasGroup.interactable = canvasGroup.blocksRaycasts;
        IsFading = false;
        fadeRoutine = null;
    }

    private float GetAnimationClipLength(string clipName, float fallbackLength)
    {
        if (fadeAnimator == null || fadeAnimator.runtimeAnimatorController == null)
            return fallbackLength;

        AnimationClip[] clips = fadeAnimator.runtimeAnimatorController.animationClips;
        for (int i = 0; i < clips.Length; i++)
        {
            if (clips[i] != null && clips[i].name == clipName)
                return Mathf.Max(0.01f, clips[i].length);
        }

        return fallbackLength;
    }

    private IEnumerator FadeInOnStartRoutine()
    {
        SetAlpha(1f);
        PlayInstantState(blackStateName);

        if (startBlackHoldSeconds > 0f)
            yield return new WaitForSecondsRealtime(startBlackHoldSeconds);

        yield return FadeIn();
        ReleaseInputLock();
    }

    private void PlayInstantState(string stateName)
    {
        if (fadeAnimator == null || fadeAnimator.runtimeAnimatorController == null)
            return;

        fadeAnimator.speed = 1f;
        fadeAnimator.Play(stateName, 0, 0f);
        fadeAnimator.Update(0f);
    }

    private IEnumerator LoadSceneRoutine(string sceneName, float fadeOutDuration, float fadeInDuration)
    {
        yield return FadeOut(fadeOutDuration);

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        while (operation != null && !operation.isDone)
            yield return null;
    }

    private IEnumerator LoadSceneRoutine(int buildIndex, float fadeOutDuration, float fadeInDuration)
    {
        yield return FadeOut(fadeOutDuration);

        AsyncOperation operation = SceneManager.LoadSceneAsync(buildIndex);
        while (operation != null && !operation.isDone)
            yield return null;
    }

    private void EnsureComponents()
    {
        if (targetCanvas == null)
            targetCanvas = GetComponent<Canvas>();

        targetCanvas.renderMode = matchMainCameraView ? RenderMode.WorldSpace : RenderMode.ScreenSpaceOverlay;
        targetCanvas.sortingOrder = 32767;
        targetCanvas.overrideSorting = true;

        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();

        if (fadeAnimator == null)
            fadeAnimator = GetComponent<Animator>();

        fadeAnimator.updateMode = AnimatorUpdateMode.UnscaledTime;

        if (overlayImage == null)
            overlayImage = GetComponentInChildren<Image>(true);

        if (overlayImage == null)
            overlayImage = CreateOverlayImage();

        overlayImage.color = Color.black;
        overlayImage.raycastTarget = true;

        if (matchMainCameraView)
            AlignToCameraView();
    }

    private void AlignToCameraView()
    {
        Camera targetCamera = Camera.main;
        if (targetCamera == null)
            targetCamera = FindFirstObjectByType<Camera>();

        if (targetCamera == null)
            return;

        RectTransform rectTransform = GetComponent<RectTransform>();
        if (rectTransform == null)
            return;

        float distance = Mathf.Max(0.01f, overlayDistanceFromCamera);
        float height = targetCamera.orthographic
            ? targetCamera.orthographicSize * 2f
            : 2f * distance * Mathf.Tan(targetCamera.fieldOfView * 0.5f * Mathf.Deg2Rad);
        float width = height * targetCamera.aspect;

        targetCanvas.worldCamera = targetCamera;
        transform.position = targetCamera.transform.position + targetCamera.transform.forward * distance;
        transform.rotation = targetCamera.transform.rotation;
        transform.localScale = Vector3.one;

        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.sizeDelta = new Vector2(width, height);
        rectTransform.anchoredPosition = Vector2.zero;

        if (overlayImage == null)
            return;

        RectTransform overlayRect = overlayImage.GetComponent<RectTransform>();
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.offsetMin = Vector2.zero;
        overlayRect.offsetMax = Vector2.zero;
    }

    private Image CreateOverlayImage()
    {
        GameObject overlayObject = new GameObject("BlackOverlay");
        overlayObject.transform.SetParent(transform, false);

        RectTransform rectTransform = overlayObject.AddComponent<RectTransform>();
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;

        return overlayObject.AddComponent<Image>();
    }
}
