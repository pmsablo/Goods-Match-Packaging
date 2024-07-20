// using UnityEngine;
// using Lean.Touch;
// using Packing.Gameplay;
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
//
//     void Start()
//     {
//         LeanTouch.OnFingerDown += OnFingerDown;
//         LeanTouch.OnFingerUp += OnFingerUp;
//     }
//
//     void Update()
//     {
//        // if (GameStates.gameStates != State.Play) return;
//
//         // Drag the item
//         if (isDragging)
//         {
//             if (LeanTouch.Fingers.Count > 0)
//             {
//                 LeanFinger finger = LeanTouch.Fingers[0];
//                 Ray ray = mainCamera.ScreenPointToRay(finger.ScreenPosition);
//
//                 if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity))
//                 {
//                     Vector3 currentPosition = hit.point;
//                     currentPosition.y = yPos;
//                     currentPosition.z += offset.z;
//                     currentPosition.x += offset.x;
//
//                     currentVelocity = (currentPosition - lastPosition) / Time.deltaTime;
//                     pickedItemRb.position = currentPosition;//Vector3.MoveTowards(pickedItemRb.position, currentPosition, Time.fixedDeltaTime * moveSpeed);
//                     lastPosition = currentPosition;
//                 }
//             }
//         }
//     }
//
//     private void OnFingerDown(LeanFinger finger)
//     {
//         if (Item is not null|| pickedItemRb!=null)return;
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
//                     isDragging = true;
//                     pickedItemRb.isKinematic = true;
//                     lastPosition = hit.point;
//                     lastPosition.y = yPos;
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
    public Vector3 offset;
    public LayerMask groundLayer;
    public LayerMask selectableLayer;
    public Rigidbody pickedItemRb;
    private bool isDragging = false;
    private Vector3 lastPosition;
    private Vector3 currentVelocity;
    private float dragStartTime;
    public float externalForce;
    public SelectableItem Item;
    public Slider Slider;
    public float moveSpeed;
    private Vector3 _screenPoint;
    private Vector3 _curScreenPoint;
    private Vector3 _curPosition;
    private float _yOffset;
    private float _offsetZ;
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
        if (isDragging)
        {
            if (LeanTouch.Fingers.Count > 0)
            {
                LeanFinger finger = LeanTouch.Fingers[0];
                Ray ray = mainCamera.ScreenPointToRay(finger.ScreenPosition);

                if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity))
                {
                    _screenPoint = mainCamera.WorldToScreenPoint(pickedItemRb.position);
                    _curScreenPoint = new Vector3(Input.mousePosition.x, Input.mousePosition.y, _screenPoint.z);
                    _curPosition = mainCamera.ScreenToWorldPoint(_curScreenPoint);
                    _curPosition = new Vector3(_curPosition.x, yPos, _curPosition.z + zOffset);
                    pickedItemRb.position = Vector3.Lerp(pickedItemRb.position, _curPosition, Time.fixedDeltaTime * Slider.value);
                    lastPosition = _curPosition;
                }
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
                    item.transform.rotation=quaternion.identity;
                    isDragging = true;
                    pickedItemRb.isKinematic = true;
                    lastPosition = hit.point;
                    lastPosition.y = yPos;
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
                Item = null;
                pickedItemRb.AddForce(throwForce * (Time.fixedDeltaTime * Slider.value), ForceMode.VelocityChange);
                pickedItemRb = null;
            }
        }
    }

    void OnDestroy()
    {
        LeanTouch.OnFingerDown -= OnFingerDown;
        LeanTouch.OnFingerUp -= OnFingerUp;
    }
}
