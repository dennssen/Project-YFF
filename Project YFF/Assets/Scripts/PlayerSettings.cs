using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Settings
{
    public float masterVolume = Mathf.Log10(0.5f) * 20f;
    public float sfxVolume = Mathf.Log10(0.5f) * 20f;
    public float musicVolume = Mathf.Log10(0.5f) * 20f;
    public bool fullScreen = true;
    public bool vSync = true;
    public int framerate = 60;
}

public class PlayerSettings : MonoBehaviour
{
    public static Settings settings = new Settings();

    private const string MasterVolumeKey = "MasterVolume";
    private const string SfxVolumeKey = "SfxVolume";
    private const string MusicVolumeKey = "MusicVolume";
    private const string FullscreenKey = "fullscreen";
    private const string VSyncKey = "vSync";
    private const string FramerateKey = "Framerate";

    public static void SaveSettings()
    {
        PlayerPrefs.SetFloat(MasterVolumeKey, settings.masterVolume);
        PlayerPrefs.SetFloat(SfxVolumeKey, settings.sfxVolume);
        PlayerPrefs.SetFloat(MusicVolumeKey, settings.musicVolume);
        PlayerPrefs.SetInt(FullscreenKey, settings.fullScreen ? 1 : 0);
        PlayerPrefs.SetInt(VSyncKey, settings.vSync ? 1 : 0);
        PlayerPrefs.SetInt(FramerateKey, settings.framerate);
        PlayerPrefs.Save();
    }

    public static void LoadSettings()
    {
        if (PlayerPrefs.HasKey(MasterVolumeKey))
        {
            settings.masterVolume = PlayerPrefs.GetFloat(MasterVolumeKey);
            settings.sfxVolume = PlayerPrefs.GetFloat(SfxVolumeKey);
            settings.musicVolume = PlayerPrefs.GetFloat(MusicVolumeKey);
            settings.fullScreen = UtilityClass.IntToBool(PlayerPrefs.GetInt(FullscreenKey));
            settings.vSync = UtilityClass.IntToBool(PlayerPrefs.GetInt(VSyncKey));
            settings.framerate = PlayerPrefs.GetInt(FramerateKey);
        }
        else
        {
            SaveSettings(); // Save default values to PlayerPrefs
            LoadSettings();
        }
    }

    public static void ResetSettings()
    {
        settings = new Settings();
        SaveSettings();
    }
}
