using System.Linq;
using System.Text;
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
            _name = AddSpacesBeforeCapitals(type.ToString());
            
           
            _orderName.text = $"{_name}";
        }
        public string AddSpacesBeforeCapitals(string input)
        {
            StringBuilder result = new StringBuilder();
        
            foreach (char c in input)
            {
                if (char.IsUpper(c) && result.Length > 0)
                {
                    result.Append(' ');  // Add a space before the uppercase letter
                }
                result.Append(c);
            }
        
            return result.ToString();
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
