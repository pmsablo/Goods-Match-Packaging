using System;
using Sirenix.OdinInspector;
using UnityEngine;

public class TimerController : MonoBehaviour
{
    public GameTimer gameTimer;
    public GameObject _freezeEffect;


    void Start()
    {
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
    public void Freeze(bool condition)
    {
        _freezeEffect.SetActive(condition);
        if (condition)
        {
            StopTimer();
        }
        else
        {
            ResumeTimer();
        }
    }
}