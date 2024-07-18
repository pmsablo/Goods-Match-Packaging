
using System;
using System.Collections.Generic;
using Save_System;
using Sirenix.OdinInspector;
using UnityEngine;

public class ProgressionManager : MonoBehaviour
{
    [BoxGroup("References"),SerializeField] 
    Transform _levelPlaceHolder;
    [BoxGroup("References"),SerializeField] 
    LevelProgression _currentLevelProgression;
    [BoxGroup("References"),SerializeField] 
    List<LevelProgression> _levelProgressionData;

    void Start()
    {
        _currentLevelProgression = Instantiate(_levelProgressionData[SaveData.Instance.currentProgressionLevel]);
        _currentLevelProgression.transform.localPosition = _levelPlaceHolder.localPosition;
        _currentLevelProgression.transform.localRotation = _levelPlaceHolder.localRotation;
    }
}
