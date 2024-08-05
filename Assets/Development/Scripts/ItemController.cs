using UnityEngine;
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

    private void Start()
    {
        Application.targetFrameRate = 180;
        Input.multiTouchEnabled = false;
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
        Item.OnSelection();
        var screenPoint = mainCamera.WorldToScreenPoint(pos);
        var curScreenPoint = new Vector3(Input.mousePosition.x, Input.mousePosition.y, screenPoint.z);
        var curPosition = mainCamera.ScreenToWorldPoint(curScreenPoint);
        curPosition = new Vector3(curPosition.x, yPos, curPosition.z);
        curPosition.z = Mathf.Clamp(curPosition.z, minZ, maxZ);
        curPosition.x = Mathf.Clamp(curPosition.x, minX, maxX);
        curPosition.x += t;
        pickedItemRb.position = Vector3.Lerp(pickedItemRb.position, curPosition, Time.fixedDeltaTime * 40);
        currentVelocity = (curPosition - lastPosition) / Time.deltaTime;
        lastPosition = curPosition;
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
                    pickedItemRb.isKinematic = true;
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
        var throwDirection = currentVelocity.normalized;
        var throwSpeed = currentVelocity.magnitude;
        var throwForce = throwDirection * (throwSpeed * (force * Time.deltaTime));
        pickedItemRb.AddForce(throwForce, ForceMode.Impulse);
        pickedItemRb = null;
        Item = null;
        if (!_orderBox.thrownInBox && tutorialController.IsIntroTutorial)
        {
            Invoke(nameof(tutorialController.MoveHandToNextItem), 1.2f);
        }
    }
}