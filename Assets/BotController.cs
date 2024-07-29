using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Packing.Gameplay;
using Packing.LevelGeneration;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;

public class BotController : MonoBehaviour
{
    public int clicks;
   
    public List<SelectableItem> goals;
    public List<SelectableItem> storeGoals;
    public List<Transform> returnTargets;
    private int itemsEaten = 0;
    public Transform outPos;
    private const int maxItems = 3;
    public bool start;
    public Transform targetItem;
    public BotCollider collider;
    public int counter;
      float deltaTime;
    public float delay;
    public Transform leftLid,rightLid;
    public Transform shake;
    bool once;
    public GameObject breeze;
    void Start()
    {
        deltaTime = delay;
      //  counterIndex = clicks;
    }

    void Update()
    {

        if (goals.Count is 0)return;
        
        if (itemsEaten >= maxItems)
        {
            //agent.SetDestination(storageLocation.position);
            return;
        }
        else
        {
            if (start)
            {
               
                if (deltaTime <= 0)
                {
                   
                    if (counter>=goals.Count) counter = 0;
                  
                    targetItem = goals[counter].transform;
                 
                    goals[counter].rigidbody.isKinematic = true;
                    if (!once)
                    {   
                        once = true;
                        transform.DOLookAt(targetItem.position, .2f).SetEase(Ease.Linear).OnComplete((() =>
                        {
                            breeze.SetActive(true);
                            targetItem.DOPunchPosition(new Vector3(.6f, .6f, .6f), .3f).SetLoops(4, LoopType.Yoyo).OnComplete((
                                () =>
                                {
                               
                                    deltaTime = delay;
                                    targetItem.DOScale(.2f, .5f).SetEase(Ease.Flash);
                                    targetItem.DOLocalJump(collider.transform.position, 12, 1, .5f).SetEase(Ease.InQuint).OnComplete((() =>
                                    {
                                        breeze.SetActive(false);
                                        transform.DOScaleY(.7f, .1f).SetEase(Ease.Flash).OnComplete((() =>
                                        {
                                            transform.DOScaleY(1, .05f).SetEase(Ease.Flash);
                                        }));
                                        StoreItem(goals[counter]);
                                    }));
                                }));
                        }));
                       
                    }
                   
                }
                else
                {
                    once=false;
                    deltaTime -= Time.deltaTime;
                }
            }
           
        }

        // if (start)
        // {
        //     
        //     targetItem = goals[counter].transform; //FindClosestTargetItem();
        //     collider._item = goals[counter];
        //     agent.SetDestination(targetItem.localPosition);
        // }
    }

    public void StartRobo(List<Item> data)
    {
        foreach (var item in data)
        {
            goals.Add(item.GetComponent<SelectableItem>());
        }

        start = true;
    }

    public void StoreItem(SelectableItem item)
    {
        //goals.Remove(item);
        storeGoals.Add(item);
        item.rigidbody.isKinematic = true;
        item.gameObject.SetActive(false);
        counter++;
        itemsEaten++;
    }

   public int counterIndex;
   
   


    public void Action()
    {
        if (counterIndex>=clicks)return;
       
        if (storeGoals.Count is 0)
        {
            counterIndex = 0;
            return;
        }
        counterIndex++;
        if (counterIndex>=clicks)
        {
          
           
            print("a");
            var items = storeGoals[0];
            items.transform.position = outPos.position;
            //shake.DOLocalRotate(new Vector3(-20, 0, 0), .1f).SetLoops(4, LoopType.Yoyo);
            items.gameObject.SetActive(true);
            leftLid.DOLocalRotate(new Vector3(-75, 0, 0), .3f).SetEase(Ease.Linear).OnComplete((() =>
            {
                items.transform.DOScale(items.startScale, .5f).SetEase(Ease.Linear);
                
                items.transform.DOLocalJump(returnTargets[0].transform.position, 12, 1, .5f).OnComplete((() =>
                {
                    storeGoals.Remove(items);
                    items.rigidbody.isKinematic = false;
                   

                }));
                leftLid.DOLocalRotate(new Vector3(0, 0, 0), .3f).SetDelay(.1f).SetEase(Ease.Linear);
                rightLid.DOLocalRotate(new Vector3(0, 0, 0), .3f).SetDelay(.1f).SetEase(Ease.Linear);
            }));
            rightLid.DOLocalRotate(new Vector3(75, 0, 0), .3f).SetEase(Ease.Linear);
           
            counterIndex = 0;
            counter--;
            itemsEaten--;
        }
    }
}