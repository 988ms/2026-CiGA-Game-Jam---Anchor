using UnityEngine;

[System.Serializable]
public class MainStoryDayBackground
{
    [Tooltip("第几天显示这个物体。")]
    public int day = 1;

    [Tooltip("这一天对应显示的图片物体。")]
    public GameObject target;
}

public class MainStoryDayBackgroundSelector : MonoBehaviour
{
    [Tooltip("GameState.Data 还没有初始化时使用的兜底天数。")]
    [SerializeField, Range(1, 6)] private int fallbackDay = 1;

    [Tooltip("Day1-Day6 对应的图片物体；进入场景时只会显示当前天数对应项，其它隐藏。")]
    [SerializeField] private MainStoryDayBackground[] dayBackgrounds;

    private void Awake()
    {
        ApplyCurrentDay();
    }

    private void OnEnable()
    {
        ApplyCurrentDay();
    }

    public void ApplyCurrentDay()
    {
        if (dayBackgrounds == null)
            return;

        int currentDay = GetCurrentDay();
        for (int i = 0; i < dayBackgrounds.Length; i++)
        {
            MainStoryDayBackground item = dayBackgrounds[i];
            if (item == null || item.target == null)
                continue;

            item.target.SetActive(item.day == currentDay);
        }
    }

    private int GetCurrentDay()
    {
        if (GameState.Data == null)
            return fallbackDay;

        return Mathf.Clamp(GameState.CurrentDay, 1, 6);
    }
}
