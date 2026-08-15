using System.Collections;
using UnityEngine;

public class SceneAudioSequencePlayer : MonoBehaviour
{
    [Tooltip("进 Main 场景后先播放一次的 VHS 磁带转动音源。播放完成后会切到下面的 VHS 循环音源。")]
    [SerializeField] private AudioSource introSource;

    [Tooltip("VHS 磁带转动播放完毕后开始播放的循环音源。脚本会自动设置为循环播放。")]
    [SerializeField] private AudioSource loopSource;

    [Tooltip("进入 Main 场景后立刻开始循环播放的电台底噪音源。")]
    [SerializeField] private AudioSource backgroundLoopSource;

    [Tooltip("San 过低时播放随机音效使用的 AudioSource。")]
    [SerializeField] private AudioSource sanAudioSource;

    [Tooltip("San 低于阈值后会从这个列表中随机选择一个音效播放；播放完等待几秒后会再次随机选择，可以重复选到同一个。")]
    [SerializeField] private AudioClip[] sanRandomClips;

    [Tooltip("San 低于这个数值时才会启动 San 随机音效；San 大于或等于这个值时不播放。")]
    [SerializeField, Range(0, 100)] private int sanAudioTriggerThreshold = 30;

    [Tooltip("当 GameState.Data 还没有初始化时，用这个 San 值作为判断用的临时值。")]
    [SerializeField, Range(0, 100)] private int fallbackSanValue = 50;

    [Tooltip("每个 San 随机音效播放完后，下一次随机播放前等待的秒数范围。X 是最短等待，Y 是最长等待。")]
    [SerializeField] private Vector2 sanReplayDelayRange = new Vector2(2f, 4f);

    [Tooltip("San 随机音效的播放音量。0 为静音，1 为原始音量。")]
    [SerializeField, Range(0f, 1f)] private float sanAudioVolume = 1f;

    private void Start()
    {
        double startTime = AudioSettings.dspTime + 0.1d;
        double loopStartTime = startTime;

        if (introSource != null && introSource.clip != null)
        {
            introSource.playOnAwake = false;
            introSource.loop = false;
            introSource.Stop();
            introSource.PlayScheduled(startTime);
            loopStartTime = startTime + introSource.clip.length;
        }

        if (loopSource != null && loopSource.clip != null)
        {
            loopSource.playOnAwake = false;
            loopSource.loop = true;
            loopSource.Stop();
            loopSource.PlayScheduled(loopStartTime);
        }

        if (backgroundLoopSource != null && backgroundLoopSource.clip != null)
        {
            backgroundLoopSource.playOnAwake = false;
            backgroundLoopSource.loop = true;
            backgroundLoopSource.Stop();
            backgroundLoopSource.PlayScheduled(startTime);
        }

        StartSanRandomAudioLoop();
    }

    public void StartSanRandomAudioLoop()
    {
        int currentSan = GameState.Data != null ? GameState.Data.San : fallbackSanValue;
        if (currentSan >= sanAudioTriggerThreshold)
        {
            if (sanAudioSource != null)
            {
                sanAudioSource.Stop();
            }

            return;
        }

        if (sanAudioSource == null || sanRandomClips == null || sanRandomClips.Length == 0)
        {
            return;
        }

        StartCoroutine(PlaySanRandomAudioLoop());
    }

    private IEnumerator PlaySanRandomAudioLoop()
    {
        sanAudioSource.playOnAwake = false;
        sanAudioSource.loop = false;
        sanAudioSource.volume = sanAudioVolume;
        sanAudioSource.spatialBlend = 0f;

        while (enabled)
        {
            AudioClip clip = PickSanRandomClip();
            if (clip == null)
            {
                yield break;
            }

            sanAudioSource.Stop();
            sanAudioSource.clip = clip;
            sanAudioSource.Play();

            yield return new WaitForSeconds(clip.length + GetSanReplayDelay());
        }
    }

    private AudioClip PickSanRandomClip()
    {
        int validClipCount = 0;
        for (int i = 0; i < sanRandomClips.Length; i++)
        {
            if (sanRandomClips[i] != null)
            {
                validClipCount++;
            }
        }

        if (validClipCount == 0)
        {
            return null;
        }

        int targetIndex = Random.Range(0, validClipCount);
        for (int i = 0; i < sanRandomClips.Length; i++)
        {
            if (sanRandomClips[i] == null)
            {
                continue;
            }

            if (targetIndex == 0)
            {
                return sanRandomClips[i];
            }

            targetIndex--;
        }

        return sanRandomClips[0];
    }

    private float GetSanReplayDelay()
    {
        float minDelay = Mathf.Max(0f, sanReplayDelayRange.x);
        float maxDelay = Mathf.Max(minDelay, sanReplayDelayRange.y);
        return Random.Range(minDelay, maxDelay);
    }
}
