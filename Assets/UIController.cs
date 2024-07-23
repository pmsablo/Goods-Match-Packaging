using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;

public class UIController : MonoBehaviour
{
    [BoxGroup("Reference"),SerializeField] GameObject _progressionPanel;
    [BoxGroup("Reference"),SerializeField] GameObject playBuutton;
   [BoxGroup("Reference"),SerializeField] GameObject progressionButton;
    [BoxGroup("Reference"),SerializeField] GameObject _mainHud;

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
        progressionButton.SetActive(false);
        playBuutton.SetActive(true);
    }

    public void ReloadScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
}
