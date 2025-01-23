using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingsController : MonoBehaviour
{
    [SerializeField]
    private Slider masterSlider;
    [SerializeField]
    private Slider musicSlider;
    [SerializeField]
    private Slider SfxSlider;
    private float masterVolume;
    private float musicVolume;
    private float sfxVolume;

    public void SetSFX(float volume)
    {
        sfxVolume = Mathf.Log10(volume) * 20;
    }
    public void SetMusic(float volume)
    {
        musicVolume = Mathf.Log10(volume) * 20;
    }
    public void SetMaster(float volume)
    {
        masterVolume = Mathf.Log10(volume) * 20;
    }

    public void SaveSettings()
    {
        PlayerSettings.settings.masterVolume = masterVolume;
        PlayerSettings.settings.musicVolume = musicVolume;
        PlayerSettings.settings.sfxVolume = sfxVolume;
        PlayerSettings.SaveSettings();
    }

    private void Start()
    {
        PlayerSettings.LoadSettings();
        masterVolume = PlayerSettings.settings.masterVolume;
        musicVolume = PlayerSettings.settings.musicVolume;
        sfxVolume = PlayerSettings.settings.sfxVolume;
        float reversedMaster = Mathf.Pow(10, masterVolume / 20);
        float reversedMusic = Mathf.Pow(10, musicVolume / 20);
        float reversedSfx = Mathf.Pow(10, sfxVolume / 20);
        masterSlider.value = reversedMaster;
        musicSlider.value = reversedMusic;
        SfxSlider.value = reversedSfx;
    }
}
