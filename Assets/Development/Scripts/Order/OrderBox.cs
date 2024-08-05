using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Development.Scripts;
using DG.Tweening;
using Packing.LevelGeneration;
using Packing.Tutorial;
using Packing.Utils;
using Save_System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Packing.Gameplay
{
    public class OrderBox : MonoBehaviour
    {
        
        public List<OrderItem> order;
        public float throwForce = 10f;
        public float angle = 45f;
        public Transform leftSide;
        public Transform rightSide;
        public float force;
        public Transform dropTarget;
        public ParticleSystem particle;
        public Transform boxTarget;
        public GameObject smogParticle;
        public float itemJump = 12;
        public BoxAnimator Animator;
        public Transform _Transform => transform;
        public List<Transform> targets;
        public static OrderBox Instance;
        public Transform target;
        public float dropDelay;
        Vector3 startPos;
        Tween _tween;
        public bool LevelComplete;
        public IOrderHandler orderController;
        public BotController bot;
        public List<Collider> colliders;
        [SerializeField] private TutorialController _tutorialController;
        private bool tutorialTriggered = false;
        public bool thrownInBox = false;
        
        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            startPos = transform.localPosition;
        }

        public void InitBox()
        {
            smogParticle.SetActive(true);
            
            transform.DOMove(boxTarget.position, 1f).SetEase(Ease.Linear)
                .OnComplete((() =>
                {
                    smogParticle.SetActive(false);
                    orderController.RevelOrder();
                    particle.gameObject.SetActive(true);
                }));
            AudioManager.instance?.BoxIn();
        }

        public void AddItem(SelectableItem item)
        {
            bot.RemoveItemFromGoals(item);
            item.gameObject.SetActive(false);
            HapticsController.Instance.PlayHaptic();
            PunchBox(0);
            particle.Stop();
            particle.Play();
            var foundItem = order.Find(type => type.ItemType == item.type);
            if (foundItem)
            {
                thrownInBox = true;
                if (!tutorialTriggered && _tutorialController.IsIntroTutorial)
                {
                    tutorialTriggered = true;
                    _tutorialController.StopIntroTutorial();
                }
                foundItem.MarkOrderComplete();
                order.Remove(foundItem);
            }
            else
            {
                BoosterLogic(item);
            }
            if (order.Count is 0)
            {
                if (!SaveData.Instance.firstTime)
                {
                    SaveData.Instance.firstTime = true;
                }
                EventSystem.OnStopMagnet();
                GameStates.gameStates = State.Pause;
                Invoke(nameof(OrderComplete), .5f);
            }
        }

        public void BoosterLogic(SelectableItem item)
        {
            switch (item.booster)
            {
                case Boosters.Magnet:
                    if (!_tutorialController.OnMagnetScreenOverlay)
                    {
                        _tutorialController.StopMagnetTutorial();
                    }
                    item.gameObject.SetActive(false);
                    EventSystem.Magnet();
                    break;
                case Boosters.Time:
                    item.gameObject.SetActive(false);
                    EventSystem.OnTime();
                    break;
                case Boosters.Hint:
                    break;
                case Boosters.None:
                    StartCoroutine(ThrowItems(item));
                    break;
            }
        }
        
        private void OrderComplete()
        {
            foreach (var collider in colliders)collider.enabled=false;
            
            bot.ResetRobot();
            orderController.HideOrder();
            LevelComplete= orderController.VerifyOrder();
            Animator.OrderComplete();
            StartCoroutine(MoveLeft());
        }

        private IEnumerator MoveLeft()
        {
            AudioManager.instance.OrderComplete();
            particle.gameObject.SetActive(false);
            particle.Stop();
            var _target = transform.localPosition;
            float speed = 0;
            AudioManager.instance.BoxOut();
            DOTween.To(x => speed = x, 0, 3f, 2f).SetEase(Ease.InCubic);
            _target.z += 30;
            if (LevelComplete)
            {
                Debug.LogError("Done with Level");
                bot.ReturnBot();
            }
            smogParticle.SetActive(true);
            while (transform.localPosition != _target)
            {
                transform.localPosition = Vector3.MoveTowards(transform.localPosition, _target, speed);
                yield return null;
            }
            smogParticle.SetActive(false);
            ResetBox();
        }

        private async void ThrowItemsPhysics(SelectableItem item)
        {
            var selectableItem = item;
            var transform1 = selectableItem.transform;
            var position = transform1.localPosition;
            position.y = -5;
            transform1.localPosition = position;
            selectableItem.gameObject.layer = 6;
            var direction = CalculateThrowDirection();
            var rigidbody = selectableItem.rigidbody;
            rigidbody.transform.DOScale(1f, .01f).SetEase(Ease.Linear);
            await Task.Delay(TimeSpan.FromSeconds(.5));
            rigidbody.gameObject.SetActive(true);
            rigidbody.isKinematic = false;
            rigidbody.AddForce(direction, ForceMode.VelocityChange);
            StartCoroutine(ChangeLayer(1, selectableItem.gameObject));
        }

        private IEnumerator ChangeLayer(float delay, GameObject go)
        {
            yield return new WaitForSeconds(delay);
            go.layer = 1;
        }

        private IEnumerator ThrowItems(SelectableItem item)
        {
            yield return new WaitForSeconds(dropDelay);
            item.transform.DOScale(item.startScale, .01f).SetEase(Ease.Linear).OnComplete((() =>
            {
                item.gameObject.SetActive(true);
                var desireTarget = targets[Random.Range(0, targets.Count)].position;
                item.transform
                    .DORotate(new Vector3(Random.Range(90, -90), Random.Range(90, -90), Random.Range(90, -90)), .3f)
                    .SetEase(Ease.Linear).SetLoops(2, LoopType.Incremental);
                item.transform.DOJump(desireTarget, force, 1, .6f)
                    .OnComplete((() =>
                    {
                        item.SetCollider(true);
                        item.rigidbody.isKinematic = false;
                        
                    })).SetEase(Ease.Linear);
            }));
        }

        private Vector3 CalculateThrowDirection()
        {
            var targetPosition = target.position;
            var startPosition = transform.position;

            // Calculate the distance and direction to the target
            var direction = targetPosition - startPosition;
            var distance = direction.magnitude;

            // Calculate the velocity needed to throw the object to the target at the given angle
            var throwAngle = angle * Mathf.Deg2Rad;

            // Calculate the initial velocity (v) needed to cover the distance (d) with the given angle (a)
            var v2 = (distance * Physics.gravity.magnitude) / (Mathf.Sin(2 * throwAngle));
            var velocity = Mathf.Sqrt(v2);

            // Calculate the velocity components
            var vx = velocity * Mathf.Cos(throwAngle);
            var vy = velocity * Mathf.Sin(throwAngle);

            // Create the velocity vector
            var velocityVector = direction.normalized;
            velocityVector *= vx; // Scale by the horizontal velocity
            velocityVector.y = vy; // Set the vertical velocity

            return velocityVector;
        }

        private void PunchBox(float delay)
        {
            _tween.Kill();
            _tween = transform.DOScale(new Vector3(1f, .6f, 1f), .075f).SetDelay(delay).SetEase(Ease.Linear)
                .OnComplete((() =>
                {
                    AudioManager.instance.AddSound();
                    transform.DOScale(Vector3.one, .1f).SetEase(Ease.OutCubic);
                }));
        }

        private void ResetBox()
        {
            foreach (var collider in colliders)collider.enabled=true;
            Animator.OrderReset();
            transform.position = startPos;
            orderController.CallOrder();
        }
    }
}
