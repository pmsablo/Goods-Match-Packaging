using System;
using System.Collections;
using System.Collections.Generic;
using Save_System;
using UnityEngine;
using UnityEngine.UI;

public class SettingPanel : MonoBehaviour
{
    public SettingData haptic;
    public SettingData sfx;
    public SettingData music;

    void Start()
    {
        Init();
       
    }

    public void Init()
    {
        haptic.Change(SaveData.Instance.haptic==0);
        sfx.Change(SaveData.Instance.sfx==0);
        music.Change(SaveData.Instance.music==0);
        haptic.button.onClick.AddListener((() =>
        {
            SaveData.Instance.haptic = SaveData.Instance.haptic==0 ? 1 : 0;
            haptic.Change(SaveData.Instance.haptic==0);
            
        }));
        sfx.button.onClick.AddListener((() =>
        {
            SaveData.Instance.sfx = SaveData.Instance.sfx==0 ? 1 : 0;
            sfx.Change(SaveData.Instance.sfx==0);
            AudioManager.instance.SFXState();
        }));
        music.button.onClick.AddListener((() =>
        {
            SaveData.Instance.music = SaveData.Instance.music==0 ? 1 : 0;
            music.Change(SaveData.Instance.music==0);
            AudioManager.instance.Ambient();
        }));
    }
}

[Serializable]
public class SettingData
{
    public Sprite enable;
    public Sprite disable;
    public Button button;

    public void Change(bool _enable)
    {
        
        button.image.sprite = _enable ? enable : disable;
    }
}