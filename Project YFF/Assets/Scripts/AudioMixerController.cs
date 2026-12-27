using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;

public class AudioMixerController : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;
    
    public void MasterSlider(float value)
    {
        audioMixer.SetFloat("MasterVolume", value);
    }

    public void MusicSlider(float value)
    {
        audioMixer.SetFloat("MusicVolume", value);
    }

    public void SFXSlider(float value)
    {
        audioMixer.SetFloat("SFXVolume", value);
    }

    private void Start()
    {
        PlayerSettings.LoadSettings();
        MasterSlider(PlayerSettings.settings.masterVolume);
        MusicSlider(PlayerSettings.settings.musicVolume);
        SFXSlider(PlayerSettings.settings.sfxVolume);
    }

    public void UpdateMixer()
    {
        PlayerSettings.LoadSettings();
        MasterSlider(PlayerSettings.settings.masterVolume);
        MusicSlider(PlayerSettings.settings.musicVolume);
        SFXSlider(PlayerSettings.settings.sfxVolume);
    }
}
