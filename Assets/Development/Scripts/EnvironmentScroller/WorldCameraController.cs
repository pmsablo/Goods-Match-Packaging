using UnityEngine;

namespace Packing.UI.WorldScroller
{
    public class WorldCameraController : MonoBehaviour
    {
        [SerializeField] private Transform cameraRotator;
        [SerializeField] private float rotationSpeed = 150f;
        [SerializeField] private float damping = 10f;
        
        private Touch _touch;
        private bool _mIsSwiping;
        private Vector2 _mStartingTouch;
        private float desiredRotation;

        private void Start()
        {
            transform.SetParent(cameraRotator);
            desiredRotation = cameraRotator.eulerAngles.y;
        }

        private void Update()
        {
            if (Input.touchCount > 0)
            {
                _touch = Input.GetTouch(0);
                if (_mIsSwiping)
                {
                    var diff = _touch.position - _mStartingTouch;
                    diff = new Vector2(diff.x / Screen.width, diff.y / Screen.width);
                    if (diff.magnitude > 0.01f)
                    {
                        if (Mathf.Abs(diff.y) > Mathf.Abs(diff.x))
                        {
                        }
                        else
                        {
                            if (diff.x < 0)
                            {
                                desiredRotation -= rotationSpeed * Time.deltaTime;
                            }
                            else
                            {
                                desiredRotation += rotationSpeed * Time.deltaTime;
                            }
                        }

                        _mIsSwiping = false;
                    }
                }

                if (_touch.phase != TouchPhase.Began && _touch.phase != TouchPhase.Moved) return;
                _mStartingTouch = _touch.position;
                _mIsSwiping = true;
            }
            else if (_touch.phase == TouchPhase.Ended)
            {
                _mIsSwiping = false;
            }

            if (Input.GetKey(KeyCode.LeftArrow))
            {
                desiredRotation += rotationSpeed * Time.deltaTime;
            }

            if (Input.GetKey(KeyCode.RightArrow))
            {
                desiredRotation -= rotationSpeed * Time.deltaTime;
            }

            var desiredRotQ = Quaternion.Euler(0, desiredRotation, 0);
            desiredRotQ.y = Mathf.Clamp(desiredRotQ.y, -10, 10);
            cameraRotator.rotation = Quaternion.Lerp(cameraRotator.rotation, desiredRotQ, Time.deltaTime * damping);
        }
    }
}