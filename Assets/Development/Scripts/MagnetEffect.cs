using System;
using System.Collections;
using System.Collections.Generic;
using Development.Scripts;
using DG.Tweening;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

public class MagnetEffect : MonoBehaviour
{
    [BoxGroup("Reference"),SerializeField] Vector3 leftFinalPos;
    [BoxGroup("Reference"),SerializeField] Vector3 rightFinalPos;
    [BoxGroup("Reference"),SerializeField] Transform left, right;
    [BoxGroup("Reference"),SerializeField] float timer;
    [BoxGroup("Reference"),SerializeField] GameObject magnet;
    [BoxGroup("Reference"),SerializeField] GameObject simpleCollider;
    [BoxGroup("Reference"),SerializeField] GameObject magnetCollider;
    [BoxGroup("Reference"),SerializeField] GameObject counterCanvas;
    [BoxGroup("Reference"),SerializeField] BoxAnimator animator;
    [BoxGroup("Reference"),SerializeField] TextMeshProUGUI _counterText;
     
     float _time;
     public bool isMagnet;
     IEnumerator coroutine;
     Vector3 startLeftRot;
     Vector3 startRightRot;
    void Awake()
    {
        startLeftRot = left.localRotation.eulerAngles;
        startRightRot = right.localRotation.eulerAngles;
    }

    void OnEnable()
    {
        EventSystem._magnet += OnMagnet;
        EventSystem._stopMagnet += StopMagnet;
    }

    void OnDisable()
    {
        EventSystem._magnet -= OnMagnet;
        EventSystem._stopMagnet -= StopMagnet;
    }
    

    [Button]
    private void OnMagnet()
    {
        _time += timer;
        simpleCollider.SetActive(false);
        magnetCollider.SetActive(true);
        counterCanvas.SetActive(true);
        if (!isMagnet)
        {
            animator.OnMagnet();
           // left.DOLocalRotate(new Vector3(-140,0,0), .2f).SetRelative().SetEase(Ease.Linear); 
            //right.DOLocalRotate(new Vector3(-140,0,0), .2f).SetRelative().SetEase(Ease.Linear);

            isMagnet = true;
        }
       
        
        
        if (coroutine is null)
        {
            coroutine = FreezeLogic();
            StartCoroutine(coroutine);
        }
        else
        {
            StopCoroutine(coroutine);
            StartCoroutine(coroutine);
        }
    }

    IEnumerator FreezeLogic()
    {
        magnet.SetActive(true);

        while (_time > 0)
        {
            _counterText.SetText(_time.ToString());
            yield return new WaitForSeconds(1f);
            _time -= 1f;
        }

        
        simpleCollider.SetActive(true);
        magnetCollider.SetActive(false);
        counterCanvas.SetActive(false);
        magnet.SetActive(false);
        animator.OnMagnetOFF();
        isMagnet = false;
        right.DOLocalRotate(startRightRot, .2f).SetEase(Ease.Linear);
        coroutine = null;
    }

    public void StopMagnet()
    {
        if (coroutine!=null)
        {
            StopCoroutine(coroutine);
            simpleCollider.SetActive(true);
            magnetCollider.SetActive(false);
            counterCanvas.SetActive(false);
            magnet.SetActive(false);
            animator.OnMagnetOFF();
            isMagnet = false;
            right.DOLocalRotate(startRightRot, .2f).SetEase(Ease.Linear);
            coroutine = null;
        }
       
    }

}
