using System.Collections.Generic;
using Packing.Gameplay;
using Packing.Utils;
using Save_System;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

public class ProgressionManager : MonoBehaviour
{
    [BoxGroup("References"),SerializeField] 
    Transform _levelPlaceHolder;
    [BoxGroup("References"),SerializeField] 
    LevelProgression _currentLevelProgression;

    [BoxGroup("References"), SerializeField]
    Transform _spwanPoint;
    [BoxGroup("References"),SerializeField] 
    List<LevelProgression> _levelProgressionData;

    [SerializeField]
    private List<ItemType> allCollectedData;
    [BoxGroup("References"), SerializeField]
    Button tapToHoldButton;

    [BoxGroup("References"), SerializeField]
    ProgressionFill _fill;
    [BoxGroup("References"), SerializeField]
    ProgressionFill _mainFill;
    [BoxGroup("References"), SerializeField]
    ProgressionButton _button;
    // void Start()
    // {
    //     _currentLevelProgression = Instantiate(_levelProgressionData[SaveData.Instance.currentProgressionLevel]);
    //     _currentLevelProgression.spwanPoint = _spwanPoint;
    //     _currentLevelProgression.transform.localPosition = _levelPlaceHolder.localPosition;
    //     _currentLevelProgression.transform.localRotation = _levelPlaceHolder.localRotation;
    //     _currentLevelProgression.Init(tapToHoldButton,_fill,_mainFill,allCollectedData);
    //     _button.progression = _currentLevelProgression;
    // }

    [Button]
    public void LoadOldLoadData(bool load)
    {
        // if (load)
        // {
        //     allCollectedData = SaveData.Instance.collectedData;
        // }
        // gameObject.SetActive(true);
        //_currentLevelProgression = Instantiate(_levelProgressionData[SaveData.Instance.currentProgressionLevel]);
        //_currentLevelProgression.spwanPoint = _spwanPoint;
        //_currentLevelProgression.transform.localPosition = _levelPlaceHolder.localPosition;
        //_currentLevelProgression.transform.localRotation = _levelPlaceHolder.localRotation;
           // _currentLevelProgression.Init(tapToHoldButton,_fill,_mainFill,allCollectedData);
        //_button.progression = _currentLevelProgression;
    }

    public void AddCollectedItems(OrderInfo order)
    {
      //  SaveData.Instance.collectedData.Clear();
        foreach (var item in order.orderInfo)
        {
            allCollectedData.Add(item);
            SaveData.Instance.collectedData.Add(item);
        }
        SaveSystem.SaveProgress();
    }
   

   
    public void Active()
    {
      //  UnityEngine.SceneManagement.SceneManager.LoadScene(1);
      //      gameObject.SetActive(true);
      //  LoadOldLoadData(false);
    }
}
