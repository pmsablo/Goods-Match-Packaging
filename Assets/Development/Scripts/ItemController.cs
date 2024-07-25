using System;
using UnityEngine;
using Lean.Touch;
using Packing.Gameplay;
using Packing.Utils;
using TMPro;
using Unity.Mathematics;
using UnityEngine.SceneManagement;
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
    public float t;
    void Start()
    {
        LeanTouch.OnFingerDown += OnFingerDown;
        LeanTouch.OnFingerUp += OnFingerUp;
        
        Input.multiTouchEnabled = false;
    }
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode) { Application.targetFrameRate = 120; }

    void Update()
    {
        Text.SetText(Slider.value.ToString());

        if (isDragging)
        {
            //LeanFinger finger = LeanTouch.Fingers[0];
           // Ray ray = mainCamera.ScreenPointToRay(finger.ScreenPosition);

            //if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity))
            {
                var pos = pickedItemRb.position;
                pos.x += zOffset;
                Item.OnSelection();
                Vector3 screenPoint = mainCamera.WorldToScreenPoint(pos);
                Vector3 curScreenPoint = new Vector3(Input.mousePosition.x, Input.mousePosition.y, screenPoint.z);
                Vector3 curPosition = mainCamera.ScreenToWorldPoint(curScreenPoint);
                curPosition = new Vector3(curPosition.x , yPos, curPosition.z);
                curPosition.z = Mathf.Clamp(curPosition.z, minZ, maxZ);
                curPosition.x = Mathf.Clamp(curPosition.x, minX, maxX);
                curPosition.x += t;
                pickedItemRb.position = Vector3.Lerp(pickedItemRb.position, curPosition, Time.deltaTime * 45);
                currentVelocity = (curPosition - lastPosition) / Time.deltaTime;
                lastPosition = curPosition;
            }
        }
    }

    private void OnFingerDown(LeanFinger finger)
    {
        if (GameStates.gameStates != State.Play)return;
        {
            isDragging = false;
           
        }
        if (Item != null || pickedItemRb != null) return;

        Ray ray = mainCamera.ScreenPointToRay(finger.ScreenPosition);
        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, selectableLayer))
        {
            if (hit.collider.TryGetComponent(out SelectableItem item))
            {
                pickedItemRb = item.rigidbody;

                if (pickedItemRb != null)
                {
                  
                   isDragging = true;
                    pickedItemRb.isKinematic = true;
                    lastPosition = hit.point;
                    lastPosition.y = yPos;
                    pickedItemRb.position = lastPosition; 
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
                pickedItemRb.AddForce(throwForce, ForceMode.Impulse);
                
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
