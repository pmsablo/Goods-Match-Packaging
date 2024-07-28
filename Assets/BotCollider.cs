using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Packing.Gameplay;
using Packing.LevelGeneration;
using UnityEngine;

public class BotCollider : MonoBehaviour
{
   public SelectableItem _item;
   public BotController Controller;
   public float force=5;
   void OnTriggerEnter(Collider other)
   {
      if (other.TryGetComponent(out SelectableItem selectableItem))
      {
         if (selectableItem == _item)
         {
            selectableItem.transform.DOMove(transform.position, .5f).SetEase(Ease.Flash);
            selectableItem.transform.DOScale(.3f, .5f).SetEase(Ease.Flash).OnComplete((() =>
            {
               Controller.StoreItem(_item);
               _item = null;
            }));
          
         }
         else
         {
            Vector3 pushDirection = (selectableItem.transform.position - transform.position).normalized;
            selectableItem.rigidbody.AddForce(pushDirection * force, ForceMode.Impulse);
         }
      }
   }
}
