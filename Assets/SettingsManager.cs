using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsManager : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject mainMenuPanel;

    [Header("Audio")]
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private TextMeshProUGUI masterVolumeText;

    [Header("Brightness")]
    [SerializeField] private Slider brightnessSlider;
    [SerializeField] private TextMeshProUGUI brightnessText;
    [SerializeField] private Image brightnessOverlay;

    [Header("Sensitivity")]
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private TextMeshProUGUI sensitivityText;

    private float defaultVolume = 1f;
    private float defaultBrightness = 1f;
    private float defaultSensitivity = 30f;
    private bool isInitializing = false;

    void Start()
    {
        if (settingsPanel == null)
        {
            Destroy(gameObject);
            return;
        }

        isInitializing = true;

        settingsPanel.SetActive(false);

        float volume = PlayerPrefs.GetFloat("MasterVolume", defaultVolume);
        float brightness = PlayerPrefs.GetFloat("Brightness", defaultBrightness);
        float sensitivity = PlayerPrefs.GetFloat("Sensitivity", defaultSensitivity);
        if (sensitivity <= 0f) sensitivity = defaultSensitivity;

        if (masterVolumeSlider != null)
        {
            masterVolumeSlider.onValueChanged.RemoveAllListeners();
            masterVolumeSlider.value = volume;
            masterVolumeSlider.onValueChanged.AddListener(OnVolumeChanged);
        }
        if (brightnessSlider != null)
        {
            brightnessSlider.onValueChanged.RemoveAllListeners();
            brightnessSlider.value = brightness;
            brightnessSlider.onValueChanged.AddListener(OnBrightnessChanged);
        }
        if (sensitivitySlider != null)
        {
            sensitivitySlider.onValueChanged.RemoveAllListeners();
            sensitivitySlider.value = sensitivity;
            sensitivitySlider.onValueChanged.AddListener(OnSensitivityChanged);
        }

        ApplyVolume(volume);
        ApplyBrightness(brightness);
        ApplySensitivity(sensitivity);

        isInitializing = false;
    }

    public void OpenSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(true);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        GameObject pausePanel = GameObject.Find("PausePanel");
        if (pausePanel != null)
            pausePanel.SetActive(true);
        else if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);

        SaveSettings();
    }

    public void OnVolumeChanged(float value)
    {
        if (isInitializing) return;
        ApplyVolume(value);
    }

    private void ApplyVolume(float value)
    {
        AudioListener.volume = value;
        if (masterVolumeText != null)
            masterVolumeText.text = $"{Mathf.RoundToInt(value * 100)}%";
    }

    public void OnBrightnessChanged(float value)
    {
        if (isInitializing) return;
        ApplyBrightness(value);
    }

    private void ApplyBrightness(float value)
    {
        if (brightnessOverlay != null)
        {
            Color c = brightnessOverlay.color;
            c.a = Mathf.Clamp(1f - value, 0f, 0.8f);
            brightnessOverlay.color = c;
        }
        if (brightnessText != null)
            brightnessText.text = $"{Mathf.RoundToInt(value * 100)}%";
    }

    public void OnSensitivityChanged(float value)
    {
        if (isInitializing) return;
        ApplySensitivity(value);
    }

    private void ApplySensitivity(float value)
    {
        if (value <= 0f) value = defaultSensitivity;
        PlayerPrefs.SetFloat("Sensitivity", value);
        if (sensitivityText != null)
            sensitivityText.text = $"{Mathf.RoundToInt(value)}";
    }

    private void SaveSettings()
    {
        if (masterVolumeSlider != null)
            PlayerPrefs.SetFloat("MasterVolume", masterVolumeSlider.value);
        if (brightnessSlider != null)
            PlayerPrefs.SetFloat("Brightness", brightnessSlider.value);
        if (sensitivitySlider != null)
            PlayerPrefs.SetFloat("Sensitivity", sensitivitySlider.value);
        PlayerPrefs.Save();
    }
}