using System;
using System.Collections.Generic;
using DG.Tweening;
using Save_System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Packing.UI.WorldScroller
{
    public class EnvironmentScrollController : MonoBehaviour
    {
        [SerializeField] private List<GameObject> _objectsToScroll;
        [SerializeField] private List<Material> backgroundMaterials;
        [SerializeField] private MeshRenderer backgroundImage;
        [SerializeField] private float _scrollDistance = 50.0f;
        [SerializeField] private Button _leftButton;
        [SerializeField] private Button _rightButton;
        [SerializeField] private float _movementTime;
        // public List<string> enviormentName;
        // public TextMeshProUGUI enviormentNameText;
        private bool _isScrolling = false;
        private int _currentIndex = 0;
        private int _tempMaterialIndex = 0;

        private void Start()
        {
            UpdateButtonStates();
            
            ScrollToObject(SaveData.Instance.currentProgressionLevel,_movementTime); //SaveData.Instance.currentLevel;
        }

        private void OnEnable()
        {
            _leftButton.onClick.AddListener(ScrollLeft);
            _rightButton.onClick.AddListener(ScrollRight);
            _leftButton.onClick.AddListener(AddSoundToLeftRightButton);
            _rightButton.onClick.AddListener(AddSoundToLeftRightButton);
        }

        private void OnDisable()
        {
            _leftButton.onClick.RemoveListener(ScrollLeft);
            _rightButton.onClick.RemoveListener(ScrollRight);
            _leftButton.onClick.RemoveListener(AddSoundToLeftRightButton);
            _rightButton.onClick.RemoveListener(AddSoundToLeftRightButton);
        }

        private void ScrollLeft()
        {
            ScrollObjects(-1, _movementTime);
        }

        private void ScrollRight()
        {
            ScrollObjects(1, _movementTime);
        }
        private void ScrollToObject(int targetIndex, float delay)
        {
            if (_isScrolling) return;

            if (targetIndex < 0 || targetIndex >= _objectsToScroll.Count) return;

            // Calculate the direction and number of steps
            int direction = targetIndex > _currentIndex ? 1 : -1;
            int steps = Mathf.Abs(targetIndex - _currentIndex);
           
            // Update the temporary material index based on direction and steps
            _tempMaterialIndex += direction * steps;
            _tempMaterialIndex = Mathf.Clamp(_tempMaterialIndex, 0, backgroundMaterials.Count - 1); // Ensure it's within bounds
            backgroundImage.material = backgroundMaterials[_tempMaterialIndex];

            // Set the new current index
            _currentIndex = targetIndex;
            _isScrolling = true;
            UpdateButtonStates();

            // Scroll all objects
            for (var index = 0; index < _objectsToScroll.Count; index++)
            {
                var targetPosition = _objectsToScroll[index].transform.position + Vector3.left * direction * _scrollDistance * steps;
                _objectsToScroll[index].transform.DOMove(targetPosition, delay).OnComplete(OnScrollComplete).SetEase(Ease.InOutSine);
            }
        }

        private void ScrollObjects(int direction, float delay)
        {
            if (_isScrolling) return;
            if (direction == 1)
            {
                _tempMaterialIndex++;
            }
            else
            {
                _tempMaterialIndex--;
            }
            backgroundImage.material = backgroundMaterials[_tempMaterialIndex];
            var newIndex = _currentIndex + direction;
            if (newIndex >= 0 && newIndex < _objectsToScroll.Count)
            {
                _currentIndex = newIndex;
                _isScrolling = true;
                UpdateButtonStates();

                for (var index = 0; index < _objectsToScroll.Count; index++)
                {
                    var targetPosition = _objectsToScroll[index].transform.position + Vector3.left * direction * _scrollDistance;
                    _objectsToScroll[index].transform.DOMove(targetPosition, delay).OnComplete(OnScrollComplete).SetEase(Ease.InOutSine);
                }
            }
        }

        private void OnScrollComplete()
        {
            _isScrolling = false;
            UpdateButtonStates();
        }

        private void UpdateButtonStates()
        {
            ProgressionCanvas.Instance.HandleFill(_currentIndex == SaveData.Instance.currentProgressionLevel);
            _leftButton.gameObject.SetActive(_currentIndex > 0);
            _rightButton.gameObject.SetActive(_currentIndex < _objectsToScroll.Count - 1);
        }

        private void AddSoundToLeftRightButton()
        {
            // play sound FX here
        }
    }
}
[Serializable]
public class Worlds
{
    public string worldName;
    public GameObject gameObject;
   public int totalObjects;
}
