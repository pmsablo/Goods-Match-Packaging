using System.Collections;
using System.Collections.Generic;
using Packing.Gameplay;
using UnityEngine;

public class BoxCollisionHandle : MonoBehaviour
{
    public OrderBox Box;
    void OnTriggerStay(Collider other)
    {
        if (other.TryGetComponent(out SelectableItem item))
        {
            if (!item.isSelected)
            {
                item.Selection(Box);
            }
               
        }
    }
}
