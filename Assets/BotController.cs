using System.Collections.Generic;
using DG.Tweening;
using Packing.Gameplay;
using Packing.LevelGeneration;
using TMPro;
using UnityEngine;

public class BotController : MonoBehaviour
{
    public int clicks;
    public List<SelectableItem> goals;
    public List<SelectableItem> storeGoals;
    public List<Transform> returnTargets;
    private int itemsEaten = 0;
    public Transform outPos;
    private int maxItems = 3;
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
    public TextMeshProUGUI text,total;
    public int counterIndex;
    public SelectableItem target;

    void Start()
    {
        deltaTime = delay;
        text.SetText(itemsEaten.ToString());
        total.SetText("/"+maxItems.ToString());
    }

    public void RemoveItemFromGoals(SelectableItem item)
    {
        goals.Remove(item);
        target = null;
        targetItem = null;
        deltaTime = delay;
    }

    void Update()
    {
        // if (goals.Count < maxItems)
        // {
        //     maxItems = goals.Count;
        // }

        if (goals.Count == 0) return;
         if (goals.Count < maxItems)
         {
             maxItems = goals.Count;
         }
         total.SetText("/"+maxItems);
        if (itemsEaten >= maxItems) return;

        if (start)
        {
            if (deltaTime <= 0)
            {
               
                if (counter >= goals.Count) counter = 0;

                if (goals.Count > 0)
                {
                    target = goals[counter];
                    if (target == null) return;

                    targetItem = target.transform;
                   

                    if (!once)
                    {
                        once = true;
                        transform.DOLookAt(targetItem.position, 0.2f).SetEase(Ease.Linear).OnComplete(() =>
                        {
                            breeze.SetActive(true);
                            if (target.isSelected)
                            {
                                transform.rotation=Quaternion.Euler(new Vector3(0,90,0));
                                breeze.SetActive(false);
                                return;
                            }

                            targetItem.DOPunchPosition(new Vector3(0.6f, 0.6f, 0.6f), 0.3f).SetLoops(4, LoopType.Yoyo).OnComplete(() =>
                            {
                                if (target.isSelected)
                                {
                                    target = null;
                                    targetItem = null;
                                    breeze.SetActive(false);
                                    transform.rotation=Quaternion.Euler(new Vector3(0,90,0));
                                    return;
                                }
                                deltaTime = delay;
                                targetItem.DOScale(0.2f, 0.5f).SetEase(Ease.Flash);
                                targetItem.DOLocalJump(collider.transform.position, 12, 1, 0.5f).SetEase(Ease.InQuint).OnComplete(() =>
                                {
                                    breeze.SetActive(false);
                                    transform.DOScaleY(0.7f, 0.1f).SetEase(Ease.Flash).OnComplete(() =>
                                    {
                                        transform.DOScaleY(1, 0.05f).SetEase(Ease.Flash);
                                    });
                                    if (target.isSelected)
                                    {
                                        target = null;
                                        targetItem = null;
                                        breeze.SetActive(false);
                                        transform.rotation=Quaternion.Euler(new Vector3(0,90,0));
                                        return;
                                    }
                                    StoreItem(goals[counter]);
                                });
                            });
                        });
                    }
                }
            }
            else
            {
                once = false;
                deltaTime -= Time.deltaTime;
            }
        }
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
        storeGoals.Add(item);
        item.rigidbody.isKinematic = true;
        item.gameObject.SetActive(false);
        counter++;
        itemsEaten++;
        text.SetText(itemsEaten.ToString());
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
        HapticsController.Instance.PlayHaptic();

        if (counterIndex >= clicks)
        {
            deltaTime = delay;
            var items = storeGoals[0];
            items.transform.position = outPos.position;
            items.gameObject.SetActive(true);

            leftLid.DOLocalRotate(new Vector3(-75, 0, 0), 0.3f).SetEase(Ease.Linear).OnComplete(() =>
            {
                items.transform.DOScale(items.startScale, 0.5f).SetEase(Ease.Linear);
                items.transform.DOLocalJump(returnTargets[0].transform.position, 12, 1, 0.5f).OnComplete(() =>
                {
                    storeGoals.Remove(items);
                    items.rigidbody.isKinematic = false;
                });

                leftLid.DOLocalRotate(new Vector3(0, 0, 0), 0.3f).SetDelay(0.1f).SetEase(Ease.Linear);
                rightLid.DOLocalRotate(new Vector3(0, 0, 0), 0.3f).SetDelay(0.1f).SetEase(Ease.Linear);
            });

            rightLid.DOLocalRotate(new Vector3(75, 0, 0), 0.3f).SetEase(Ease.Linear);

            counterIndex = 0;
            counter--;
            itemsEaten--;
            text.SetText(itemsEaten.ToString());
        }
    }
}
