
using Development.Scripts;
using DG.Tweening;
using Packing.Utils;
using UnityEngine;

namespace Packing.Gameplay
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(ItemType))]
    //[RequireComponent(typeof(MeshCollider))]
    public class SelectableItem : MonoBehaviour
    {
        public Rigidbody rigidbody;
        public Collider collider;
        public Vector3 customRotation;
        public ItemType type;
        public bool isSelected;
        public Boosters booster;
        public Vector3 startScale;
        public bool notAvailable;
        private void Start()
        {
            rigidbody = GetComponent<Rigidbody>();
            rigidbody.mass = 100;
            rigidbody.interpolation = RigidbodyInterpolation.None;
            collider = GetComponent<Collider>();
            rigidbody.angularDrag = 4;
            startScale = transform.localScale;

        }

        public void OnSelection()
        {
            transform.rotation=Quaternion.Euler(customRotation);
        }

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
                if (booster != Boosters.Magnet)
                {
                    box.AddItem(this);
                }
                else
                {
                    box.BoosterLogic(this);
                }
                
               // EventSystem.UpdateMoves();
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
