
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class OrderBox : MonoBehaviour
{
    public List<OrderItem> order ;
    public float throwForce = 10f;  
    public float angle = 45f;
    public Transform leftSide, rightSide;
    public float force;
    public Transform dropTarget;
    public ParticleSystem particle;
    public float itemJump=12;
    public Transform _Transform => transform;
    public List<Transform> targets;
    public static OrderBox Instance;
    public Transform target;
    public float dropDelay;
    Tween _tween;
    public IOrderHandler orderController;
    void Awake()
    {
        Instance = this;
    }

    public void InitBox()
    {
       orderController.RevelOrder();
    }
    public void AddItem(SelectableItem item)
    {
        item.gameObject.SetActive(false);
        PunchBox(0);
        var foundItem = order.Find(type => type.ItemType == item.Types);
        if (foundItem)
        {
            foundItem.MarkOrderComplete();
            order.Remove(foundItem);
        }
        else
        {
            StartCoroutine(ThrowItems(item));   
        }
        // if (!order.Contains(item.Types))
        // {
        //     if (order.Contains(item.Types))
        //     {
        //         var index = order.IndexOf(item.Types);
        //         order.RemoveAt(index );
        //     }
        //     else
        //     { 
        //         StartCoroutine(ThrowItems(item));   
        //     }
        // }

        if (order.Count is 0)
        {
            orderController.VerifyOrder();
            OrderComplete();
        }
    }
    private void OrderComplete()
    {
        orderController.HideOrder();
        var leftRot = leftSide.localRotation;
        var rightRot = rightSide.localRotation;
        leftSide.DOLocalRotate(new Vector3(0, leftRot.y, leftRot.z), .3f).SetEase(Ease.Linear);
        rightSide.DOLocalRotate(new Vector3(-180, rightRot.y, rightRot.z), .3f).SetEase(Ease.Linear);
        StartCoroutine(MoveLeft());
    }

    private IEnumerator MoveLeft()
    {
        var _target = transform.localPosition;
        float speed = 0;
        DOTween.To(x => speed = x , 0, 3f, 2f).SetEase(Ease.InCubic);
        _target.z += 30;
        while (transform.localPosition!=_target)
        {
           
            transform.localPosition=  Vector3.MoveTowards(transform.localPosition, _target, speed);
            yield return null;
        }
    }
    private async void ThrowItemsPhysics(SelectableItem item)
    {
        var selectableItem = item;
        var transform1 = selectableItem.transform;
        var pos = transform1.localPosition;
        pos.y = -5;
        transform1.localPosition = pos;
        selectableItem.gameObject.layer = 6;
        var direction =  CalculateThrowDirection();
        var rb = selectableItem._rigidbody;
        rb.transform.DOScale(1f, .01f).SetEase(Ease.Linear);
        await Task.Delay(TimeSpan.FromSeconds(.5));
        rb.gameObject.SetActive(true);
        rb.isKinematic = false; 
        rb.AddForce(direction, ForceMode.VelocityChange);
        StartCoroutine(ChangeLayer(1, selectableItem.gameObject));
    }

    private IEnumerator ChangeLayer(float delay,GameObject go)
    {
        yield return new WaitForSeconds(delay);
        go.layer = 1;
    }
    private  IEnumerator ThrowItems(SelectableItem item)
    {
        yield return new WaitForSeconds(dropDelay);
        item.transform.DOScale(1f, .01f).SetEase(Ease.Linear).OnComplete((() =>
           {
               item.gameObject.SetActive(true);
               var desireTarget = targets[Random.Range(0, targets.Count)].position;
               item.transform
                   .DORotate(new Vector3(Random.Range(90, -90), Random.Range(90, -90), Random.Range(90, -90)), .3f)
                   .SetEase(Ease.Linear).SetLoops(2,LoopType.Incremental);
               item.transform.DOJump(desireTarget, force, 1, .6f).OnComplete((() =>
               {
                   item._rigidbody.isKinematic = false;
               })).SetEase(Ease.Linear);
           }));
    }
    

    Vector3 CalculateThrowDirection()
    {
        Vector3 targetPosition = target.position;
        Vector3 startPosition = transform.position;

        // Calculate the distance and direction to the target
        Vector3 direction = targetPosition - startPosition;
        float distance = direction.magnitude;

        // Calculate the velocity needed to throw the object to the target at the given angle
        float throwAngle = angle * Mathf.Deg2Rad;

        // Calculate the initial velocity (v) needed to cover the distance (d) with the given angle (a)
        float v2 = (distance * Physics.gravity.magnitude) / (Mathf.Sin(2 * throwAngle));
        float velocity = Mathf.Sqrt(v2);

        // Calculate the velocity components
        float vx = velocity * Mathf.Cos(throwAngle);
        float vy = velocity * Mathf.Sin(throwAngle);

        // Create the velocity vector
        Vector3 velocityVector = direction.normalized;
        velocityVector *= vx;  // Scale by the horizontal velocity
        velocityVector.y = vy;  // Set the vertical velocity

        return velocityVector;
    }



    public void PunchBox(float delay)
    {
        particle.Play();
        _tween.Kill();
        _tween = transform.DOScale(new Vector3(1f, .6f, 1f), .075f).SetDelay(delay).SetEase(Ease.Linear).OnComplete((() =>
        {
            transform.DOScale(Vector3.one, .1f).SetEase(Ease.OutCubic);
        }));
    }

    public void ResetBox()
    {
        var leftRot = leftSide.localRotation;
        var rightRot = rightSide.localRotation;
        leftSide.DOLocalRotate(new Vector3(-30, leftRot.y, leftRot.z), .3f).SetEase(Ease.Linear);
        rightSide.DOLocalRotate(new Vector3(-140, rightRot.y, rightRot.z), .3f).SetEase(Ease.Linear);
    }
}
