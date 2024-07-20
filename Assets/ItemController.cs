//
// using DG.Tweening;
// using UnityEngine;
// using Lean.Touch;
// using Packing.Gameplay;
// using TMPro;
// using Unity.Mathematics;
// using UnityEngine.UI;
//
// public class ItemController : MonoBehaviour
// {
//     public Camera mainCamera; // Reference to the main camera
//     public float yPos = 1f; // Fixed y position
//     public float zOffset = 2f; // Offset in z position
//     public Vector3 offset;
//     public LayerMask groundLayer;
//     public LayerMask selectableLayer;
//     public Rigidbody pickedItemRb;
//     private bool isDragging = false;
//     private Vector3 lastPosition;
//     private Vector3 currentVelocity;
//     private float dragStartTime;
//     public float externalForce;
//     public SelectableItem Item;
//     public Slider Slider;
//     public float moveSpeed;
//     private Vector3 _screenPoint;
//     private Vector3 _curScreenPoint;
//     private Vector3 _curPosition;
//     private float _yOffset;
//     public float _offsetZ;
//     public TextMeshProUGUI Text;
//     void Start()
//     {
//         LeanTouch.OnFingerDown += OnFingerDown;
//         LeanTouch.OnFingerUp += OnFingerUp;
//         Application.targetFrameRate = 120;
//     }
//
//     void Update()
//     {
//       Text.SetText(Slider.value.ToString());
//         if (isDragging)
//         {
//             if (LeanTouch.Fingers.Count > 0)
//             {
//                 LeanFinger finger = LeanTouch.Fingers[0];
//                 Ray ray = mainCamera.ScreenPointToRay(finger.ScreenPosition);
//
//                 if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity))
//                 {
//                     _screenPoint = mainCamera.WorldToScreenPoint(pickedItemRb.position);
//                     _curScreenPoint = new Vector3(Input.mousePosition.x, Input.mousePosition.y, _screenPoint.z);
//                     _curPosition = mainCamera.ScreenToWorldPoint(_curScreenPoint);
//                     _curPosition = new Vector3(_curPosition.x+ zOffset, yPos, _curPosition.z );
//                     pickedItemRb.position = Vector3.Lerp(pickedItemRb.position, _curPosition, Time.fixedDeltaTime * Slider.value);
//                     lastPosition = _curPosition;
//                 }
//             }
//         }
//     }
//
//     private void OnFingerDown(LeanFinger finger)
//     {
//         if (Item != null || pickedItemRb != null) return;
//         
//         Ray ray = mainCamera.ScreenPointToRay(finger.ScreenPosition);
//         if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, selectableLayer))
//         {
//             if (hit.collider.TryGetComponent(out SelectableItem item))
//             {
//                 pickedItemRb = item.rigidbody;
//
//                 if (pickedItemRb != null)
//                 {
//                     item.transform.rotation=quaternion.identity;
//                     isDragging = true;
//                     pickedItemRb.isKinematic = true;
//                     lastPosition = hit.point;
//                     lastPosition.y = yPos;
//                     lastPosition.x += zOffset;
//                    // pickedItemRb.DOMove(lastPosition,.2f).SetEase(Ease.Linear);// = lastPosition;
//                     Item = item;
//                     Item.isSelected = true;
//                     dragStartTime = Time.time;
//                 }
//             }
//         }
//     }
//
//     private void OnFingerUp(LeanFinger finger)
//     {
//         if (isDragging)
//         {
//             isDragging = false;
//             if (pickedItemRb != null)
//             {
//                 Item.isSelected = false;
//                 pickedItemRb.isKinematic = false;
//                 Vector3 throwDirection = currentVelocity.normalized;
//                 float throwSpeed = currentVelocity.magnitude;
//                 Vector3 throwForce = new Vector3(throwDirection.x, throwDirection.y, 0) * throwSpeed;
//                 Item = null;
//                 pickedItemRb.AddForce(throwForce * (Time.fixedDeltaTime * Slider.value), ForceMode.VelocityChange);
//                 pickedItemRb = null;
//             }
//         }
//     }
//
//     void OnDestroy()
//     {
//         LeanTouch.OnFingerDown -= OnFingerDown;
//         LeanTouch.OnFingerUp -= OnFingerUp;
//     }
// }

using UnityEngine;
using Lean.Touch;
using Packing.Gameplay;
using TMPro;
using Unity.Mathematics;
using UnityEngine.UI;

public class ItemController : MonoBehaviour
{
    public Camera mainCamera; // Reference to the main camera
    public float yPos = 1f; // Fixed y position
    public float zOffset = 2f; // Offset in z position
    public LayerMask groundLayer;
    public LayerMask selectableLayer;
    public Rigidbody pickedItemRb;
    private bool isDragging = false;
    private Vector3 lastPosition;
    private Vector3 currentVelocity;
    private float dragStartTime;
    public SelectableItem Item;
    public Slider Slider;
    public TextMeshProUGUI Text;

    void Start()
    {
        LeanTouch.OnFingerDown += OnFingerDown;
        LeanTouch.OnFingerUp += OnFingerUp;
        Application.targetFrameRate = 120;
    }

    void Update()
    {
        Text.SetText(Slider.value.ToString());

        if (isDragging && LeanTouch.Fingers.Count > 0)
        {
            LeanFinger finger = LeanTouch.Fingers[0];
            Ray ray = mainCamera.ScreenPointToRay(finger.ScreenPosition);

            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity))
            {
                Vector3 screenPoint = mainCamera.WorldToScreenPoint(pickedItemRb.position);
                Vector3 curScreenPoint = new Vector3(Input.mousePosition.x, Input.mousePosition.y, screenPoint.z);
                Vector3 curPosition = mainCamera.ScreenToWorldPoint(curScreenPoint);
                curPosition = new Vector3(curPosition.x + zOffset, yPos, curPosition.z);

                pickedItemRb.position = Vector3.Lerp(pickedItemRb.position, curPosition, Time.fixedDeltaTime * Slider.value);
                lastPosition = curPosition;
            }
        }
    }

    private void OnFingerDown(LeanFinger finger)
    {
        if (Item != null || pickedItemRb != null) return;

        Ray ray = mainCamera.ScreenPointToRay(finger.ScreenPosition);
        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, selectableLayer))
        {
            if (hit.collider.TryGetComponent(out SelectableItem item))
            {
                pickedItemRb = item.rigidbody;

                if (pickedItemRb != null)
                {
                    item.transform.rotation = quaternion.identity;
                    isDragging = true;
                    pickedItemRb.isKinematic = true;
                    lastPosition = hit.point;
                    lastPosition.y = yPos;
                    pickedItemRb.position = lastPosition; // Set initial position to avoid jump
                    Item = item;
                    Item.isSelected = true;
                    dragStartTime = Time.time;
                }
            }
        }
    }

    private void OnFingerUp(LeanFinger finger)
    {
        if (isDragging)
        {
            isDragging = false;
            if (pickedItemRb != null)
            {
                Item.isSelected = false;
                pickedItemRb.isKinematic = false;
                Vector3 throwDirection = currentVelocity.normalized;
                float throwSpeed = currentVelocity.magnitude;
                Vector3 throwForce = new Vector3(throwDirection.x, throwDirection.y, 0) * throwSpeed;
                pickedItemRb.AddForce(throwForce * (Time.fixedDeltaTime * Slider.value), ForceMode.VelocityChange);
                pickedItemRb = null;
                Item = null;
            }
        }
    }

    void OnDestroy()
    {
        LeanTouch.OnFingerDown -= OnFingerDown;
        LeanTouch.OnFingerUp -= OnFingerUp;
    }
}
