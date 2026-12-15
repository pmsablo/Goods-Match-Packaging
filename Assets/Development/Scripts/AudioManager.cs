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

    // Volumes are balanced per sound: the clips have very different loudness, so playing all of them at 1.0 was noisy.
    public void AddSound()
    {
        PlaySound(0, 0.7f);
    }
    public void ThrowSound()
    {
        PlaySound(1, 0.45f);
    }
    public void BoxIn()
    {
        PlaySound(2, 0.45f);
    }
    public void BoxOut()
    {
        PlaySound(3, 0.35f);
    }
    public void ItemPick()
    {
        PlaySound(4, 0.55f);
    }
    public void ButtonClick()
    {
        PlaySound(5, 0.9f);
        HapticsController.Instance.PlayHaptic();
    }
    public void ItemHit()
    {
        PlaySound(6, 0.6f);
        HapticsController.Instance.PlayHaptic();
    }
    public void TakeItem()
    {
        PlaySound(7, 0.5f);
        HapticsController.Instance.PlayHaptic();
    }
    public void Win()
    {
        // The level fanfare plays alone: cut whatever is still ringing and duck the music under it.
        Source.Stop();
        PlaySound(8, 0.75f);
        DuckMusic(3f);
        HapticsController.Instance.PlayHaptic();
    }
    public void Fail()
    {
        PlaySound(6, 0.6f); // there is no fail clip in the list (index 11 did not exist and threw)
        HapticsController.Instance.PlayHaptic();
    }
    public void DropItem()
    {
        PlaySound(10, 0.5f); // was index 11, which does not exist
        HapticsController.Instance.PlayHaptic();
    }
    public void OrderComplete()
    {
        // A finished order gets the short jingle, not the 3 s level fanfare it used to play every time.
        PlaySound(9, 0.55f);
        DuckMusic(1.5f);
        HapticsController.Instance.PlayHaptic();
    }

    [Tooltip("The same sound will not restart within this many seconds, so bursts don't stack into noise.")]
    public float repeatCooldown = 0.08f;
    [Range(0f, 1f)] public float duckedMusicVolume = 0.35f;
    private readonly Dictionary<int, float> _lastPlayed = new Dictionary<int, float>();
    private float _musicVolume = -1f;
    private Coroutine _duck;

    public void PlaySound(int index, float volunme)
    {
        if (Source == null || Clips == null || index < 0 || index >= Clips.Count || Clips[index] == null) return;
        if (_lastPlayed.TryGetValue(index, out var last) && Time.unscaledTime - last < repeatCooldown) return;
        _lastPlayed[index] = Time.unscaledTime;
        Source.PlayOneShot(Clips[index], volunme);
    }

    private void DuckMusic(float seconds)
    {
        if (SourceBG == null) return;
        if (_musicVolume < 0f) _musicVolume = SourceBG.volume;
        if (_duck != null) StopCoroutine(_duck);
        _duck = StartCoroutine(Duck(seconds));
    }

    private IEnumerator Duck(float seconds)
    {
        SourceBG.volume = _musicVolume * duckedMusicVolume;
        yield return new WaitForSecondsRealtime(seconds);
        for (float t = 0f; t < 0.5f; t += Time.unscaledDeltaTime)
        {
            SourceBG.volume = Mathf.Lerp(_musicVolume * duckedMusicVolume, _musicVolume, t / 0.5f);
            yield return null;
        }
        SourceBG.volume = _musicVolume;
        _duck = null;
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
