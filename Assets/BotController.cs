// using System;
// using System.Collections.Generic;
// using DG.Tweening;
// using Packing.Gameplay;
// using Packing.LevelGeneration;
// using TMPro;
// using UnityEngine;
//
// public class BotController : MonoBehaviour
// {
//     public int clicks;
//     public List<SelectableItem> goals;
//     public List<SelectableItem> storeGoals;
//     public List<Transform> returnTargets;
//     private int itemsEaten = 0;
//     public Transform outPos;
//     public int maxItems = 3;
//     public bool start;
//     public Transform targetItem;
//     public BotCollider collider;
//     public int counter;
//     public float deltaTime;
//     public float delay;
//     public Transform leftLid, rightLid;
//     public Transform shake;
//     private bool once;
//     public GameObject breeze;
//     public TextMeshProUGUI text, total;
//     public int counterIndex;
//     public SelectableItem target;
//
//    
//
//     public void RemoveItemFromGoals(SelectableItem item)
//     {
//        
//         goals.Remove(item);
//         target = null;
//         targetItem = null;
//         deltaTime = delay;
//     }
//
//     void Update()
//     {
//         if (start)
//         {
//             if (goals.Count <= maxItems)
//             {
//                 maxItems = goals.Count;
//             }
//             total.SetText("/" + maxItems);
//             if (deltaTime<=0)
//             {
//                 if (itemsEaten<maxItems)
//                 {
//                     if (goals.Count>0)
//                     {
//                         target = goals[counter];
//                         if (target.isSelected)
//                         {
//                                 counter++;
//                                 deltaTime = delay;
//                                 start = true;
//                                 return; 
//                         }
//
//                         start = false;
//                         target.rigidbody.isKinematic = true;
//                         target.notAvailable = true;
//                         targetItem = target.transform;
//                         GrabItem();
//                     }
//                 }
//             }
//             else
//             {
//                 deltaTime -= Time.deltaTime;
//             }
//         }
//     }
//
//     private void GrabItem()
//     {
//         if (!once)
//         {
//             once = true;
//             transform.DOLookAt(targetItem.position, 0.2f).SetEase(Ease.Linear).OnComplete(() =>
//             {
//                 breeze.SetActive(true);
//                 targetItem.DOPunchPosition(new Vector3(0.6f, 0.6f, 0.6f), 0.2f).SetLoops(4, LoopType.Yoyo).OnComplete(() =>
//                 {
//                     targetItem.DOScale(0.2f, 0.5f).SetEase(Ease.Flash);
//                     targetItem.DOLocalJump(collider.transform.position, 12, 1, 0.4f).SetEase(Ease.InQuint).OnComplete(() =>
//                     {
//                         breeze.SetActive(false);
//                         transform.DOScaleY(0.7f, 0.1f).SetEase(Ease.Flash).OnComplete(() =>
//                         {
//                             transform.DOScaleY(1, 0.05f).SetEase(Ease.Flash);
//                         });
//                         StoreItem(goals[counter]);
//                     });
//                 });
//             });
//         }
//     }
//     // void Update()
//     // {
//     //     
//     //     if (goals.Count == 0 || itemsEaten >= maxItems)
//     //     {
//     //         return;
//     //     }
//     //
//     //     if (start)
//     //     {
//     //         if (goals.Count <= maxItems)
//     //         {
//     //             maxItems = goals.Count;
//     //         }
//     //         total.SetText("/" + maxItems);
//     //         if (deltaTime <= 0)
//     //         {
//     //             if (counter >= goals.Count) counter = 0;
//     //             if (counter < 0) counter = 0;
//     //
//     //             if (goals.Count > 0)
//     //             {
//     //                 target = goals[counter];
//     //                 if (target.isSelected)
//     //                 {
//     //                     counter++;
//     //                     return;
//     //                 }
//     //                 target.notAvailable = true;
//     //                 
//     //                 if (target == null) return;
//     //
//     //                 targetItem = target.transform;
//     //
//     //                 if (!once)
//     //                 {
//     //                     once = true;
//     //                     transform.DOLookAt(targetItem.position, 0.2f).SetEase(Ease.Linear).OnComplete(() =>
//     //                     {
//     //                         breeze.SetActive(true);
//     //                         target.rigidbody.isKinematic = true;
//     //
//     //                         targetItem.DOPunchPosition(new Vector3(0.6f, 0.6f, 0.6f), 0.3f).SetLoops(4, LoopType.Yoyo).OnComplete(() =>
//     //                         {
//     //                             targetItem.DOScale(0.2f, 0.5f).SetEase(Ease.Flash);
//     //                             targetItem.DOLocalJump(collider.transform.position, 12, 1, 0.5f).SetEase(Ease.InQuint).OnComplete(() =>
//     //                             {
//     //                                 breeze.SetActive(false);
//     //                                 transform.DOScaleY(0.7f, 0.1f).SetEase(Ease.Flash).OnComplete(() =>
//     //                                 {
//     //                                     transform.DOScaleY(1, 0.05f).SetEase(Ease.Flash);
//     //                                 });
//     //                                 StoreItem(goals[counter]);
//     //                             });
//     //                         });
//     //                     });
//     //                 }
//     //             }
//     //         }
//     //         else
//     //         {
//     //             once = false;
//     //             deltaTime -= Time.deltaTime;
//     //         }
//     //     }
//     // }
//
//     public void StartRobo(List<Item> data)
//     {
//         foreach (var item in data)goals.Add(item.GetComponent<SelectableItem>());
//         gameObject.SetActive(true);
//         deltaTime = delay;
//         text.SetText(storeGoals.Count.ToString());
//         total.SetText("/" + maxItems);
//         start = true;
//         
//     }
//
//     public void StoreItem(SelectableItem item)
//     {
//         
//         storeGoals.Add(item);
//         item.rigidbody.isKinematic = true;
//         item.gameObject.SetActive(false);
//         counter++;
//         itemsEaten++;
//         text.SetText(itemsEaten.ToString());
//         deltaTime = delay;
//         target =  null;
//         targetItem =  null;
//         start = true;
//     }
//
//     public void Action()
//     {
//         if (counterIndex >= clicks) return;
//         if (storeGoals.Count == 0)
//         {
//             counterIndex = 0;
//             return;
//         }
//
//         counterIndex++;
//         HapticsController.Instance.PlayHaptic();
//
//         if (counterIndex >= clicks)
//         {
//
//             start = false;
//             var items = storeGoals[0];
//             items.transform.position = outPos.position;
//             items.gameObject.SetActive(true);
//             
//             leftLid.DOLocalRotate(new Vector3(-75, 0, 0), 0.3f).SetEase(Ease.Linear).OnComplete(() =>
//             {
//                 items.transform.DOScale(items.startScale, 0.5f).SetEase(Ease.Linear);
//                 items.transform.DOLocalJump(returnTargets[0].transform.position, 12, 1, 0.5f).OnComplete(() =>
//                 {
//                     storeGoals.Remove(items);
//                     deltaTime = delay;
//                     items.notAvailable = false;
//                     text.SetText(storeGoals.Count.ToString());
//                     items.rigidbody.isKinematic = false;
//                     counterIndex = 0;
//                     counter--;
//                     itemsEaten--;
//                     if (counter < 0) counter = 0;
//                     if (itemsEaten < 0) itemsEaten = 0;
//                     start = true;
//                 });
//
//                 leftLid.DOLocalRotate(new Vector3(0, 0, 0), 0.3f).SetDelay(0.1f).SetEase(Ease.Linear);
//                 rightLid.DOLocalRotate(new Vector3(0, 0, 0), 0.3f).SetDelay(0.1f).SetEase(Ease.Linear);
//             });
//
//             rightLid.DOLocalRotate(new Vector3(75, 0, 0), 0.3f).SetEase(Ease.Linear);
//
//             
//         }
//     }
// }
using System;
using System.Collections.Generic;
using DG.Tweening;
using Packing.Gameplay;
using Packing.LevelGeneration;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

public class BotController : MonoBehaviour
{
    public int clicks;
    public List<SelectableItem> goals;
    public List<SelectableItem> storeGoals;
    public List<Transform> returnTargets;
    private int itemsEaten = 0;
    public Transform outPos;
    public int maxItems = 3;
    public bool start;
    public Transform targetItem;
    public BotCollider collider;
    public int counter;
    public float deltaTime;
    public float delay;
    public Transform leftLid, rightLid;
    public Transform shake;
    private bool once;
    public GameObject breeze;
    public TextMeshProUGUI text, total;
    public int counterIndex;
    public SelectableItem target;

    public void RemoveItemFromGoals(SelectableItem item)
    {
        if (goals.Count>0)
        {
            goals.Remove(item);
            ResetRobot();
            
        }
       
    }

    void Update()
    {
        
        if (start)
        {
            if (goals.Count <= maxItems)
            {
                maxItems = goals.Count;
            }
            total.SetText("/" + maxItems);

            if (deltaTime <= 0)
            {
                if (itemsEaten < maxItems)
                {
                    if (goals.Count > 0)
                    {
                        target = goals[counter];
                        
                        if (target.isSelected )
                        {
                           ResetRobot();
                            return;
                        }
                        target.rigidbody.isKinematic = true;
                        target.notAvailable = true;
                        targetItem = target.transform;
                        GrabItem();
                    }
                }
            }
            else
            {
                deltaTime -= Time.deltaTime;
            }
        }
        
    }

    private void GrabItem()
    {
        if (!once)
        {
            once = true;
            transform.DOLookAt(targetItem.position, 0.2f).SetEase(Ease.Linear).OnComplete(() =>
            {
                breeze.SetActive(true);
                if (target.isSelected )
                {
                    ResetRobot();
                    return;
                }
                targetItem.DOPunchPosition(new Vector3(0.6f, 0.6f, 0.6f), 0.2f).SetLoops(4, LoopType.Yoyo).OnComplete(() =>
                {
                    
                    targetItem.DOScale(0.2f, 0.4f).SetEase(Ease.InQuint);
                   AudioManager.instance.TakeItem();
                    targetItem.DOLocalJump(collider.transform.position, 12, 1, 0.4f).SetEase(Ease.Flash).OnComplete(() =>
                    {
                        targetItem.gameObject.SetActive(false);
                        breeze.SetActive(false);
                        transform.DOScaleY(0.7f, 0.1f).SetEase(Ease.Flash).OnComplete(() =>
                        {
                            transform.DOScaleY(1, 0.05f).SetEase(Ease.Flash);
                        });
                        StoreItem(goals[counter]);
                    });
                });
            });
        }
    }

    public void StartRobo(List<Item> data)
    {
        foreach (var item in data)
        {
            goals.Add(item.GetComponent<SelectableItem>());
        }
        gameObject.SetActive(true);
        deltaTime = delay;
        text.SetText(storeGoals.Count.ToString());
        total.SetText("/" + maxItems);
        start = true;
    }

    public void ResetRobot()
    {
        if (target)
        {
            target.notAvailable = false;
            target.rigidbody.isKinematic = false;
            target = null;
            targetItem = null;
            breeze.SetActive(false);
            deltaTime = delay;
            once = false;
            start = true;
        }
    }

    public void StoreItem(SelectableItem item)
    {
        storeGoals.Add(item);
        item.rigidbody.isKinematic = true;
        item.gameObject.SetActive(false);
        counter++;
        itemsEaten++;
        text.SetText(itemsEaten.ToString());
        deltaTime = delay;
        target = null;
        targetItem = null;
        once = false; // Reset the once flag here
        start = true;
    }

    public void Action()
    {
        if (counterIndex >= clicks) return;
        if (storeGoals.Count == 0)
        {
            counterIndex = 0;
            return;
        }

        counterIndex++;
       AudioManager.instance.ItemHit();

        if (counterIndex >= clicks)
        {
            start = false;
            
            var items = storeGoals[0];
            items.transform.position = outPos.position;
            items.transform.localScale = items.startScale / 2;
            items.gameObject.SetActive(true);
            leftLid.DOLocalRotate(new Vector3(-75, 0, 0), 0.15f).SetEase(Ease.Linear).OnComplete(() =>
            {
                items.transform.DOScale(items.startScale, 0.5f).SetEase(Ease.InSine);
                items.transform.DOLocalJump(returnTargets[0].transform.position, 12, 1, 0.5f).OnComplete(() =>
                {
                    storeGoals.Remove(items);
                    items.gameObject.SetActive(true);;
                    deltaTime = delay;
                    items.notAvailable = false;
                    text.SetText(storeGoals.Count.ToString());
                    items.rigidbody.isKinematic = false;
                    counterIndex = 0;
                    counter--;
                    itemsEaten--;
                    if (counter < 0) counter = 0;
                    if (itemsEaten < 0) itemsEaten = 0;
                    start = true;
                });

                leftLid.DOLocalRotate(new Vector3(0, 0, 0), 0.3f).SetDelay(0.1f).SetEase(Ease.Linear);
                rightLid.DOLocalRotate(new Vector3(0, 0, 0), 0.3f).SetDelay(0.1f).SetEase(Ease.Linear);
            });

            rightLid.DOLocalRotate(new Vector3(75, 0, 0), 0.3f).SetEase(Ease.Linear);
        }
        else
        {
            transform.DOPunchPosition(new Vector3(0.6f, Random.Range(-.5f,.5f),Random.Range(-.5f,.5f)), 0.15f).SetEase(Ease.Linear);
        }
    }
}
