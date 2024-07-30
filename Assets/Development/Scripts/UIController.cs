
using System;
using DefaultNamespace;
using DG.Tweening;
using Packing.Utils;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

public class UIController : MonoBehaviour
{
    [BoxGroup("Reference"),SerializeField] GameObject _progressionPanel;
    [BoxGroup("Reference"),SerializeField] RectTransform playButton;
   [BoxGroup("Reference"),SerializeField] RectTransform progressionButton;
    [BoxGroup("Reference"),SerializeField] GameObject _mainHud;
    [BoxGroup("Reference"),SerializeField] Loss _lossPanel;
    [BoxGroup("Reference"),SerializeField] WinScreen _winPanel;
    [BoxGroup("Reference"),SerializeField]  TextMeshProUGUI mainCashText;
    public static UIController Instance;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateCash();
    }

    public void UpdateCash()
    {
        GameEconomy.ShowCash(mainCashText);
    }
    // Start is called before the first frame update
    public void LoadProgressionPanel()
    {
     ///   _sideButtons.SetActive(false);
        _mainHud.SetActive(false);
        _progressionPanel.SetActive(true);
    }

    public void LoadMainPanel()
    {
      //  _sideButtons.SetActive(true);
        progressionButton.DOAnchorPosY(-200, .4f).SetEase(Ease.Linear);
        playButton.DOAnchorPosY(226, .4f).SetEase(Ease.Linear).SetDelay(.4f);
        
    }

    public void GameWin()
    {
        GameStates.gameStates = State.LevelComplete;
        AudioManager.instance.Win();
        _winPanel.gameObject.SetActive(true);
    }
    public void GameFail()
    {
        _lossPanel.OnLoss();
    }
    public void ReloadScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }

    public void LoadProgressionScene()
    {
        UpdateCash();
        UnityEngine.SceneManagement.SceneManager.LoadScene(2);
    }
}
