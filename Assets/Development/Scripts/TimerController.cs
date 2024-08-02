using System;
using System.Collections;
using Development.Scripts;
using Sirenix.OdinInspector;
using UnityEngine;

public class TimerController : MonoBehaviour
{
    public GameTimer gameTimer;
    public GameObject _freezeEffect;
    IEnumerator coroutine;
    public float freezeTime;
    public float _freezeTime;

    void OnEnable()
    {
        EventSystem._time += AddExtraTime;
    }

    void OnDisable()
    {
        EventSystem._time -= AddExtraTime;
    }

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
    public void Freeze()
    {
        _freezeTime += freezeTime;
        if (coroutine is null)
        {
            coroutine = FreezeLogic();
            StartCoroutine(coroutine);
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