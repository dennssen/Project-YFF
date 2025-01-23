using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Settings
{
    public float masterVolume = Mathf.Log10(0.5f) * 20f;
    public float sfxVolume = Mathf.Log10(0.5f) * 20f;
    public float musicVolume = Mathf.Log10(0.5f) * 20f;
}

public class PlayerSettings : MonoBehaviour
{
    public static Settings settings = new Settings();

    private const string MasterVolumeKey = "MasterVolume";
    private const string SfxVolumeKey = "SfxVolume";
    private const string MusicVolumeKey = "MusicVolume";

    public static void SaveSettings()
    {
        PlayerPrefs.SetFloat(MasterVolumeKey, settings.masterVolume);
        PlayerPrefs.SetFloat(SfxVolumeKey, settings.sfxVolume);
        PlayerPrefs.SetFloat(MusicVolumeKey, settings.musicVolume);
        PlayerPrefs.Save();
    }

    public static void LoadSettings()
    {
        if (PlayerPrefs.HasKey(MasterVolumeKey))
        {
            settings.masterVolume = PlayerPrefs.GetFloat(MasterVolumeKey);
            settings.sfxVolume = PlayerPrefs.GetFloat(SfxVolumeKey);
            settings.musicVolume = PlayerPrefs.GetFloat(MusicVolumeKey);
        }
        else
        {
            SaveSettings(); // Save default values to PlayerPrefs
        }
    }

    public static void ResetSettings()
    {
        settings = new Settings();
        SaveSettings();
    }
}
