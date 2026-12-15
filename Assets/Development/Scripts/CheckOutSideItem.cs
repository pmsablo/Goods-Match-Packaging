using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Packing.Gameplay;
using UnityEngine;

public class CheckOutSideItem : MonoBehaviour
{
    public float throwForce = 10f; // Adjust the throw force as needed
    public float customHeight = 2f; // Adjust the custom height as needed
    public List<Transform> clossestPoints;
    public List<Transform> targetPoints; // Corrected the variable name to targetPoints

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out SelectableItem item))
        {
            item.rigidbody.isKinematic = true;
            item.rigidbody.linearVelocity = Vector3.zero;

            // Find the closest point from closestPoints to the item's position
            Transform closestPoint = FindClosestPoint(item.transform, clossestPoints);

            // Set the item's position to the closest point
            if (closestPoint != null)
            {
                item.transform.position = closestPoint.position;
            }

            // Find the closest target point
            Transform closestTarget = FindClosestPoint(item.transform, targetPoints);

            // Move the item to the closest target point
            if (closestTarget != null)
            {
                StartCoroutine(MoveItemToTarget(item, closestTarget.position));
            }
            else
            {
                StartCoroutine(MoveItemToTarget(item, targetPoints[0].position));
            }
            // item.rigidbody.isKinematic = true;
            // item.rigidbody.velocity = Vector3.zero;
            //
            // // Find the closest point from clossestPoints to the item's position
            // Transform closestPoint = null;
            // float minDistance = float.MaxValue;
            //
            // foreach (Transform point in clossestPoints)
            // {
            //     float distance = Vector3.Distance(item.transform.position, point.position);
            //     if (distance < minDistance)
            //     {
            //         minDistance = distance;
            //         closestPoint = point;
            //     }
            // }
            //
            // // Set the item's position to the closest point
            // if (closestPoint != null)
            // {
            //     item.transform.position = closestPoint.position;
            // }
            //
            // // Find the closest target point
            // Transform closestTarget = null;
            // minDistance = float.MaxValue;
            //
            // foreach (Transform point in targetPoints)
            // {
            //     float distance = Vector3.Distance(item.transform.position, point.position);
            //     if (distance < minDistance)
            //     {
            //         minDistance = distance;
            //         closestTarget = point;
            //     }
            // }
            //
            // // Move the item to the closest target point
            // if (closestTarget != null)
            // {
            //     
            //     item.transform.DOMove(closestTarget.position, 4f)
            //         .SetDelay(0.2f)
            //         .SetEase(Ease.Linear)
            //         .OnComplete(() =>
            //         {
            //             item.rigidbody.isKinematic = false;
            //           
            //         });
            // }
            // else
            // {
            //     item.rigidbody.DOMove(targetPoints[0].position, 4f)
            //         .SetDelay(0.2f)
            //         .SetEase(Ease.Linear)
            //         .OnComplete(() =>
            //         {
            //             item.rigidbody.isKinematic = false;
            //         });
            // }
        }
    }
    private IEnumerator MoveItemToTarget(SelectableItem item, Vector3 targetPosition)
    {
        // Use DOTween to set the initial position
        item.transform.DOMove(targetPosition, 1f).SetEase(Ease.Linear);

        // Wait for the initial movement to complete
        yield return new WaitForSeconds(1.2f);

        // Set the item to non-kinematic to use physics for final adjustments
        item.rigidbody.isKinematic = false;

        // Add force towards the target position to ensure physics-based movement
        Vector3 direction = (targetPosition - item.transform.position).normalized;
        item.rigidbody.AddForce(direction * 5f, ForceMode.VelocityChange);

        // Wait for the item to reach the target position
        float distance = Vector3.Distance(item.transform.position, targetPosition);
        while (distance > 0.1f)
        {
            distance = Vector3.Distance(item.transform.position, targetPosition);
            yield return null;
        }

        // Stop the item's movement once it reaches the target
        item.rigidbody.linearVelocity = Vector3.zero;
    }
    private Transform FindClosestPoint(Transform itemTransform, List<Transform> points)
    {
        Transform closestPoint = null;
        float minDistance = float.MaxValue;

        foreach (Transform point in points)
        {
            float distance = Vector3.Distance(itemTransform.position, point.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                closestPoint = point;
            }
        }

        return closestPoint;
    }
}
