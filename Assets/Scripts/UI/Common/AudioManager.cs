using UnityEngine;
using System.Collections;

// AudioSource: 소리를 재생하는 Unity 컴포넌트. BGM용 1개, SFX용 1개를 코드로 자동 생성함
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    private AudioSource _bgmSource;
    private AudioSource _sfxSource;

    [Range(0f, 1f)] public float bgmVolume = 0.7f;
    [Range(0f, 1f)] public float sfxVolume = 1.0f;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        _bgmSource       = gameObject.AddComponent<AudioSource>();
        _sfxSource       = gameObject.AddComponent<AudioSource>();
        _bgmSource.loop   = true;
        _bgmSource.volume = bgmVolume;
        _sfxSource.volume = sfxVolume;
    }

    // BGM 재생 — 이미 같은 클립이 재생 중이면 무시
    public void PlayBGM(AudioClip clip)
    {
        if (clip == null || (_bgmSource.clip == clip && _bgmSource.isPlaying)) return;
        _bgmSource.clip = clip;
        _bgmSource.Play();
    }

    public void StopBGM() => _bgmSource.Stop();

    // SFX 재생 — PlayOneShot은 겹쳐서 재생 가능 (발소리, 버튼음 등에 적합)
    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;
        _sfxSource.PlayOneShot(clip, sfxVolume);
    }

    public void SetBGMVolume(float volume)
    {
        bgmVolume        = Mathf.Clamp01(volume);
        _bgmSource.volume = bgmVolume;
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
    }

    // BGM 볼륨을 서서히 줄여서 끔 (씬 전환 등에 활용)
    public void FadeBGMOut(float duration = 1f) => StartCoroutine(FadeBGM(_bgmSource.volume, 0f, duration));
    public void FadeBGMIn(float duration  = 1f) => StartCoroutine(FadeBGM(0f, bgmVolume, duration));

    private IEnumerator FadeBGM(float from, float to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed          += Time.deltaTime;
            _bgmSource.volume = Mathf.Lerp(from, to, elapsed / duration);
            yield return null;
        }
        _bgmSource.volume = to;
    }
}
