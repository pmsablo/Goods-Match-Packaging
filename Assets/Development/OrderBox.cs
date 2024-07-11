
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Development.Scripts;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

public class OrderBox : MonoBehaviour
{
    public List<ItemTypes> order ;
   
    public float throwForce = 10f;  
    public float angle = 45f;  
    public List<SelectableItem> items;
    public float yOffset;
    public float force;
    public Transform dropTarget;
    Tween _tween;
    public Transform _Transform => transform;
    public List<Transform> targets;
    public static OrderBox Instance;
    public Transform target;
    void Awake()
    {
        Instance = this;
    }

    public void AddItem(SelectableItem item)
    {
        PunchBox();
        item.gameObject.SetActive(false);
        if (!items.Contains(item))
        {
            if (order.Contains(item.Types))
            {
                item.collideable = false;
               
                var index = order.IndexOf(item.Types);
                order.RemoveAt(index );
                items.Insert(0,item);
            }
            else
            { 
                //ThrowItemsPhysics(item);   
               // ThrowItems(item);   
            }
        }
    }
   
    private async void ThrowItemsPhysics(SelectableItem item)
    {
        var selectableItem = item;
        selectableItem.collideable = false;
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
    public async void ThrowItems(SelectableItem item)
    {
        await Task.Delay(TimeSpan.FromSeconds(.5f));
        var rb = item._rigidbody;
        //Vector3 direction = item.transform.position;
        //direction.y =+ 1;
        //items.RemoveAt(index);
       // rb.transform.position = direction;
           rb.transform.DOScale(1f, .01f).SetEase(Ease.Linear);
        rb.gameObject.SetActive(true);
        var desireTarget = targets[Random.Range(0, targets.Count)].position;
        rb.transform.DOJump(desireTarget, force, 1, 1).OnComplete((() =>
        {
            rb.isKinematic = false;
        }));
        // 
        //direction.y += yOffset;
        // rb.AddForce(direction*force, ForceMode.VelocityChange);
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



    public void PunchBox()
    {
        _tween.Kill();
        _tween = transform.DOScale(new Vector3(1f, .8f, 1f), .05f).SetEase(Ease.Flash).OnComplete((() =>
        {
            transform.DOScale(Vector3.one, .1f).SetEase(Ease.Linear);
        }));
    }
}
