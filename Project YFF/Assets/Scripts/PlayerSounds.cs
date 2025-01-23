using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class PlayerSounds : MonoBehaviour
{
    [Header("Placement")]
    [SerializeField] private Transform soundsParent;
    [SerializeField] private AudioMixerGroup sfxGroup;
    [Header("Clips")]
    public AudioClip jumpAudio;
    public AudioClip coreExplotionAudio;
    public AudioClip dashAudio;
    public AudioClip groundPoundAudio;
    public AudioClip wallKickAudio;
    public AudioClip slidingAudio;
    public AudioClip thrusterAudio;
 
    public void StopAll()
    {
        for (int i = 0; i < soundsParent.childCount; i++)
        {
            Destroy(soundsParent.GetChild(i).gameObject);
        }
    }

    public void StopClips(string clipName)
    {
        for (int i = 0; i < soundsParent.childCount; i++)
        {
            if (soundsParent.GetChild(i).name.Contains(clipName))
            {
                Destroy(soundsParent.GetChild(i).gameObject);
            }
        }
    }

    private bool IsPlaying(string clipName)
    {
        for (int i = 0; i < soundsParent.childCount; i++)
        {
            if (!soundsParent.GetChild(i).name.Contains(clipName))
            {
                continue;
            }
            return true;
        }
        return false;
    }

    private void PlayAudio(AudioClip audioClip, bool loop)
    {
        if (loop && IsPlaying(audioClip.name))
        {
            return;
        }
        GameObject soundObject = new GameObject(audioClip.name);
        soundObject.transform.parent = soundsParent;
        soundObject.transform.localPosition = Vector3.zero;

        AudioSource source = soundObject.AddComponent<AudioSource>();
        soundObject.AddComponent<DeleteOnStop>();

        source.outputAudioMixerGroup = sfxGroup;
        source.pitch = Random.Range(0.9f, 1.1f);
        source.playOnAwake = false;
        source.loop = loop;
        source.clip = audioClip;
        source.Play();
    }

    public void Jump()
    {
        PlayAudio(jumpAudio, false);
    }

    public void Dash()
    {
        PlayAudio(dashAudio, false);
    }

    public void GroundPound()
    {
        PlayAudio(groundPoundAudio, false);
    }

    public void WallKick()
    {
        PlayAudio(wallKickAudio, false);
    }

    public void CoreExplosion()
    {
        PlayAudio(coreExplotionAudio, false);
    }
    public void Sliding()
    {
        PlayAudio(slidingAudio, true);
    }

    public void Thruster()
    {
        PlayAudio(thrusterAudio, true);
    }
}
