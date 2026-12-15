using System.Linq;
using UnityEngine;
using DG.Tweening;
using Lean.Touch;
using Packing.Gameplay;
using Packing.Tutorial;
using Packing.Utils;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ItemController : MonoBehaviour
{
    public Camera mainCamera;
    public float yPos = 1f;
    public float zOffset = 2f;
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
    [SerializeField] private TutorialController tutorialController;
    [SerializeField] private OrderBox _orderBox;
    private bool itemThrown = false;

    [Header("Throw feel")]
    [Tooltip("Release velocity = smoothed drag velocity * this. Frame-rate independent.")]
    public float throwVelocityMultiplier = 0.15f;
    public float maxThrowSpeed = 22f;
    [Range(0.05f, 1f)] public float velocitySmoothing = 0.35f;
    [Tooltip("Roll the item in the throw direction on release.")]
    public float throwSpin = 0.4f;

    [Header("Aim assist (curve into the box)")]
    public bool aimAssist = true;
    [Tooltip("Max angle (deg) between the flick direction and the box for assist to kick in.")]
    public float assistAngle = 40f;
    [Tooltip("Minimum drag speed for a flick to count as a throw.")]
    public float minAssistSpeed = 15f;
    [Tooltip("How far the arc rises above the box rim / release point, in world units.")]
    public float arcHeight = 3f;
    [Tooltip("Gravity scale during the assisted arc: higher = snappier, less floaty flight.")]
    public float arcGravityScale = 3f;
    private Collider[] _boxColliders;

    [Header("Juice")]
    public float tiltPerSpeed = 1.5f;
    public float maxTilt = 25f;
    public float rotateSpeed = 18f;

    private void Start()
    {
        Application.targetFrameRate = 180;
        Input.multiTouchEnabled = false;
        if (_orderBox != null)
        {
            // The box has several trigger colliders (basic, magnet...); the active one is picked at throw time.
            _boxColliders = _orderBox.GetComponentsInChildren<BoxCollisionHandle>(true)
                .Select(h => h.GetComponent<Collider>()).Where(c => c != null).ToArray();
        }
    }

    private void OnEnable()
    {
        LeanTouch.OnFingerDown += OnFingerDown;
        LeanTouch.OnFingerUp += OnFingerUp;
        //SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        LeanTouch.OnFingerDown -= OnFingerDown;
        LeanTouch.OnFingerUp -= OnFingerUp;
        //  SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Application.targetFrameRate = 180;
    }
    
    private void FixedUpdate()
    {
        if (!isDragging) return;
        var pos = pickedItemRb.position;
        pos.x += zOffset;
        var screenPoint = mainCamera.WorldToScreenPoint(pos);
        var curScreenPoint = new Vector3(Input.mousePosition.x, Input.mousePosition.y, screenPoint.z);
        var curPosition = mainCamera.ScreenToWorldPoint(curScreenPoint);
        curPosition = new Vector3(curPosition.x, yPos, curPosition.z);
        curPosition.z = Mathf.Clamp(curPosition.z, minZ, maxZ);
        curPosition.x = Mathf.Clamp(curPosition.x, minX, maxX);
        curPosition.x += t;

        var previous = pickedItemRb.position;
        pickedItemRb.MovePosition(Vector3.Lerp(previous, curPosition, 1f - Mathf.Exp(-40f * Time.fixedDeltaTime)));

        // Velocity of the item itself (not the raw finger target), smoothed so a single noisy step can't ruin the throw.
        var rawVelocity = (pickedItemRb.position - previous) / Time.fixedDeltaTime;
        rawVelocity.y = 0f;
        currentVelocity = Vector3.Lerp(currentVelocity, rawVelocity, velocitySmoothing);
        lastPosition = curPosition;

        // Juicy: smoothly turn to the pick-up rotation and lean against the movement while dragging.
        var target = Quaternion.Euler(Item.customRotation);
        var speed = currentVelocity.magnitude;
        if (speed > 0.01f)
        {
            var axis = Vector3.Cross(Vector3.up, currentVelocity / speed);
            var angle = -Mathf.Min(speed * tiltPerSpeed, maxTilt);
            target = Quaternion.AngleAxis(angle, axis) * target;
        }
        pickedItemRb.MoveRotation(Quaternion.Slerp(pickedItemRb.rotation, target,
            1f - Mathf.Exp(-rotateSpeed * Time.fixedDeltaTime)));
    }

    // If the flick points at the box, bend the throw into a clean arc that lands inside it.
    public Vector3 ApplyAimAssist(Vector3 from, Vector3 dragVelocity, Vector3 raw, out float gravityScale, out Vector3 target)
    {
        gravityScale = 0f;
        target = Vector3.zero;
        if (!aimAssist || _boxColliders == null) return raw;
        Collider boxCollider = null;
        foreach (var c in _boxColliders)
        {
            if (c == null || !c.enabled || !c.gameObject.activeInHierarchy) continue;
            if (boxCollider == null || c.bounds.size.sqrMagnitude > boxCollider.bounds.size.sqrMagnitude) boxCollider = c;
        }
        if (boxCollider == null) return raw;

        var flatDrag = new Vector3(dragVelocity.x, 0f, dragVelocity.z);
        if (flatDrag.magnitude < minAssistSpeed) return raw;

        target = boxCollider.bounds.center;
        var toBox = target - from;
        var flatTo = new Vector3(toBox.x, 0f, toBox.z);
        if (flatTo.magnitude < 0.5f) return raw;
        if (Vector3.Angle(flatDrag, flatTo) > assistAngle) return raw;

        // Lob over the rim and drop into the box from above, so the item never clips the box wall.
        var g = -Physics.gravity.y * arcGravityScale;
        var apex = Mathf.Max(from.y, boxCollider.bounds.max.y) + arcHeight;
        var up = Mathf.Sqrt(2f * g * (apex - from.y));
        var time = up / g + Mathf.Sqrt(2f * (apex - target.y) / g);

        gravityScale = arcGravityScale;
        return new Vector3(flatTo.x / time, up, flatTo.z / time);
    }

    private void OnFingerDown(LeanFinger finger)
    {
        if (tutorialController.OnIntroScreenOverlay || tutorialController.OnMagnetScreenOverlay || tutorialController.OnTimerScreenOverlay) return;
        if (GameStates.gameStates != State.Play) return;
        {
            isDragging = false;
        }
        //if (Item != null || pickedItemRb != null) return;
        if (pickedItemRb) return;
        var ray = mainCamera.ScreenPointToRay(finger.ScreenPosition);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 200, selectableLayer))
        {
            if (hit.collider.TryGetComponent(out SelectableItem item))
            {
                if (item.notAvailable) return;
                if ((tutorialController.IsIntroTutorial || tutorialController.IsMagnetTutorial || tutorialController.IsTimerTutorial) 
                    && !tutorialController.OnIntroScreenOverlay 
                    && !tutorialController.OnMagnetScreenOverlay
                    && !tutorialController.OnTimerScreenOverlay)
                {
                    // tutorialController.MoveHandToNextItem();
                    tutorialController.OnItemSelected(item);
                }
                pickedItemRb = item.rigidbody;
                if (pickedItemRb != null)
                {
                    AudioManager.instance.ItemPick();
                    HapticsController.Instance.PlayHaptic();
                    isDragging = true;
                    currentVelocity = Vector3.zero;
                    pickedItemRb.isKinematic = true;
                    pickedItemRb.interpolation = RigidbodyInterpolation.Interpolate;
                    lastPosition = hit.point;
                    lastPosition.y = yPos;
                    pickedItemRb.position = lastPosition;
                    Item = item;
                    Item.isSelected = true;
                    dragStartTime = Time.time;
                    itemThrown = false;
                }
            }
            else if (hit.collider.TryGetComponent(out BotController controller))
            {
                controller.ReturnItem();
            }
        }
    }

    private void OnFingerUp(LeanFinger finger)
    {
        if (!isDragging) return;
        isDragging = false;
        if (pickedItemRb == null) return;
        Item.isSelected = false;
        pickedItemRb.isKinematic = false;
        pickedItemRb.interpolation = RigidbodyInterpolation.None;
        Item.justThrown = true;
        var throwVelocity = Vector3.ClampMagnitude(currentVelocity * throwVelocityMultiplier, maxThrowSpeed);
        throwVelocity = ApplyAimAssist(pickedItemRb.position, currentVelocity, throwVelocity, out var arcGravity, out var boxTarget);
        Item.flightGravityScale = arcGravity; // keeps the arc exact until the item reaches the box
        Item.assistTarget = boxTarget;
        pickedItemRb.AddForce(throwVelocity, ForceMode.VelocityChange);
        pickedItemRb.AddTorque(Vector3.Cross(Vector3.up, throwVelocity) * throwSpin, ForceMode.VelocityChange);
        pickedItemRb = null;
        Item = null;
        if (!_orderBox.thrownInBox && tutorialController.IsIntroTutorial)
        {
            Invoke(nameof(tutorialController.MoveHandToNextItem), 1.2f);
        }
    }
}