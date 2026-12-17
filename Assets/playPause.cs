using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playPause : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    
    public void PlayPause()
    {
        if (audioSource.isPlaying)
        {
            audioSource.Pause();
        }
        else
        {
            audioSource.Play();
        }
    }
}
