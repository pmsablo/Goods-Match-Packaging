using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public class UIController : MonoBehaviour
{
    [BoxGroup("Reference"),SerializeField] GameObject _progressionPanel;
    [BoxGroup("Reference"),SerializeField] GameObject _mainPanel;

    public static UIController Instance;

    void Awake()
    {
        Instance = this;
    }

    // Start is called before the first frame update
    public void LoadProgressionPanel()
    {
        _progressionPanel.SetActive(true);
    }

    public void LoadMainPanel()
    {
        _progressionPanel.SetActive(false);
        _mainPanel.SetActive(true);
    }

    public void ReloadScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
}
