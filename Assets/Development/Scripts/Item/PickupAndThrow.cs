using UnityEngine;

namespace Packing.Gameplay
{
    public class PickupAndThrow : MonoBehaviour
    {
        public float pickUpRange = 5f;
        public float throwForceMultiplier = 10f;
        public GameObject heldObject;
        public Rigidbody heldObjectRb;
        public Vector3 lastMousePosition;
        public Vector3 dragDirection;
        public Camera _camera;
        private Vector3 _screenPoint;
        private Vector3 _curScreenPoint;
        private Vector3 _curPosition;
        public float _yOffset;
        public float _offsetZ;

        private void Awake()
        {
            _camera = Camera.main;
        }

        private void FixedUpdate()
        {
            if (Input.GetMouseButtonDown(0))
            {
                var ray = _camera.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit, pickUpRange))
                {
                    if (hit.collider.gameObject.CompareTag("PickUp"))
                    {
                        heldObject = hit.collider.gameObject;
                        heldObjectRb = heldObject.GetComponent<Rigidbody>();
                        if (heldObjectRb != null)
                        {
                            heldObjectRb.isKinematic = true;
                        }

                        heldObjectRb.position = new Vector3(heldObjectRb.position.x, 5, heldObjectRb.position.z);
                    }
                }
            }

            if (Input.GetMouseButton(0))
            {
                if (heldObject)
                {
                    _screenPoint = _camera.WorldToScreenPoint(heldObject.transform.position);
                    _curScreenPoint = new Vector3(Input.mousePosition.x, Input.mousePosition.y, _screenPoint.z);
                    _curPosition = _camera.ScreenToWorldPoint(_curScreenPoint);
                    _curPosition = new Vector3(_curPosition.x, _yOffset, _curPosition.z);
                    _curPosition = new Vector3(_curPosition.x, _yOffset, _curPosition.z);
                    heldObject.transform.position = Vector3.Lerp(heldObject.transform.position, _curPosition,
                        Time.fixedDeltaTime * 30f);
                }
            }
        }

        private void TryPickUp()
        {
            var ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, pickUpRange))
            {
                if (hit.collider.gameObject.CompareTag("PickUp"))
                {
                    heldObject = hit.collider.gameObject;
                    heldObjectRb = heldObject.GetComponent<Rigidbody>();
                    if (heldObjectRb != null)
                    {
                        heldObjectRb.isKinematic = true;
                    }

                    heldObjectRb.position = new Vector3(Input.mousePosition.x, 5, Input.mousePosition.z);
                }
            }
        }

        private void ThrowObject()
        {
            if (heldObjectRb != null)
            {
                heldObjectRb.isKinematic = false;
                heldObjectRb.AddForce(dragDirection * throwForceMultiplier, ForceMode.VelocityChange);
            }

            heldObject = null;
            heldObjectRb = null;
        }
    }
}