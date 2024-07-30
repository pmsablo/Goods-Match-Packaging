using System;
using System.Collections.Generic;
using DG.Tweening;
using Packing.Utils;
using Save_System;
using Sirenix.OdinInspector;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class LevelProgression : MonoBehaviour
{
    public List<ProgressionElement> roomItems;
   
    
    public List<ItemType> collectedItems;
    public float scaleDelay = .1f;
    public float moveSpeed = .3f;
    public bool dataFinish;
    Vector3 pos;
    public Transform spwanPoint;
    [BoxGroup("References"), SerializeField] ProgressionButton button;
    public Material whiteMaterial;
    public float _buttonExecutionDelay = 0.25f;
    [BoxGroup("References"), SerializeField]   ProgressionFill _fill;
    [BoxGroup("References"), SerializeField]   ProgressionFill _mainfill;
    public bool isButtonHeld = false;
    public float timer = 0f;
    public int counter;
    public int target;
    public int maintarget;
    public int buttonCount;
    public SupportingItemsData _supportingItemsData;
     ProgressionElement currentThrownItem;
    // public void Init(Button _button, ProgressionFill fill,ProgressionFill mainFill,List<ItemType> collected)
    // {
    //     button = _button;
    //
    //     var room = SaveData.Instance.currentRoomData;
    //     collectedItems = collected;
    //     _fill = fill;
    //     _mainfill = mainFill;
    //     maintarget = roomItems.Count;
    //     if (room.Count > 0)
    //     {
    //         foreach (var data in room)
    //         {
    //             var item = roomItems.Find(item => item.type == data);
    //             roomItems.Remove(item);
    //             item.renderer.material = item.orignalMaterial;
    //             item.OnSelection();
    //             
    //         }
    //     }
    //
    //     counter = 0;
    //     target = collectedItems.Count;
    //     buttonCount = collectedItems.Count;
    //     
    //     _fill.Progression_WithoutText(counter,target);
    //     _fill.ButtonText(buttonCount);
    //     _mainfill.Progression(room.Count,maintarget);
    //     
    //     SaveData.Instance.collectedData = collectedItems;
    //     SaveSystem.SaveProgress();
    // }

    void Start()
    {
        Init();
    }

    public void Init()
    {
        button.progression = this;
        var room = SaveData.Instance.currentRoomData;
        collectedItems = SaveData.Instance.collectedData;
        maintarget = roomItems.Count;
        if (room.Count > 0)
        {
            foreach (var data in room)
            {
                var item = roomItems.Find(item => item.type == data);
                roomItems.Remove(item);
                item.renderer.material = item.orignalMaterial;
                item.OnSelection();
                
            }
        }
        counter = 0;
        target = collectedItems.Count;
        buttonCount = collectedItems.Count;
        _fill.Progression_WithoutText(counter,target);
        _fill.ButtonText(buttonCount);
        _mainfill.Progression(room.Count,maintarget);
        SaveData.Instance.collectedData = collectedItems;
        SaveSystem.SaveProgress();
        if (collectedItems.Count is 0)
        {
            ProgressionCanvas.Instance.LoadMainPanel();
        }
        else
        {
            ProgressionCanvas.Instance.LoadProgressionPanel();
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
        if (!item)
        {
            Debug.LogError($"NotFound {collectedItems[0]}");
            return;
        }
        //AudioManager.instance.TakeItem();
        currentThrownItem = item;
        var spwanItem = Instantiate(item.renderer, null);
        spwanItem.transform.localPosition = spwanPoint.localPosition;
        spwanItem.transform.localScale = Vector3.zero;
        spwanItem.material = item.orignalMaterial;
        spwanItem.transform.DOScale(1, moveSpeed).SetEase(Ease.Linear);
        spwanItem.transform.DORotateQuaternion(item.renderer.transform.rotation, moveSpeed).SetEase(Ease.Linear);
        SaveData.Instance.currentRoomData.Add(item.type);
        roomItems.Remove(item);
        collectedItems.RemoveAt(0);
      
        SaveData.Instance.collectedData=collectedItems;
        counter++;
        buttonCount--;
        _fill.Progression_WithoutText(counter,target);
        _fill.ButtonText(buttonCount);
        _mainfill.Progression( SaveData.Instance.currentRoomData.Count,maintarget);
        if (collectedItems.Count == 0)
        {
            dataFinish = true;
             button.GetComponent<Button>().interactable = false;
        }
        AudioManager.instance?.ThrowSound();
        HapticsController.Instance?.PlayHaptic();
        spwanItem.transform.DOMove(item.renderer.transform.position, moveSpeed).SetEase(Ease.Linear).OnComplete(() =>
        {
            //var scale = item.transform.localScale + new Vector3(.2f, .2f, .2f);
            spwanItem.transform.DOScale(1.2f, .15f).OnComplete((() =>
            {
                spwanItem.transform.DOScale(1, .15f).SetEase(Ease.Linear);
            }));
            item.renderer.material = item.orignalMaterial;
            item.OnSelection();
            spwanItem.gameObject.SetActive(false);
            UpdateMaterialOnItemsFilled();
            if (dataFinish)
            {
                collectedItems.Clear();
                dataFinish = false;
                StopThrowing();
                SaveData.Instance.currentLevel++;
                SaveSystem.SaveProgress();
                ProgressionCanvas.Instance.LoadMainPanel();
                AudioManager.instance.Win();
            }
        });
        SaveSystem.SaveProgress();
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
    private void UpdateMaterialOnItemsFilled()
    {
        Debug.Log("UpdateMaterialOnItemsFilled() method called!");
        foreach (var supportingItemData in _supportingItemsData.supportingItemsList)
        {
            if (supportingItemData.roomItemsList.Contains(currentThrownItem.type))
            {
                supportingItemData.roomItemsList.Remove(currentThrownItem.type);
                if (supportingItemData.roomItemsList.Count == 0)
                {
                    supportingItemData.supportingItemElement.SetMaterial(supportingItemData.updatedSupportingItemMaterial);
                    Debug.Log("Material change called!");
                    Debug.Log("Supporting Element: " + supportingItemData.supportingItemElement.type);
                    SaveData.Instance.currentRoomData.Add(supportingItemData.supportingItemType);
                    SaveSystem.SaveProgress();
                }
            }
        }
        RemoveCollectedFromSupportingItems();
    }

    private void RemoveCollectedFromSupportingItems()
    {
        foreach (var supportingItemData in _supportingItemsData.supportingItemsList)
        {
            supportingItemData.roomItemsList.RemoveAll(item => SaveData.Instance.currentRoomData.Contains(item));
        }
    }


}

[Serializable]
public class ProgressionData
{
    public List<ProgressionElement> roomItems;
    public List<ProgressionElement> supportingItems;
}
[Serializable]
public class SupportingItemsData
{
    public List<SupportingItemData> supportingItemsList;

    [Serializable]
    public class SupportingItemData
    {
        public ItemType supportingItemType;
        public ProgressionElement supportingItemElement;
        public Material updatedSupportingItemMaterial;
        public List<ItemType> roomItemsList;
    }
}