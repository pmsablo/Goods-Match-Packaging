using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public List<AudioClip> Clips;

    public AudioSource Source;

    public static AudioManager instance;

    void Start()
    {
        instance = this;
    }

    public void AddSound()
    {
        PlaySound(0,1);
    }
    public void ThrowSound()
    {
        PlaySound(1,1);
    }
    public void PlaySound(int index, float volunme)
    {
        Source.PlayOneShot(Clips[index],volunme);
    }
}
