using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class SelectableItem : MonoBehaviour, IPointerDownHandler
{
    public Rigidbody rigidbody;
    public float durationFactor = .5f;
    public ItemTypes Type;

    void Start()
    {
        rigidbody = GetComponent<Rigidbody>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        var instance = OrderBox.Instance;
        transform.localRotation = Quaternion.identity;
        rigidbody.velocity = Vector3.zero;
        rigidbody.isKinematic = true;
        transform.DOScale(.35f, .1f).SetEase(Ease.Linear).SetDelay(.2f);
        transform.DOJump(instance.dropTarget.position, instance.itemJump, 1, durationFactor).SetEase(Ease.Linear)
            .OnComplete((() =>
            {
                instance.AddItem(this);
                transform.DOScale(.2f, .3f).SetEase(Ease.Linear);
            }));
    }

    public void ResetSelectable()
    {
        rigidbody.velocity = Vector3.zero;
        rigidbody.isKinematic = false;
    }
}