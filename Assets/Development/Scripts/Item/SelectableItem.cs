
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
            rigidbody.angularDamping = 4;
            rigidbody.linearDamping = 0f;
            rigidbody.sleepThreshold = 0.05f;
            // Stops piles from popping/jittering: overlapping items are pushed apart gently, with more solver passes.
            rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic; // fast falls must not tunnel through the floor
            rigidbody.maxDepenetrationVelocity = 2f;
            rigidbody.solverIterations = 12;
            rigidbody.solverVelocityIterations = 4;
            if (collider.sharedMaterial == null) collider.sharedMaterial = LandingMaterial;
            startScale = transform.localScale;

        }

        public void OnSelection()
        {
            transform.rotation=Quaternion.Euler(customRotation);
        }

        public void SetCollider(bool isCollider) => collider.enabled = isCollider;
   


        [Tooltip("Extra gravity while falling, so items drop fast and land with weight.")]
        public float fallGravityMultiplier = 2.5f;
        [Tooltip("Gravity scale for an aim-assisted throw; set by ItemController, cleared on the first hit.")]
        [HideInInspector] public float flightGravityScale;
        [HideInInspector] public Vector3 assistTarget;
        [Tooltip("How close (horizontally) to the box centre an assisted throw is caught into the box.")]
        public float assistCatchRadius = 3f;

        private void CatchIntoBox()
        {
            flightGravityScale = 0f;
            if (isSelected || OrderBox.Instance == null) return;
            Selection(OrderBox.Instance);
        }

        [Header("Landing")]
        [Tooltip("Seconds of heavy damping after a landing, so items settle at once instead of rocking.")]
        public float settleTime = 0.35f;
        private float _settleUntil;

        [Header("Keep on screen")]
        [Tooltip("Viewport margins: left, right, bottom, top (fractions of the screen).")]
        public Vector4 screenMargin = new Vector4(0.04f, 0.04f, 0.1f, 0.12f);
        private static Camera _camera;

        private void FixedUpdate()
        {
            if (rigidbody == null || rigidbody.isKinematic) return;

            if (flightGravityScale > 0f)
            {
                // Assisted throw: one consistent gravity for the whole arc so it lands exactly in the box.
                rigidbody.AddForce(Physics.gravity * (flightGravityScale - 1f), ForceMode.Acceleration);
                // The box is a solid collider, so catch the item as it drops over the opening and tween it inside.
                var p = rigidbody.position;
                var flat = new Vector2(p.x - assistTarget.x, p.z - assistTarget.z).magnitude;
                if (rigidbody.linearVelocity.y < 0f && flat < assistCatchRadius) CatchIntoBox();
                return;
            }

            if (rigidbody.IsSleeping()) return;

            var settling = Time.time < _settleUntil;
            rigidbody.linearDamping = settling ? 6f : 0f;
            rigidbody.angularDamping = settling ? 12f : 4f;

            KeepOnScreen();

            // Only while genuinely falling: forcing resting items every step keeps them awake and jittering.
            if (rigidbody.linearVelocity.y > -1.5f) return;
            rigidbody.AddForce(Physics.gravity * (fallGravityMultiplier - 1f), ForceMode.Acceleration);
        }

        // Pull items that drift out of the camera frame back onto the screen edge, at the same height.
        private void KeepOnScreen()
        {
            if (_camera == null) _camera = Camera.main;
            if (_camera == null) return;
            var position = rigidbody.position;
            var viewport = _camera.WorldToViewportPoint(position);
            var clamped = new Vector3(
                Mathf.Clamp(viewport.x, screenMargin.x, 1f - screenMargin.y),
                Mathf.Clamp(viewport.y, screenMargin.z, 1f - screenMargin.w), viewport.z);
            if (Mathf.Approximately(clamped.x, viewport.x) && Mathf.Approximately(clamped.y, viewport.y)) return;

            var ray = _camera.ViewportPointToRay(clamped);
            if (!new Plane(Vector3.up, position).Raycast(ray, out var distance)) return;
            var inside = ray.GetPoint(distance);
            rigidbody.position = inside;
            var velocity = rigidbody.linearVelocity;
            rigidbody.linearVelocity = new Vector3(0f, velocity.y, 0f);
        }

        // Soft landing: no bounce, enough friction to settle instead of sliding.
        private static PhysicsMaterial _landingMaterial;
        private static PhysicsMaterial LandingMaterial => _landingMaterial ??= new PhysicsMaterial("ItemLanding")
        {
            bounciness = 0f,
            dynamicFriction = 0.5f,
            staticFriction = 0.6f,
            bounceCombine = PhysicsMaterialCombine.Minimum,
            frictionCombine = PhysicsMaterialCombine.Average
        };

        [Header("Throw bounce")]
        [Tooltip("Set when the player throws the item: its first landing gets one small real bounce.")]
        [HideInInspector] public bool justThrown;
        [Tooltip("Upward bounce speed per unit of impact speed on a thrown item's first landing.")]
        public float throwBounce = 0.3f;
        public float maxThrowBounce = 6f;

        private void OnCollisionEnter(Collision collision)
        {
            if (rigidbody == null) return;
            if (flightGravityScale > 0f && collision.collider.GetComponentInParent<OrderBox>() != null)
            {
                CatchIntoBox(); // assisted throw clipped the box rim: still counts as in
                return;
            }
            flightGravityScale = 0f;
            if (rigidbody.isKinematic || !collider.enabled) return;
            var impact = collision.relativeVelocity.magnitude;
            if (impact <= 1.5f) return;
            var v = rigidbody.linearVelocity;

            // A thrown item's first landing: one small, real hop, then it settles on the next touch.
            if (justThrown)
            {
                justThrown = false;
                if (impact > 3f)
                {
                    var hop = Mathf.Min(impact * throwBounce, maxThrowBounce);
                    rigidbody.linearVelocity = new Vector3(v.x * 0.6f, Mathf.Max(v.y, hop), v.z * 0.6f);
                    return;
                }
            }

            // Any other landing (e.g. the level-start drop): no bounce back up, then settle quickly.
            rigidbody.linearVelocity = new Vector3(v.x * 0.5f, Mathf.Min(v.y, 0f), v.z * 0.5f);
            rigidbody.angularVelocity *= 0.4f;
            _settleUntil = Time.time + settleTime;
        }

        public void Selection(OrderBox box)
        {
            transform.DOKill();
            transform.localRotation = Quaternion.identity;
            rigidbody.linearVelocity = Vector3.zero;
            rigidbody.isKinematic = true;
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
            }));
            transform.DOScale(.2f, .15f).SetEase(Ease.Flash);
        }

        public void ResetSelectable()
        {
            rigidbody.linearVelocity = Vector3.zero;
            rigidbody.isKinematic = false;
        }
    }
}
