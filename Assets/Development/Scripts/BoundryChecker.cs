using Packing.Gameplay;
using UnityEngine;

public class BoundaryChecker : MonoBehaviour
{
    public Transform planeCenter;
    public float planeSize = 15f; // The size of your plane

    void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out SelectableItem item))
        {
            
            
            {
                Vector3 returnPosition = planeCenter.position + Random.insideUnitSphere * planeSize / 2;
                returnPosition.y = planeCenter.position.y;
                item.rigidbody.linearVelocity = Vector3.zero;
                item.rigidbody.angularVelocity = Vector3.zero;
                other.transform.position = returnPosition;
            }
        }
    }
}
