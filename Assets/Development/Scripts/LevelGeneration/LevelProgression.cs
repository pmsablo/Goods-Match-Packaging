using System;
using System.Collections.Generic;
using DG.Tweening;
using Packing.Utils;
using Save_System;
using Sirenix.OdinInspector;
using UnityEditor.VersionControl;
using UnityEngine;
using UnityEngine.UI;
using Task = System.Threading.Tasks.Task;

public class LevelProgression : MonoBehaviour
{
    public List<ProgressionElement> roomItems;
    public List<ItemType> collectedItems;
    public float scaleDelay = .1f;
    public float moveSpeed = .3f;
    public bool dataFinish;
    Vector3 pos;
    public Transform spwanPoint;
    Button button;
    public Material whiteMaterial;
    public float _buttonExecutionDelay = 0.25f;

    public bool isButtonHeld = false;
    public float timer = 0f;

    public void Init(Button _button)
    {
      //  button = _button;
        // _button.onClick.AddListener(ThrowObject);
        if (SaveData.Instance.currentRoomData.Count > 0)
        {
            foreach (var data in SaveData.Instance.currentRoomData)
            {
                var item = roomItems.Find(item => item.type == data);
                item.renderer.material = item.orignalMaterial;
            }
        }
    }

    void Update()
    {
        if (isButtonHeld)
        {
            print("Sss");
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                ThrowObject();
                timer = _buttonExecutionDelay;
            }
        }
    }

    public void StartThrowing()
    {
        Debug.Log("Start throwing");
        isButtonHeld = true;
        timer = 0f;
    }

    public void StopThrowing()
    {
        Debug.Log("Stop throwing");
        isButtonHeld = false;
    }

    public  void ThrowObject()
    {
        if (collectedItems.Count == 0)
        {
            return;
        }

        var item = roomItems.Find(item => item.type == collectedItems[0]);
        var spwanItem = Instantiate(item.renderer, null);
        spwanItem.transform.localPosition = spwanPoint.localPosition;
        spwanItem.transform.localScale = Vector3.zero;
        spwanItem.material = item.orignalMaterial;
        spwanItem.transform.DOScale(1, scaleDelay).SetEase(Ease.Linear);
        SaveData.Instance.currentRoomData.Add(item.type);
        SaveSystem.SaveProgress();
        roomItems.Remove(item);
        collectedItems.RemoveAt(0);
        if (collectedItems.Count == 0)
        {
            dataFinish = true;
            // button.interactable = false;
        }

        spwanItem.transform.DOMove(item.renderer.transform.position, moveSpeed).SetEase(Ease.Linear).OnComplete(() =>
        {
            item.renderer.material = item.orignalMaterial;
            spwanItem.gameObject.SetActive(false);
            if (dataFinish)
            {
                dataFinish = false;
                Debug.LogError("njbkguytfyt");
                StopThrowing();
                SaveData.Instance.currentLevel++;
                SaveSystem.SaveProgress();
                DOVirtual.DelayedCall(2, (() =>
                {
                    UnityEngine.SceneManagement.SceneManager.LoadScene(0);
                }));
            }
        });
    }

    [Button]
    public void GetItems()
    {
        var data = GetComponentsInChildren<ProgressionElement>();
        foreach (var item in data)
        {
            item.GetMaterial();
            item.renderer.material = whiteMaterial;
            roomItems.Add(item);
        }
    }
}