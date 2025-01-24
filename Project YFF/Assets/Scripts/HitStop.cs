using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class HitStop : MonoBehaviour
{
    private bool waiting = false;
    public void Stop(float duration)
    {
        if (waiting || Time.timeScale == 0f)
        {
            return;
        }
        Time.timeScale = 0.0f;
        StartCoroutine(wait(duration));
    }
    IEnumerator wait(float duration)
    {
        waiting = true;
        yield return new WaitForSecondsRealtime(duration);
        Time.timeScale = 1.0f;
        waiting = false;
    }
}
