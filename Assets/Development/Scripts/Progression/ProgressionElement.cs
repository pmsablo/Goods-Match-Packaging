using Packing.Utils;
using UnityEngine;

public class ProgressionElement : MonoBehaviour
{
   public ItemType type;
   public Renderer renderer;
   public Material orignalMaterial;

   
   public void GetMaterial()
   {
      renderer = GetComponent<Renderer>();
      orignalMaterial = renderer.sharedMaterial;
   }
}
