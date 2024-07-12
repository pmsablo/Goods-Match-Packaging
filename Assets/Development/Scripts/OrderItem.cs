using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class OrderItem : MonoBehaviour
{
    public TextMeshProUGUI _orderName;
    public ItemTypes ItemType;
    [SerializeField] string _name;
   
    public void Init(ItemTypes type)
    {
        ItemType=type;
        _name = type.ToString();
        _orderName.text = $"{_name}";
    }

    public void MarkOrderComplete()
    {
        _orderName.color=Color.green;
        _orderName.text = $"<s>{_name}</s>";
    }

    public void RestOrderItem()
    {
        _orderName.text = "";
        gameObject.SetActive(false);
        _orderName.color=Color.white;
    }
}
