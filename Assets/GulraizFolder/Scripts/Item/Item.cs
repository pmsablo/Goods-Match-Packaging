using UnityEngine;

namespace Packing.LevelGeneration
{
    public class Item : MonoBehaviour
    {
        [SerializeField] private Rigidbody _rigidbody;
        
        public void ApplyForceToRandomize()
        {
            var randomForce = Random.insideUnitSphere * 100f;
            _rigidbody.AddForce(randomForce, ForceMode.Impulse);
            _rigidbody.AddTorque(randomForce, ForceMode.Impulse);
        }
        
    }
}