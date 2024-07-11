using System;
using System.Collections;
using System.Collections.Generic;
using Development.Scripts;
using DG.Tweening;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;

public class SelectableItem : MonoBehaviour,IPointerDownHandler
{

    
   public Rigidbody _rigidbody;
   public float durationFactor=.5f;
   public bool collideable;
   public ItemTypes Types;

   void Start()
   {
       _rigidbody = GetComponent<Rigidbody>();
   }

   public void OnPointerDown(PointerEventData eventData)
   {
       var instance = OrderBox.Instance;
        float distance = Vector3.Distance(transform.position, instance._Transform.position);

       transform.localRotation=quaternion.identity;
       
        float duration = distance * durationFactor;
        _rigidbody.velocity=Vector3.zero;
        _rigidbody.isKinematic = true;
        collideable = true;
        
        transform.DOScale(.35f, .1f).SetEase(Ease.Linear).SetDelay(.2f);
        transform.DOJump(instance.dropTarget.position, instance.itemJump, 1, durationFactor).SetEase(Ease.Linear)
            .OnComplete((() =>
            {
               
                instance.AddItem(this);
                transform.DOScale(.2f, .3f).SetEase(Ease.Linear);
                
                // transform.DOMove(instance._Transform.position,.3f).SetEase(Ease.Linear)
                //     .OnComplete(() =>
                //     {
                //         instance.AddItem(this);
                //     });
            }));
    }

   public void ResetSelectable()
   {
       _rigidbody.velocity = Vector3.zero;
       
       _rigidbody.isKinematic = false;
       collideable = false;
   }
}
