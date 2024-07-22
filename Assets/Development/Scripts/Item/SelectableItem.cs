
using DG.Tweening;
using Packing.Utils;
using UnityEngine;

namespace Packing.Gameplay
{
    public class SelectableItem : MonoBehaviour
    {
        public Rigidbody rigidbody;
        public Collider collider;
       // public float durationFactor = .5f;
        public ItemType type;
        public bool isSelected;
     
        private void Start()
        {
            rigidbody = GetComponent<Rigidbody>();
            collider = GetComponent<Collider>();
        }

        // void FixedUpdate()
        // {
        //    
        //     Vector3 customGravity = Physics.gravity * gravityMultiplier;
        //     rigidbody.AddForce(customGravity, ForceMode.Acceleration);
        // }

        public void SetCollider(bool isCollider) => collider.enabled = isCollider;
   

        public void Selection(OrderBox box)
        {
            
            transform.localRotation = Quaternion.identity;
            rigidbody.velocity = Vector3.zero;
            rigidbody.isKinematic = true;
           // transform.DOScale(.35f, .1f).SetEase(Ease.Linear).SetDelay(.2f);
           SetCollider(false);
            transform.DOMove(box.transform.position, .15f).SetEase(Ease.Flash).OnComplete((() =>
            {
                box.AddItem(this);
            }));
            transform.DOScale(.2f, .15f).SetEase(Ease.Flash);
        }

        public void ResetSelectable()
        {
            rigidbody.velocity = Vector3.zero;
            rigidbody.isKinematic = false;
        }
    }
}
