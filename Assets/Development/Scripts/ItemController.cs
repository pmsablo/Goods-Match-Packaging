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
    public float force;
    public float maxX, minX;
    public float maxZ, minZ;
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
                curPosition.z = Mathf.Clamp(curPosition.z, minZ, maxZ);
                curPosition.x = Mathf.Clamp(curPosition.x, minX, maxX);
                pickedItemRb.position = Vector3.Lerp(pickedItemRb.position, curPosition, Time.fixedDeltaTime * 30);
                currentVelocity = (curPosition - lastPosition) / Time.deltaTime;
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

                // Calculate drag speed and direction
                Vector3 throwDirection = currentVelocity.normalized;
                float throwSpeed = currentVelocity.magnitude;
                Vector3 throwForce = throwDirection * (throwSpeed * (force * Time.deltaTime));
                
                pickedItemRb.AddForce(throwForce, ForceMode.VelocityChange);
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
