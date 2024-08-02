using System;
using Save_System;
using UnityEngine;
using UnityEngine.UI;

public class Booster : MonoBehaviour
{
    public BoosterButton magnetBooster;
    public BoosterButton timeBooster;

    public void Start()
    {
        magnetBooster.button.image.sprite = magnetBooster.locked;
        timeBooster.button.image.sprite = timeBooster.locked;
        if (SaveData.Instance.currentLevel>=2)
        {
            magnetBooster.button.image.sprite = magnetBooster.unlock;
        }
        if (SaveData.Instance.currentLevel >= 7)
        {
            timeBooster.button.image.sprite = timeBooster.unlock;
        }
        
    }

    public void MagnetBooster()
    {
        SaveData.Instance.isMagnet +=1;
    } 
    public void TimeBooster()
    {
        SaveData.Instance.isTime +=1;
    }
}

[Serializable]
public class BoosterButton
{
    public Button button;
    public Sprite unlock;
    public Sprite locked;
}