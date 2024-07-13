using Packing.Utils;
using TMPro;
using UnityEngine;

namespace Packing.Gameplay
{
    public class OrderItem : MonoBehaviour
    {
        [SerializeField] private string _name;
        public TextMeshProUGUI _orderName;
        public ItemType ItemType;
        
        public void Init(ItemType type)
        {
            ItemType = type;
            _name = type.ToString();
            _orderName.text = $"{_name}";
        }

        public void MarkOrderComplete()
        {
            _orderName.color = Color.green;
            _orderName.text = $"<s>{_name}</s>";
        }

        public void RestOrderItem()
        {
            _orderName.text = "";
            gameObject.SetActive(false);
            _orderName.color = Color.white;
        }
    }
}
