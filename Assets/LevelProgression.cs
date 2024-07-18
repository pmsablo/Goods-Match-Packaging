using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Packing.Utils;
using Save_System;
using UnityEngine;
using UnityEngine.UI;

public class LevelProgression : MonoBehaviour
{
    public List<Progress> roomItems;
    public List<ItemType> collectedItems;
    public float scaleDelay=.1f;
    public float moveSpeed=.3f;
    public bool dataFinish;
    Vector3 pos;
    public Transform spwanPoint;
    Button button;

    public void Init(Button _button)
    {
        button = _button;
        _button.onClick.AddListener(ThrowObject);
        if ( SaveData.Instance.currentRoomData.Count>0)
        {
            foreach (var data in SaveData.Instance.currentRoomData)
            {
                var item = roomItems.Find(item => item.type == data);
                item.renderer.material = item.orignalMat;
            }
        }
    }

    private async void ThrowOnHold()
    {
        foreach (var items in collectedItems)
        {
            ThrowObject();
            await Task.Delay(TimeSpan.FromSeconds(.2f));
        }
    }
    public void ThrowObject()
    {

        var item = roomItems.Find(item => item.type == collectedItems[0]);
        var spwanItem = Instantiate(item.renderer,null);
        spwanItem.transform.localPosition = spwanPoint.localPosition;
        spwanItem.transform.localScale = Vector3.zero;
        spwanItem.material = item.orignalMat;
        spwanItem.transform.DOScale(1, scaleDelay).SetEase(Ease.Linear);
        SaveData.Instance.currentRoomData.Add(item.type);
        SaveSystem.SaveProgress();
        roomItems.Remove(item);
        collectedItems.RemoveAt(0);
        if (collectedItems.Count is 0)
        {
            dataFinish = true;
            button.interactable = false;
        }
        spwanItem.transform.DOMove(item.renderer.transform.position, moveSpeed).SetEase(Ease.Linear).OnComplete((() =>
        {
            item.renderer.material = item.orignalMat;
            spwanItem.gameObject.SetActive(false);
            if (dataFinish)
            {
                SaveData.Instance.currentLevel++;
                SaveSystem.SaveProgress();
                UnityEngine.SceneManagement.SceneManager.LoadScene(0);
            }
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