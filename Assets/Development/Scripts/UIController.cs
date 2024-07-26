
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

public class UIController : MonoBehaviour
{
    [BoxGroup("Reference"),SerializeField] GameObject _progressionPanel;
    [BoxGroup("Reference"),SerializeField] RectTransform playButton;
   [BoxGroup("Reference"),SerializeField] RectTransform progressionButton;
    [BoxGroup("Reference"),SerializeField] GameObject _mainHud;
    [BoxGroup("Reference"),SerializeField] Loss _lossPanel;
    [BoxGroup("Reference"),SerializeField] WinScreen _winPanel;

    public static UIController Instance;

    void Awake()
    {
        Instance = this;
    }

    // Start is called before the first frame update
    public void LoadProgressionPanel()
    {
        _mainHud.SetActive(false);
        _progressionPanel.SetActive(true);
    }

    public void LoadMainPanel()
    {
        progressionButton.DOAnchorPosY(-200, .4f).SetEase(Ease.Linear);
        playButton.DOAnchorPosY(226, .4f).SetEase(Ease.Linear).SetDelay(.4f);
        
    }

    public void GameWin()
    {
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
}
