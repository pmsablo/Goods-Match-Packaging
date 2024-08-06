using System;
using DefaultNamespace;
using Save_System;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class Booster : MonoBehaviour
{
    public BoosterButton magnetBooster;
    public BoosterButton timeBooster;
    private bool isMagnetAvailable = true;
    private bool isTimeBoosterAvailable = true;
    public TextMeshProUGUI mainTexxt;
    public GameObject magnetHand;
    public void Start()
    {
        magnetBooster.button.image.sprite = magnetBooster.locked;
        timeBooster.button.image.sprite = timeBooster.locked;
        
        GameEconomy.ShowCash(mainTexxt);
        if (SaveData.Instance.level >= 2)
        {
            if (SaveData.Instance.level == 2)
            {
                SaveData.Instance.isMagnetAvailable = true;
                magnetBooster.button.image.sprite = magnetBooster.unlock;
                magnetBooster.off.SetActive(false);
                magnetHand.SetActive(true);
            }
            else
            {
                magnetBooster.off.SetActive(false);
                magnetBooster.priceButton.gameObject.SetActive(true);
                magnetBooster.button.image.sprite = magnetBooster.grayUnlocked;
                magnetBooster.button.interactable = false;
                magnetBooster.priceButton.onClick.AddListener(BuyMagnetBooster);
                magnetBooster.Text.text = magnetBooster.price.ToString();
                magnetBooster.priceButton.interactable = GameEconomy.GameCash.ToInt()>=magnetBooster.price;
            }
           
        }
        if (SaveData.Instance.level >= 7)
        {
            if (SaveData.Instance.level == 7)
            {
                SaveData.Instance.isMagnetAvailable = true;
                timeBooster.button.image.sprite = timeBooster.unlock;
                timeBooster.off.SetActive(false);
            }  
            else
            {
                timeBooster.off.SetActive(false);
                timeBooster.priceButton.onClick.AddListener(BuyTimeBooster);
                 timeBooster.priceButton.gameObject.SetActive(true);
                          timeBooster.button.image.sprite = timeBooster.grayUnlocked;
                                timeBooster.button.interactable = false;
                                timeBooster.Text.text = timeBooster.price.ToString();
                                timeBooster.priceButton.interactable = GameEconomy.GameCash.ToInt()>=timeBooster.price;
            }
           
        }
        
    }

    public void MagnetBooster()
    {
        SaveData.Instance.isMagnet = true;
        magnetBooster.button.image.sprite = magnetBooster.grayUnlocked;
        magnetBooster.button.interactable = false;
    }

    public void BuyMagnetBooster()
    {
        if (GameEconomy.GameCash.ToInt()>=magnetBooster.price)
        {
            magnetBooster.button.image.sprite = magnetBooster.unlock; 
            magnetBooster.button.interactable=true;
            magnetBooster.priceButton.gameObject.SetActive(false);
        }
    } 
    public void BuyTimeBooster()
    {
        if (GameEconomy.GameCash.ToInt()>=timeBooster.price)
        {
            
            timeBooster.button.image.sprite = timeBooster.unlock; 
            timeBooster.button.interactable=true;
            timeBooster.priceButton.gameObject.SetActive(false);
            GameEconomy.SubtractCash(timeBooster.price,mainTexxt);
        }
    }
    public void TimeBooster()
    {
        SaveData.Instance.isTime = true;
        timeBooster.button.image.sprite = timeBooster.grayUnlocked;
        timeBooster.button.interactable = false;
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
     public Button priceButton;
    public TextMeshProUGUI Text;
    public GameObject off;

}