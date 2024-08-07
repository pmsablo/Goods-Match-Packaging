using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Save_System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingScene : MonoBehaviour
{
    public Image fill;
    void Start()
    {
        DOTween.To(() => fill.fillAmount, x => fill.fillAmount = x, 1f, 3f).SetEase(Ease.OutQuint).OnComplete((() =>
        {
            if (SaveData.Instance.firstTime)
            {
                SceneManager.LoadScene(2);
            }
            else
            {
                if (SaveData.Instance.collectedData.Count>0)
                {
                    SceneManager.LoadScene(2);
                }
                else
                {
                    SceneManager.LoadScene(1);
                }
            }
        }));
            //yield return new WaitForSeconds(3);
        // if (SaveData.Instance.firstTime)
        // {
        //     SceneManager.LoadScene(2);
        // }
        // else
        // {
        //     if (SaveData.Instance.collectedData.Count>0)
        //     {
        //         SceneManager.LoadScene(2);
        //     }
        //     else
        //     {
        //         SceneManager.LoadScene(1);
        //     }
        // }
        
    }

    
}
