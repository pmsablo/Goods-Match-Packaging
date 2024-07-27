using System.Collections.Generic;
using Packing.Utils;
using UnityEngine;

public class ProgressionElement : MonoBehaviour
{
   public ItemType type;
   public Renderer renderer;
   public Material orignalMaterial;
   public List<Material> paint;
   public GameObject _particle;
   public List<Renderer> allRenderers;
   public bool isRoom;
   public void OnSelection()
   {
      if (_particle)_particle.SetActive(true);
     
      foreach (var _renderer in allRenderers)
      {
         _renderer.material = orignalMaterial;
      }
   }

   public void Paint()
   {
      
   }
   public void GetMaterial()
   {
      renderer = GetComponent<Renderer>();
      orignalMaterial = renderer.sharedMaterial;
   }
   public void SetMaterial(Material updateMaterial)
   {
      renderer = gameObject.GetComponent<Renderer>();
      renderer.material = updateMaterial;
   }
}
