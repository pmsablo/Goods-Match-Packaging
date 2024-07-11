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
        // Calculate the distance between the current position and the target position
        float distance = Vector3.Distance(transform.position, OrderBox.Instance._Transform.position);

       transform.localRotation=quaternion.identity;
       
        float duration = distance * durationFactor;
        _rigidbody.velocity=Vector3.zero;
        _rigidbody.isKinematic = true;
        collideable = true;
        transform.DOJump(OrderBox.Instance.dropTarget.position, 3, 1, durationFactor).SetEase(Ease.Linear)
            .OnComplete((() =>
            {
                transform.DOScale(.2f, .3f).SetEase(Ease.Linear);
                transform.DOMove(OrderBox.Instance._Transform.position,.3f).SetEase(Ease.Linear)
                    .OnComplete(() =>
                    {
                        OrderBox.Instance. AddItem(this);
                    });
            }));
    }

    
}
