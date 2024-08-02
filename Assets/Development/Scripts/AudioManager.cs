using System;
using System.Collections;
using System.Collections.Generic;
using Save_System;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public List<AudioClip> Clips;

    public AudioSource Source;
    public AudioSource SourceBG;

    public static AudioManager instance;

    void Awake()
    {
        instance = this;
    }


    public void SFXState()
    {
        Source.mute = SaveData.Instance.sfx != 0;

    } 
    public void Ambient()
    {
        SourceBG.mute = SaveData.Instance.music != 0;

    }
    void Start()
    {
       
        SFXState();
        Ambient();
    }

    public void AddSound()
    {
        PlaySound(0,1);
    }
    public void ThrowSound()
    {
        PlaySound(1,1);
    }
    public void BoxIn()
    {
        PlaySound(2,1);
    }
    public void BoxOut()
    {
        PlaySound(3,1);
    }  
    public void ItemPick()
    {
        PlaySound(4,1);
    } 
    public void ButtonClick()
    {
        PlaySound(5,1);
        HapticsController.Instance.PlayHaptic();
    } 
    public void ItemHit()
    {
        PlaySound(6,1);
        HapticsController.Instance.PlayHaptic();
    } 
    public void TakeItem()
    {
        PlaySound(7,1);
        HapticsController.Instance.PlayHaptic();
    } 
    public void Win()
    {
        PlaySound(9,1);
        HapticsController.Instance.PlayHaptic();
    }
    public void Fail()
    {
        PlaySound(11,1);
        HapticsController.Instance.PlayHaptic();
    }
    public void DropItem()
    {
        PlaySound(11,1);
        HapticsController.Instance.PlayHaptic();
    }
    public void OrderComplete()
    {
        PlaySound(8,1);
        HapticsController.Instance.PlayHaptic();
    }
    
    public void PlaySound(int index, float volunme)
    {
        Source.PlayOneShot(Clips[index],volunme);
    }

    void OnDisable()
    {
      SaveSystem.SaveProgress();  
    }

    void OnApplicationQuit()
    {
        SaveSystem.SaveProgress();  
    }

    void OnApplicationPause(bool pauseStatus)
    {
        SaveSystem.SaveProgress();  
    }
}
