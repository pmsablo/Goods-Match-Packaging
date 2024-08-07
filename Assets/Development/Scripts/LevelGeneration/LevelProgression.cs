using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Packing.Utils;
using Save_System;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

public class LevelProgression : MonoBehaviour
{
    [BoxGroup("References"), SerializeField] List<ProgressionElement> roomItems;
    [BoxGroup("References"), SerializeField] List<ItemType> collectedItems;
    [BoxGroup("References"), SerializeField] SupportingItemsData _supportingItemsData;
    [BoxGroup("References"), SerializeField] Transform spwanPoint;
    [BoxGroup("References"), SerializeField] ProgressionButton button;
    [BoxGroup("References"), SerializeField] Material whiteMaterial;
    [BoxGroup("References"), SerializeField] ProgressionFill _fill;
    [BoxGroup("References"), SerializeField] ProgressionFill _mainfill;
    [BoxGroup("References/Values"), SerializeField] float scaleDelay = .1f;
    [BoxGroup("References/Values"), SerializeField] float moveSpeed = .3f;
    [BoxGroup("References/Values"), SerializeField] bool dataFinish;
    [BoxGroup("References/Values"), SerializeField] float _buttonExecutionDelay = 0.25f;
    [BoxGroup("References/Values"), SerializeField] float timer = 0f;
    [BoxGroup("References/Values"), SerializeField] int id;
    [BoxGroup("References/Values"), SerializeField] List<ProgressionElement> extraItems;
     int _buttonCount;
     Vector3 pos;
     ProgressionElement currentThrownItem;
     bool isButtonHeld = false;
     int _mainTarget;
     int _counter;
     int _target;
     private int roomCount;
     public bool worldComplete;
    void Start()
    {
        //if (SaveData.Instance.currentProgressionLevel is 0)
        {
            Init();
        }
        //Init();
    }

    public  void Init()
    {
        _mainTarget = roomItems.Count;
        if (id==SaveData.Instance.currentProgressionLevel)
        {
           
            button.progression = this;
            var room = SaveData.Instance.currentRoomData;
            collectedItems = SaveData.Instance.collectedData;
            if (room.Count > 0)
            {
                foreach (var data in room)
                {
                    var item = roomItems.Find(_item => _item.type == data);
                   
                    roomItems.Remove(item);
                    if ( item && item.orignalMaterial &&  item.renderer)
                    {
                        UpdateMaterialOnItemsFilled(item.type);
                        item.renderer.material = item.orignalMaterial;
                         item.OnSelection();
                         
                    }
                    else
                    {
                        
                        Debug.LogError("not found "+data);
                    }
                    
                   
                
                }
            }
            _counter = 0;
            _target = collectedItems.Count;
            _buttonCount = collectedItems.Count;
            _fill.Progression_WithoutText(_counter,_target);
            _fill.ButtonText(_buttonCount);
            _mainfill.Progression(room.Count,_mainTarget);
            SaveData.Instance.collectedData = collectedItems;
            SaveSystem.SaveProgress();
            print("asdas");
            if (collectedItems.Count is 0)
            {
                ProgressionCanvas.Instance.LoadMainPanel();
            }
            else
            {
                ProgressionCanvas.Instance.LoadProgressionPanel();
            }
        }
        else if (SaveData.Instance.currentProgressionLevel >id )
        {
            foreach (var data in roomItems)
            {
               
                data.renderer.material = data.orignalMaterial;
                data.OnSelection();
                
            } 
            foreach (var data in extraItems)
            {
               
                data.renderer.material = data.orignalMaterial;
                data.OnSelection();
                
            }
            _mainfill.ShowFull(roomItems.Count);
           
        }
        else
        {
            print("Lock");
        }
       
    }

    public void LoadFill()
    {
        if(SaveData.Instance.currentProgressionLevel ==id)
        {
            _mainfill.Progression(SaveData.Instance.currentRoomData.Count,_mainTarget);
        }
        else if (SaveData.Instance.currentProgressionLevel > id)
        {
            _mainfill.ShowFull(_mainTarget);
        }
        else
        {
            print("Lock");
        }
        
    }
    private void Update()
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
        _counter++;
        _buttonCount--;
        _fill.Progression_WithoutText(_counter,_target);
        _fill.ButtonText(_buttonCount);
         worldComplete=_mainfill.Progression( SaveData.Instance.currentRoomData.Count,_mainTarget);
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
            UpdateMaterialOnItemsFilled(currentThrownItem.type);
            if (dataFinish)
            {
                collectedItems.Clear();
                dataFinish = false;
                StopThrowing();
                SaveData.Instance.currentLevel++;
                SaveData.Instance.level++;
                if (worldComplete)
                {
                    SaveData.Instance.currentProgressionLevel++;
                    SaveData.Instance.currentLevel = 0;
                    SaveSystem.SaveProgress();
                    SaveData.Instance.currentRoomData.Clear();
                    SaveData.Instance.collectedData.Clear();
                    worldComplete = false;
                }
                SaveSystem.SaveProgress();
                if (SaveData.Instance.currentProgressionLevel>2)
                {
                    ProgressionCanvas.Instance.EnableSideButtons();
                }
                else
                {
                    ProgressionCanvas.Instance.LoadMainPanel();
                }
               
                AudioManager.instance.Win();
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
    private void UpdateMaterialOnItemsFilled(ItemType type)
    {
        Debug.Log("UpdateMaterialOnItemsFilled() method called!");
        foreach (var supportingItemData in _supportingItemsData.supportingItemsList)
        {
            if (supportingItemData.roomItemsList.Contains(type))
            {
                supportingItemData.roomItemsList.Remove(type);
                if (supportingItemData.roomItemsList.Count == 0)
                {
                    supportingItemData.supportingItemElement.SetMaterial(supportingItemData.updatedSupportingItemMaterial);
                    supportingItemData.supportingItemElement.OnSelection();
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
