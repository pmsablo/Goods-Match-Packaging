using System.Collections;
using System.Collections.Generic;
using Save_System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingScene : MonoBehaviour
{
   
    IEnumerator Start()
    {
        yield return new WaitForSeconds(3);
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
        
    }

    
}
