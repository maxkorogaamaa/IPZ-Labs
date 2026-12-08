using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance { get; private set; }

    [Header("Налаштування звуку та графіки")]
    [Range(0f, 1f)]
    public float masterVolume = 0.8f;
    public int graphicsQualityIndex = 2; // 0 = Low, 1 = Medium, 2 = High тощо

    private const string VolumeKey = "Settings_MasterVolume";
    private const string QualityKey = "Settings_GraphicsQuality";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Load(); // Автоматичне завантаження налаштувань під час старту
    }

    public void SetVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        AudioListener.volume = masterVolume;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetVolume(masterVolume);
        }
    }

    public void SetGraphicsQuality(int qualityIndex)
    {
        graphicsQualityIndex = qualityIndex;
        QualitySettings.SetQualityLevel(graphicsQualityIndex, true);
    }

    public void Save()
    {
        PlayerPrefs.SetFloat(VolumeKey, masterVolume);
        PlayerPrefs.SetInt(QualityKey, graphicsQualityIndex);
        PlayerPrefs.Save();
        Debug.Log($"[SettingsManager] Збережено: Volume = {masterVolume}, Quality = {graphicsQualityIndex}");
    }

    public void Load()
    {
        masterVolume = PlayerPrefs.GetFloat(VolumeKey, 0.8f);
        graphicsQualityIndex = PlayerPrefs.GetInt(QualityKey, QualitySettings.GetQualityLevel());

        SetVolume(masterVolume);
        SetGraphicsQuality(graphicsQualityIndex);
        Debug.Log($"[SettingsManager] Завантажено: Volume = {masterVolume}, Quality = {graphicsQualityIndex}");
    }
}