using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsPanelUI : MonoBehaviour
{
    [Header("사운드 슬라이더")]
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("볼륨 값 표시 텍스트")]
    [SerializeField] private TextMeshProUGUI bgmValueText;
    [SerializeField] private TextMeshProUGUI sfxValueText;

    [Header("화면 설정 (선택)")]
    [SerializeField] private Toggle fullscreenToggle;

    void OnEnable()
    {
        if (AudioManager.Instance == null) return;

        if (bgmSlider != null)
        {
            bgmSlider.value = AudioManager.Instance.bgmVolume;
            UpdateBGMText(AudioManager.Instance.bgmVolume);
        }
        if (sfxSlider != null)
        {
            sfxSlider.value = AudioManager.Instance.sfxVolume;
            UpdateSFXText(AudioManager.Instance.sfxVolume);
        }
        if (fullscreenToggle != null)
            fullscreenToggle.isOn = Screen.fullScreen;
    }

    public void OnBGMSliderChanged(float value)
    {
        AudioManager.Instance?.SetBGMVolume(value);
        PlayerPrefs.SetFloat("BGMVolume", value);
        UpdateBGMText(value);
    }

    public void OnSFXSliderChanged(float value)
    {
        AudioManager.Instance?.SetSFXVolume(value);
        PlayerPrefs.SetFloat("SFXVolume", value);
        UpdateSFXText(value);
    }

    public void OnFullscreenToggleChanged(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
    }

    public void OnCloseClick()
    {
        PlayerPrefs.Save();
        gameObject.SetActive(false);
    }

    void UpdateBGMText(float value)
    {
        if (bgmValueText != null)
            bgmValueText.text = $"{Mathf.RoundToInt(value * 100)}%";
    }

    void UpdateSFXText(float value)
    {
        if (sfxValueText != null)
            sfxValueText.text = $"{Mathf.RoundToInt(value * 100)}%";
    }
}
