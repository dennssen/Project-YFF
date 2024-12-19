using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeleteOnStop : MonoBehaviour
{
    private AudioSource m_AudioSource;
    private bool hasPlayed = false;
    // Start is called before the first frame update
    void Start()
    {
        m_AudioSource = GetComponent<AudioSource>();
        if (m_AudioSource == null)
        {
            Destroy(GetComponent<DeleteOnStop>());
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (m_AudioSource.isPlaying)
        {
            hasPlayed = true;
        }
        if (!m_AudioSource.isPlaying && hasPlayed)
        {
            Destroy(gameObject);
        }
    }
}
