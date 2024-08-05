using System;
using DefaultNamespace;
using Save_System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Booster : MonoBehaviour
{
    public BoosterButton magnetBooster;
    public BoosterButton timeBooster;
    private bool isMagnetAvailable = true;
    private bool isTimeBoosterAvailable = true;
    public TextMeshProUGUI mainTexxt;
    public void Start()
    {
        magnetBooster.button.image.sprite = magnetBooster.locked;
        timeBooster.button.image.sprite = timeBooster.locked;
        mainTexxt.text = GameEconomy.GameCash.ToString();
        if (SaveData.Instance.level >= 2)
        {
            if (SaveData.Instance.level == 2)
            {
                SaveData.Instance.isMagnetAvailable = true;
                magnetBooster.button.image.sprite = magnetBooster.unlock;
            }
            else
            {
                magnetBooster.priceObject.SetActive(true);
                magnetBooster.Text.text = magnetBooster.price.ToString();
                if (GameEconomy.GameCash.ToInt()>=magnetBooster.price)
                {
                    magnetBooster.button.image.sprite = magnetBooster.unlock;
                }
                else
                {
                    magnetBooster.button.image.sprite = magnetBooster.grayUnlocked;
                    magnetBooster.button.interactable = false;
                }
            }
           
        }
        if (SaveData.Instance.level >= 7)
        {
            if (SaveData.Instance.level == 7)
            {
                SaveData.Instance.isMagnetAvailable = true;
                timeBooster.button.image.sprite = timeBooster.unlock;
            }  
            else
            {
                timeBooster.priceObject.SetActive(true);
                timeBooster.Text.text = timeBooster.price.ToString();
                if (GameEconomy.GameCash.ToInt()>=timeBooster.price)
                {
                    timeBooster.button.image.sprite = timeBooster.unlock;
                }
                else
                {
                    timeBooster.button.image.sprite = timeBooster.grayUnlocked;
                    timeBooster.button.interactable = false;
                }
            }
           
        }
        
    }

    public void MagnetBooster()
    {
        if (GameEconomy.GameCash.ToInt()>=magnetBooster.price)
        {
            SaveData.Instance.isMagnet = true;
            magnetBooster.button.image.sprite = magnetBooster.grayUnlocked; 
            magnetBooster.button.interactable=false;
            magnetBooster.priceObject.SetActive(false);
            GameEconomy.SubtractCash(timeBooster.price,mainTexxt);
        }
       
    } 
    
    public void TimeBooster()
    {
        if (GameEconomy.GameCash.ToInt()>=timeBooster.price)
        {
            SaveData.Instance.isTime = true;
            timeBooster.button.image.sprite = timeBooster.grayUnlocked; 
            timeBooster.button.interactable=false;
            timeBooster.priceObject.SetActive(false);
            GameEconomy.SubtractCash(timeBooster.price,mainTexxt);
        }
    }
}

[Serializable]
public class BoosterButton
{
    public Button button;
    public Sprite unlock;
    public Sprite locked;
    public Sprite grayUnlocked;
    public int price;
    public GameObject priceObject;
    public TextMeshProUGUI Text;
}