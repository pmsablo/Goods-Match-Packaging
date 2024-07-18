using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Packing.Utils;
using UnityEngine;
using UnityEngine.UI;

public class LevelProgression : MonoBehaviour
{
    public List<Progress> roomItems;
    public List<ItemType> collectedItems;
    public Button button;
    public Camera camera;
    Vector3 pos;
    public Transform spwanPoint;
    void Start()
    {
        pos=camera.ViewportToScreenPoint(button.transform.localPosition);
    }

    public void ThrowObject()
    {

        var item = roomItems.Find(item => item.type == collectedItems[0]);
        var spwanItem = Instantiate(item.renderer,null);
        spwanItem.transform.localPosition = spwanPoint.localPosition;
        spwanItem.transform.localScale = Vector3.zero;
        spwanItem.material = item.orignalMat;
        spwanItem.transform.DOScale(1, 1f);
        spwanItem.transform.DOMove(item.renderer.transform.position, 2).OnComplete((() =>
        {
            item.renderer.material = item.orignalMat;
            spwanItem.gameObject.SetActive(false);
            roomItems.Remove(item);
            collectedItems.RemoveAt(0);
        }));

    }
}

[Serializable]
public class Progress
{
    public Renderer renderer;
    public Material orignalMat;
    public ItemType type;
}