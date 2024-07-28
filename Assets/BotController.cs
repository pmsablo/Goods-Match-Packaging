using System;
using System.Collections;
using System.Collections.Generic;
using Packing.Gameplay;
using Packing.LevelGeneration;
using UnityEngine;
using UnityEngine.AI;

public class BotController : MonoBehaviour
{
    public NavMeshAgent agent;
    public Transform storageLocation;
    public float waitTime = 3f;
    public List<SelectableItem> goals;
    public List<SelectableItem> storeGoals;
    private int itemsEaten = 0;
    private const int maxItems = 3;
    public bool start;
    public Transform targetItem;
    public BotCollider collider;
    public int counter;
    void Start()
    {
    }

    void Update()
    {
        if (itemsEaten >= maxItems)
        {
            agent.SetDestination(storageLocation.position);
            return;
        }

        if (start)
        {
            if (counter>=goals.Count)
            {
                counter = 0;
            }
            targetItem = goals[counter].transform; //FindClosestTargetItem();
            collider._item = goals[counter];
            agent.SetDestination(targetItem.localPosition);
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
        goals.Remove(item);
        storeGoals.Add(item);
        item.rigidbody.isKinematic = true;
        item.gameObject.SetActive(false);
        counter++;
        itemsEaten++;
    }
}