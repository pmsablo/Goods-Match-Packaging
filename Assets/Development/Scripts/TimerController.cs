using System;
using System.Collections;
using DefaultNamespace;
using Development.Scripts;
using Helpers;
using Save_System;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TimerController : MonoBehaviour
{
    public GameTimer gameTimer;
    public GameObject _freezeEffect;
    IEnumerator coroutine;
    public float freezeTime;
    public float _freezeTime;
    public GameObject counterObject;
    public TextMeshProUGUI counterText;
    public TextMeshProUGUI levelText;
    public Button purchaseButton;
    public Button freezeButton;
    public Sprite freezeUi;
    public GameObject purchasePanel;
    public GameObject lvlText;
    void OnEnable()
    {
        EventSystem._time += AddExtraTime;
    }

    void OnDisable()
    {
        EventSystem._time -= AddExtraTime;
    }

    public void PurchasePanel()
    {
        levelText.text = $"Level {SaveData.Instance.level + 1}";
        purchasePanel.SetActive(true);
        
    }

    public void BuyBooster()
    {
        if (GameEconomy.GameCash.ToInt()>=10)
        {
            GameEconomy.GameCash -= new Money(100);
            UIController.Instance.UpdateCash();
            SaveData.Instance.freezeBooster += 1;
            freezeButton.interactable = true;
            counterObject.SetActive(true);
            counterText.text = SaveData.Instance.freezeBooster.ToString();
            purchaseButton.gameObject.SetActive(false);
        }
        SaveSystem.SaveProgress();
    }
    void Start()
    {
        purchaseButton.onClick.AddListener(PurchasePanel);
        if (SaveData.Instance.level >=6)
        {
            freezeButton.image.sprite = freezeUi;
            lvlText.SetActive(false);
            if (!SaveData.Instance.firstTimeFreeze)
            {
                SaveData.Instance.firstTimeFreeze = true;
                SaveData.Instance.freezeBooster = 3;
            }
            if (SaveData.Instance.freezeBooster>0)
            {
                freezeButton.interactable = true;
                counterObject.SetActive(true);
                counterText.text = SaveData.Instance.freezeBooster.ToString();
            }
            else
            {
                purchaseButton.gameObject.SetActive(true);
            }
            SaveSystem.SaveProgress();
        }
        StartTimer();
    }

    [Button]
    public void StartTimer()
    {
        gameTimer.StartTimer();
    }
    [Button]
    public void StopTimer()
    {
        gameTimer.StopTimer();
    }
    [Button]
    public void ResumeTimer()
    {
        gameTimer.ResumeTimer();
    }
    [Button]
    public void AddExtraTime()
    {
        gameTimer.AddTime(10f); // Adds 10 seconds to the timer
    }
    [Button]
    public void Freeze()
    {
        if (SaveData.Instance.freezeBooster>0)
        {
            _freezeTime += freezeTime;
            if (coroutine is null)
            {
                coroutine = FreezeLogic();
                StartCoroutine(coroutine);
            }

            SaveData.Instance.freezeBooster--;
            counterText.text = SaveData.Instance.freezeBooster.ToString();
            SaveSystem.SaveProgress();
            freezeButton.interactable = false;
            if (SaveData.Instance.freezeBooster <= 0)
            {
                counterObject.SetActive(false);
                purchaseButton.gameObject.SetActive(true);
            }
        }
       
    }

    IEnumerator FreezeLogic()
    {
        _freezeEffect.SetActive(true);
        StopTimer();

        while (_freezeTime > 0)
        {
            yield return new WaitForSeconds(1f);
            _freezeTime -= 1f;
        }

        _freezeEffect.SetActive(false);
        ResumeTimer();
        coroutine = null;
        if (SaveData.Instance.freezeBooster>0)
        {
            freezeButton.interactable = true;
        }
    }

    // public void Freeze()
    // {
    //     _freezeTime += freezeTime;
    //     if (coroutine is null)
    //     {
    //         coroutine = FreezeLogic();
    //         StartCoroutine(FreezeLogic());
    //     }
    //     
    //    
    // }
    // IEnumerator  FreezeLogic()
    // {
    //     _freezeEffect.SetActive(true);
    //     StopTimer();
    //     yield return new WaitForSeconds(freezeTime);
    //     _freezeEffect.SetActive(false);
    //     ResumeTimer();
    //     _freezeTime = 0;
    //     coroutine = null;
    // }
}