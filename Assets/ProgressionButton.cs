using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ProgressionButton : MonoBehaviour,IPointerDownHandler,IPointerUpHandler
{
   [HideInInspector] public LevelProgression progression;
   

    public void OnPointerUp(PointerEventData eventData)
    {
        progression.StopThrowing();
    }

    public void OnPointerDown(PointerEventData eventData)
    { 
        progression.StartThrowing();
    }
}
