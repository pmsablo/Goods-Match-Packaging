using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class BotController : MonoBehaviour
{
    public NavMeshAgent agent;
    public Transform storageLocation;
    public float waitTime = 3f;

    private int itemsEaten = 0;
    private const int maxItems = 3;

    void Start()
    {
        StartCoroutine(BotBehavior());
    }

    IEnumerator BotBehavior()
    {
        while (itemsEaten < maxItems)
        {
            GameObject targetItem = FindClosestTargetItem();
            if (targetItem != null)
            {
                yield return StartCoroutine(MoveToTarget(targetItem.transform));
                StoreItem(targetItem);
                itemsEaten++;
                yield return new WaitForSeconds(waitTime);
            }
        }
    }

    GameObject FindClosestTargetItem()
    {
        GameObject[] targetItems = GameObject.FindGameObjectsWithTag("TargetItem");
        GameObject closestItem = null;
        float closestDistance = Mathf.Infinity;

        foreach (GameObject item in targetItems)
        {
            float distance = Vector3.Distance(transform.position, item.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestItem = item;
            }
        }

        return closestItem;
    }

    IEnumerator MoveToTarget(Transform target)
    {
        agent.SetDestination(target.position);
        while (agent.pathPending || agent.remainingDistance > agent.stoppingDistance)
        {
            yield return null;
        }
    }

    void StoreItem(GameObject item)
    {
        // Destroy the item or handle it as needed
        Destroy(item);
    }
}
