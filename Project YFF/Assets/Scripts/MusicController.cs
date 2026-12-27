using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public static class MusicState
{
    public static string NoState = "NoState";
    public static string EntryState = "EntryState";
    public static string LoopState = "LoopState";
    public static string ExitState = "ExitState";
} 

public class MusicController : MonoBehaviour
{
    private string currentState = MusicState.NoState;
    private AudioSource audioSource;
    public AudioClip entryClip;
    public AudioClip loopClip;
    public AudioClip exitClip;

    public bool startExit = false;

    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = entryClip;
        audioSource.loop = false;
        audioSource.Play();
        currentState = MusicState.EntryState;
        loopClip.LoadAudioData();
    }

    // Update is called once per frame
    void Update()
    {
        if (startExit && audioSource.loop)
        {
            audioSource.loop = false;
            currentState = MusicState.ExitState;
        }

        if (!audioSource.isPlaying && currentState == MusicState.EntryState)
        {
            audioSource.clip = loopClip;
            audioSource.loop = true;
            audioSource.Play();
            entryClip.UnloadAudioData();
            exitClip.LoadAudioData();
        }
        else if (!audioSource.isPlaying && currentState == MusicState.ExitState)
        {
            audioSource.clip = exitClip;
            audioSource.loop = false;
            audioSource.Play();
            currentState = MusicState.NoState;
            loopClip.UnloadAudioData();
        }
        else if (!audioSource.isPlaying && currentState == MusicState.NoState)
        {
            exitClip.UnloadAudioData();
        }
    }
}
