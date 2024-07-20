using System;
using UnityEngine;
using Lean.Touch;
using Packing.Gameplay;
using UnityEngine.EventSystems;

public class DragObject : MonoBehaviour,IPointerDownHandler, IPointerUpHandler
{
  [SerializeField] bool _isMoving = false;
  private Vector3   _screenPoint    = Vector3.zero;
  private Vector3   _curScreenPoint = Vector3.zero;
  private Vector3   _curPosition    = Vector3.zero;
  private Rigidbody _rigidbody      = null;
   Camera _cam;
  public float _yOffset;
 public  float _offsetZ;

   void Start()
   {
     _cam = Camera.main;
   }

   public void OnPointerDown(PointerEventData eventData)
  {
   
    _isMoving = true;
  }

  public void OnPointerUp(PointerEventData eventData)
  {
    _isMoving = false;
  }

  void FixedUpdate()
  {
    if (_isMoving is false)
    {
      // CameraController.allowMovement = true;

      return;
    }
        
    _screenPoint        = _cam.WorldToScreenPoint(transform.position);
    _curScreenPoint     = new Vector3(Input.mousePosition.x, Input.mousePosition.y, _screenPoint.z);
    _curPosition        = _cam.ScreenToWorldPoint(_curScreenPoint);
    _curPosition        = new Vector3(_curPosition.x,_yOffset, _curPosition.z);
    _curPosition = new Vector3(_curPosition.x, _curPosition.y, _offsetZ);
   
    transform.position = Vector3.Lerp(transform.position, _curPosition, Time.fixedDeltaTime * 30f);
    // CameraController.allowMovement = false; checky check

  }
}
