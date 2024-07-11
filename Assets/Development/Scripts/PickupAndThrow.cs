using System;
using UnityEngine;

public class PickupAndThrow : MonoBehaviour
{
    public float pickUpRange = 5f;
   // public Transform holdPoint;
    public float throwForceMultiplier = 10f;

    public GameObject heldObject;
    public Rigidbody heldObjectRb;
    public Vector3 lastMousePosition;
    public Vector3 dragDirection;
    public Camera _cam;
    Vector3 _screenPoint;
    Vector3 _curScreenPoint;
    Vector3 _curPosition;
    public float _yOffset,_offsetZ;
    void Awake()
    {
        _cam=Camera.main;
    }

    void FixedUpdate()
    {
        if (Input.GetMouseButtonDown(0))
        {
            var ray = _cam.ScreenPointToRay(Input.mousePosition);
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
            // if (heldObject == null)
            // {
            //     TryPickUp();
            // }
            // else
            // {
            //     ThrowObject();
            // }
        }

        if (Input.GetMouseButton(0))
        {
            if (heldObject)
            {
                _screenPoint        = _cam.WorldToScreenPoint(heldObject.transform.position);
                _curScreenPoint     = new Vector3(Input.mousePosition.x, Input.mousePosition.y, _screenPoint.z);
                _curPosition        = _cam.ScreenToWorldPoint(_curScreenPoint);
                _curPosition        = new Vector3(_curPosition.x,_yOffset, _curPosition.z);
                _curPosition =  new Vector3(_curPosition.x, _yOffset, _curPosition.z);
               // _curPosition.x      = Mathf.Clamp(_curPosition.x, GridManager.Instance.MinX, GridManager.Instance.MaxX);
                // if (!GridManager.Instance.isUsingXZGrid)
                //     _curPosition.y      = Mathf.Clamp(_curPosition.y, GridManager.Instance.MinY, GridManager.Instance.MaxY);
                // else
                // {
                //     _curPosition.z      = Mathf.Clamp(_curPosition.z, GridManager.Instance.MinY, GridManager.Instance.MaxY);
                // }
                heldObject.transform.position = Vector3.Lerp(heldObject.transform.position , _curPosition, Time.fixedDeltaTime * 30f);
            }
        }

        // if (heldObject)
        // {
        //     if (Input.GetMouseButton(1))
        //     {
        //         Vector3 currentMousePosition = Input.mousePosition;
        //         dragDirection = (currentMousePosition - lastMousePosition).normalized;
        //         lastMousePosition = new Vector3(currentMousePosition.x,5,currentMousePosition.z);
        //     }
        //     else if (Input.GetMouseButtonUp(0))
        //     {
        //         ThrowObject();
        //     }
        // }

        // if (heldObject != null)
        // {
        //     
        //
        //     if (Input.GetMouseButtonDown(1))
        //     {
        //         lastMousePosition = Input.mousePosition;
        //     }
        //
        //     if (Input.GetMouseButton(1))
        //     {
        //         Vector3 currentMousePosition = Input.mousePosition;
        //         dragDirection = (currentMousePosition - lastMousePosition).normalized;
        //         lastMousePosition = new Vector3(currentMousePosition.x,5,currentMousePosition.z);
        //     }
       // }
    }

    void TryPickUp()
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

    void ThrowObject()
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
