using System;
using Save_System;
using UnityEngine;
using UnityEngine.UI;

public class Booster : MonoBehaviour
{
    public BoosterButton magnetBooster;
    public BoosterButton timeBooster;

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