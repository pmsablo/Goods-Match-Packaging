using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Packing.Gameplay;
using Packing.LevelGeneration;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class EarthQuake : MonoBehaviour
{
    [BoxGroup("Reference"),SerializeField]  List<SelectableItem> allData;
  [BoxGroup("Reference"),SerializeField]  Transform cam;
 
  [BoxGroup("Reference"),SerializeField]  float delay = 1;
  [BoxGroup("Reference"),SerializeField]  float force = 1500;
 [BoxGroup("Reference"),SerializeField]  Image Warning ;
  [BoxGroup("Reference"),SerializeField]  RectTransform UI ;
  [BoxGroup("Reference"),SerializeField]  TextMeshProUGUI countDownText ;
  
  public void LoadData(List<Item> data)
    {
        foreach (var obj in data)
        {
            var item = obj.GetComponent<SelectableItem>();
            allData.Add(item);
        }
        Invoke(nameof(StartEarthQuake),
            30);
    }
    
    [Button]
    public void StartEarthQuake()
    {
        StartCoroutine(Earthquake());
    }

    IEnumerator Earthquake()
    {
        int counter = 4;
        UI.DOAnchorPosX(50,.2f);
        Warning.gameObject.SetActive(true);
        while (counter>1)
        {
            counter--;
            Warning.DOFade(0,.4f).SetEase(Ease.Linear).SetLoops(2,LoopType.Yoyo);
            countDownText.transform.DOScale(1.4f, .4f).SetEase(Ease.Linear).SetLoops(2,LoopType.Yoyo);
            countDownText.SetText(counter.ToString());
            yield return new WaitForSeconds(1);
        }
        UI.DOAnchorPosX(287,.2f);
        Warning.gameObject.SetActive(false);
        yield return new WaitForSeconds(.2f);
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
