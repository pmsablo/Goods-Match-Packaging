
using System;
using Packing.Gameplay;
using UnityEngine;

public class Fan : MonoBehaviour
{
   public float force=1400;
   public float direction=30;
   public GameObject wind;

   void Start()
   {
      wind.SetActive(true);
   }

   void OnTriggerEnter(Collider other)
   {
      if (other.TryGetComponent(out SelectableItem item))
      {
         item.rigidbody.AddForce(new Vector3(0,0,direction)*force,ForceMode.Force);
      }
   }
}
