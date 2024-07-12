using UnityEngine;
using Random = UnityEngine.Random;

namespace Packing.LevelGeneration
{
    public class Item : MonoBehaviour
    {
        private Rigidbody _rigidbody;

        private void Start()
        {
            _rigidbody = GetComponent<Rigidbody>();
        }

        public void ApplyForceToRandomize()
        {
            var randomForce = Random.insideUnitSphere * 30f;
            _rigidbody.AddForce(randomForce, ForceMode.Impulse);
            _rigidbody.AddTorque(randomForce, ForceMode.Impulse);
        }
        
    }
}