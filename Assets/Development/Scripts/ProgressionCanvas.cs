using System;
using System.Collections;
using System.Collections.Generic;
using DefaultNamespace;
using DG.Tweening;
using Save_System;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

public class ProgressionCanvas : MonoBehaviour
{
    
    [BoxGroup("Reference"),SerializeField] GameObject _progressionPanel;
    [BoxGroup("Reference"),SerializeField] RectTransform playButton;
    [BoxGroup("Reference"),SerializeField] RectTransform progressionButton;
    [BoxGroup("Reference"),SerializeField] GameObject _sideButtons;
    [BoxGroup("Reference"),SerializeField] GameObject _fill;
    [BoxGroup("Reference"),SerializeField] TextMeshProUGUI _cash;
    [BoxGroup("Reference"),SerializeField] TextMeshProUGUI _level;
    [BoxGroup("Reference"),SerializeField] Booster _boosterPanel;

    public static ProgressionCanvas Instance;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        _cash.SetText(GameEconomy.GameCash.ToString());
        if (SaveData.Instance.currentProgressionLevel>2)
        {
            EnableSideButtons();
        }
       
    }
[Button]
    public void SetWorld(int indexx)
    {
        SaveData.Instance.currentProgressionLevel = indexx;
        SaveSystem.SaveProgress();
    }
    public void EnableSideButtons()
    {
        _progressionPanel.SetActive(true);
        _sideButtons.SetActive(true);
        progressionButton.DOAnchorPosY(-226, .4f).SetEase(Ease.Linear);
    }

    public void LoadLevel()
    {
        _level.SetText($"Level { SaveData.Instance.level+1}");
    }
    public void LoadProgressionPanel()
    {
        _sideButtons.SetActive(false);
        _progressionPanel.SetActive(true);
        progressionButton.DOAnchorPosY(226, .4f).SetEase(Ease.Linear);
    }

    public void LoadMainPanel()
    {
        _progressionPanel.SetActive(true);
        _sideButtons.SetActive(true);
       
        playButton.DOAnchorPosY(226, .4f).SetEase(Ease.Linear).SetDelay(.4f);
        progressionButton.DOAnchorPosY(-226, .4f).SetEase(Ease.Linear);
        
    }

    public void HandleFill(bool isOn)
    {
        _fill.SetActive(isOn);
    }
    public void LoadGamePlayScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(1);
    }
}
