using System.Collections;
using System.Collections.Generic;
using Save_System;
using UnityEngine;

public class ProgressionFill : MonoBehaviour
{
    [SerializeField] UnityEngine.UI.Image _fill;
    [SerializeField] TMPro.TextMeshProUGUI _currentText;
    [SerializeField] TMPro.TextMeshProUGUI _targetText;
    public void Progression(float currentValue,float target)
    {
        _fill.fillAmount = MapValue(currentValue, 0, target, 0, 1);
        _currentText.text = $"{currentValue}";
        _targetText.text = $"{target-1}";
        if (_fill.fillAmount is 0)
        {
            SaveData.Instance.currentProgressionLevel++;
        }
    } 
    public void Progression_WithoutText(float currentValue,float target)
    {
        _fill.fillAmount = MapValue(currentValue, 0, target, 0, 1);
      //  _currentText.text = currentValue.ToString();
       // _targetText.text = target.ToString();
    }

    public void ButtonText(int value)
    {
        _currentText.text = value.ToString();
    }
    private float MapValue(float currentValue, float startValue, float endValue, float fromRange, float toRange)
    {
        var normalizedValue = Mathf.InverseLerp(startValue, endValue, currentValue);
        var mappedValue = Mathf.Lerp(fromRange, toRange, normalizedValue);
        return mappedValue;
    }
}
