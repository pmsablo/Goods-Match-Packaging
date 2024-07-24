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
            item.rigidbody.velocity = Vector3.zero;

            // Find the closest point from clossestPoints to the item's position
            Transform closestPoint = null;
            float minDistance = float.MaxValue;

            foreach (Transform point in clossestPoints)
            {
                float distance = Vector3.Distance(item.transform.position, point.position);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    closestPoint = point;
                }
            }

            // Set the item's position to the closest point
            if (closestPoint != null)
            {
                item.transform.position = closestPoint.position;
            }

            // Find the closest target point
            Transform closestTarget = null;
            minDistance = float.MaxValue;

            foreach (Transform point in targetPoints)
            {
                float distance = Vector3.Distance(item.transform.position, point.position);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    closestTarget = point;
                }
            }

            // Move the item to the closest target point
            if (closestTarget != null)
            {
                item.rigidbody.DOMove(closestTarget.position, 2.4f)
                    .SetDelay(0.2f)
                    .SetEase(Ease.Linear)
                    .OnComplete(() =>
                    {
                        item.rigidbody.isKinematic = false;
                        // Apply force to throw the item towards the target point
                        Vector3 direction = (targetPoints[Random.Range(0, targetPoints.Count)].position - item.transform.position).normalized;
                        direction.y = customHeight;
                       // item.rigidbody.AddForce(direction * throwForce, ForceMode.VelocityChange);
                    });
            }
            else
            {
                item.rigidbody.DOMove(targetPoints[0].position, 2.4f)
                    .SetDelay(0.2f)
                    .SetEase(Ease.Linear)
                    .OnComplete(() =>
                    {
                        item.rigidbody.isKinematic = false;
                        // Apply force to throw the item towards the target point
                        Vector3 direction = (targetPoints[Random.Range(0, targetPoints.Count)].position - item.transform.position).normalized;
                        direction.y = customHeight;
                        //item.rigidbody.AddForce(direction * throwForce, ForceMode.VelocityChange);
                    });
            }
        }
    }
}
