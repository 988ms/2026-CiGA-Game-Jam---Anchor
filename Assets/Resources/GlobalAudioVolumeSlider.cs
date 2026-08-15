using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Collider2D))]
public class GlobalAudioVolumeSlider : MonoBehaviour, IPointerDownHandler, IDragHandler
{
    private const string VolumePrefKey = "GGUM_MasterVolume";

    [SerializeField] private float maxVolumeLocalX = 1.76f;
    [SerializeField] private float minVolumeLocalX = -0.65f;
    [SerializeField] private Camera targetCamera;

    private void Awake()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;

        SetVolume(PlayerPrefs.GetFloat(VolumePrefKey, AudioListener.volume));
        UpdatePositionFromVolume(AudioListener.volume);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        UpdateVolumeFromPointer(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        UpdateVolumeFromPointer(eventData);
    }

    private void UpdateVolumeFromPointer(PointerEventData eventData)
    {
        if (targetCamera == null)
            targetCamera = Camera.main;

        if (targetCamera == null || transform.parent == null)
            return;

        Vector3 screenPosition = new Vector3(eventData.position.x, eventData.position.y, Mathf.Abs(targetCamera.transform.position.z - transform.position.z));
        Vector3 worldPosition = targetCamera.ScreenToWorldPoint(screenPosition);
        Vector3 localPosition = transform.parent.InverseTransformPoint(worldPosition);
        float localX = Mathf.Clamp(localPosition.x, minVolumeLocalX, maxVolumeLocalX);

        Vector3 currentLocalPosition = transform.localPosition;
        currentLocalPosition.x = localX;
        transform.localPosition = currentLocalPosition;

        float volume = Mathf.InverseLerp(minVolumeLocalX, maxVolumeLocalX, localX);
        SetVolume(volume);
    }

    private void UpdatePositionFromVolume(float volume)
    {
        Vector3 localPosition = transform.localPosition;
        localPosition.x = Mathf.Lerp(minVolumeLocalX, maxVolumeLocalX, Mathf.Clamp01(volume));
        transform.localPosition = localPosition;
    }

    private void SetVolume(float volume)
    {
        float clampedVolume = Mathf.Clamp01(volume);
        AudioListener.volume = clampedVolume;
        PlayerPrefs.SetFloat(VolumePrefKey, clampedVolume);
        PlayerPrefs.Save();
    }
}
