using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class SettingsController : MonoBehaviour
{
    [SerializeField]
    private AudioMixerController mixerController;
    [SerializeField]
    private Slider masterSlider;
    [SerializeField]
    private Slider musicSlider;
    [SerializeField]
    private Slider SfxSlider;
    private float masterVolume;
    private float musicVolume;
    private float sfxVolume;

    [SerializeField]
    private Toggle fullscreenToggle;
    [SerializeField]
    private Toggle vSyncToggle;
    [SerializeField]
    private Slider framerateSlider;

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
        PlayerSettings.settings.fullScreen = fullscreenToggle.isOn;
        PlayerSettings.settings.vSync = vSyncToggle.isOn;
        PlayerSettings.settings.framerate = (int)framerateSlider.value;

        PlayerSettings.SaveSettings();
        EnableSettings();
    }

    private void EnableSettings()
    {
        mixerController.UpdateMixer();
        Screen.fullScreen = fullscreenToggle.isOn;
        if ((int)framerateSlider.value == 500)
        {
            Application.targetFrameRate = -1;
        }
        else
        {
            Application.targetFrameRate = (int)framerateSlider.value;
        }
        if (vSyncToggle.isOn)
        {
            QualitySettings.vSyncCount = 1;
        }
        else
        {
            QualitySettings.vSyncCount = 0;
        }
    }

    private void Start()
    {
        PlayerSettings.LoadSettings();
        masterSlider.value = Mathf.Pow(10, PlayerSettings.settings.masterVolume / 20);
        musicSlider.value = Mathf.Pow(10, PlayerSettings.settings.musicVolume / 20);
        SfxSlider.value = Mathf.Pow(10, PlayerSettings.settings.sfxVolume / 20);
        fullscreenToggle.isOn = PlayerSettings.settings.fullScreen;
        vSyncToggle.isOn = PlayerSettings.settings.vSync;
        framerateSlider.value = PlayerSettings.settings.framerate;

        EnableSettings();
    }
}
