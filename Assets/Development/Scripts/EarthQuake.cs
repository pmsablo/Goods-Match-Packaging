using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Packing.Gameplay;
using Packing.LevelGeneration;
using Sirenix.OdinInspector;
using UnityEngine;

public class EarthQuake : MonoBehaviour
{
    [BoxGroup("Reference"),SerializeField]  List<SelectableItem> allData;
  [BoxGroup("Reference"),SerializeField]  Transform cam;
 
  [BoxGroup("Reference"),SerializeField]  float delay = 1;
  [BoxGroup("Reference"),SerializeField]  float force = 1500;
  
  public void LoadData(List<Item> data)
    {
        foreach (var obj in data)
        {
            var item = obj.GetComponent<SelectableItem>();
            allData.Add(item);
        }
    }
    
    [Button]
    public void StartEarthQuake()
    {
        StartCoroutine(Earthquake());
    }

    IEnumerator Earthquake()
    {
        for (int i = 0; i < 10; i++)
        {
            if (i%2==0)
            {
                foreach (var item in allData)
                {
                    item.rigidbody.AddForce(new Vector3(0,0,30)*force,ForceMode.Force);
                }

                cam.DOLocalMoveZ(-1, 1f).SetEase(Ease.Linear).SetRelative();
                //  cam.DOLocalRotate(new Vector3(50, -90, 8), 1f).SetEase(Ease.Linear);
            }
            else
            {
                foreach (var item in allData)
                {
                    item.rigidbody.AddForce(new Vector3(0,0,-30)*force,ForceMode.Force);
                }
                cam.DOLocalMoveZ(1, 1f).SetEase(Ease.Linear).SetRelative();

                // cam.DOLocalRotate(new Vector3(50, -90, -8), 1f).SetEase(Ease.Linear);
            }
                

            yield return new WaitForSeconds(delay);
        }
        cam.DOLocalRotate(new Vector3(50, -90, 0), .5f).SetEase(Ease.Linear);
    }

}
