using DG.Tweening;
using Packing.Gameplay;
using Packing.LevelGeneration;
using Save_System;
using UnityEngine;
using UnityEngine.UI;

namespace Packing.Tutorial
{
    public class TutorialController : MonoBehaviour
    {
        [Header("Tutorial Refs")] 
        [SerializeField] private Camera _mainCamera;
        [SerializeField] private RectTransform _handIcon;

        [Header("Intro Refs")] 
        [SerializeField] private GameObject _introScreenOverlay;
        [SerializeField] private Button _introOverlayButton;
        [SerializeField] private GameObject _introTutorialTexts;
        [SerializeField] private SpawnController _spawnController;
        [SerializeField] private RectTransform _cartonBoxTarget;

        [Header("Robot Refs")] 
        [SerializeField] private BotController _robotGameObject;
        [SerializeField] private GameObject _robotScreenOverlay;
        [SerializeField] private GameObject _robotScreenTexts;

        [Header("Magnet Refs")] 
        
        private Tweener _handAnimation;
        private Tweener _handMoveAnimation;
        private float _handAppearanceDelay = 0.15f;
        private int _handIconOffsetX = 110;
        private int _handIconOffsetY = 20;
        private int _handMovementOffset = 40;
        private int _cartonBoxOffset = 50;
        private int _currentIndex;
        private SelectableItem _currentTargetItem;

        public bool IsTutorial { get; private set; }
        public bool OnIntroScreenOverlay { get; set; }

        private void OnEnable()
        {
            _introOverlayButton.onClick.AddListener(OnContinueIntroTutorial);
        }

        private void OnDisable()
        {
            _introOverlayButton.onClick.RemoveListener(OnContinueIntroTutorial);
        }

        public void CheckLevelForSpecificTutorialActivation()
        {
            var currentLevel = SaveData.Instance.currentLevel;
            switch (currentLevel)
            {
                case 0:
                    Invoke(nameof(StartIntroTutorial), _handAppearanceDelay);
                    break;
                case 1:
                    Invoke(nameof(StartRobotTutorial), _handAppearanceDelay);
                    break;
                case 2:
                    Invoke(nameof(StartMagnetTutorial), _handAppearanceDelay);
                    break;
            }
        }

        private void StartIntroTutorial()
        {
            IsTutorial = true;
            _introScreenOverlay.gameObject.SetActive(true);
            _introTutorialTexts.gameObject.SetActive(true);
            OnIntroScreenOverlay = true;
        }

        private void OnContinueIntroTutorial()
        {
            OnIntroScreenOverlay = false;
            _introScreenOverlay.gameObject.SetActive(false);
            _introTutorialTexts.gameObject.SetActive(false);
            ShowHandOnItem();
        }

        private void ShowHandOnItem()
        {
            _currentIndex = 0;
            _currentTargetItem = FindNextItem(_currentIndex);
            if (_currentTargetItem != null)
            {
                var item = _spawnController.GetGoalItem(_currentIndex);
                MoveHand(item.transform, _cartonBoxTarget.transform);
            }
            else
            {
                StopIntroTutorial();
                Debug.Log("Intro Tutorial Complete!");
            }
        }

        private SelectableItem FindNextItem(int startIndex)
        {
            var currentGoalItems = _spawnController.GetCurrentGoalsList();
            for (int index = startIndex; index < currentGoalItems.Count; index++)
            {
                var targetItem = currentGoalItems[startIndex];
                if (currentGoalItems.Contains(targetItem))
                {
                    _currentIndex = index;
                    return targetItem;
                }
            }

            return null;
        }

        private void StartRobotTutorial()
        {
            IsTutorial = true;
            if (_robotGameObject.ItemsEaten < 2)
            {
                SetHand(_robotGameObject.gameObject.transform);
                _robotScreenOverlay.gameObject.SetActive(true);
                _robotScreenTexts.gameObject.SetActive(true);
            }
            else
            {
                StopRobotTutorial();
                Debug.Log("Robot Tutorial Complete!");
            }
        }

        private void StartMagnetTutorial()
        {
            IsTutorial = true;
            // further implementation here
        }

        private void SetHand(Transform cellTransform)
        {
            var desiredPos = _mainCamera.WorldToScreenPoint(cellTransform.position);
            desiredPos.y -= _handIconOffsetY;
            desiredPos.x += _handIconOffsetX;
            _handIcon.position = desiredPos;
            EnableHandIcon();
            HandAnimationTween();
        }

        private void HandAnimationTween()
        {
            _handAnimation?.Kill();
            _handAnimation = _handIcon
                .DOAnchorPos(new Vector2(_handIcon.anchoredPosition.x + 30, _handIcon.anchoredPosition.y - 55), 0.5f)
                .SetLoops(-1, LoopType.Yoyo)
                .SetEase(Ease.InOutSine);
        }

        private void MoveHand(Transform item, Transform cartonBox)
        {
            var itemScreenPosition = _mainCamera.WorldToScreenPoint(item.position);
            itemScreenPosition.y -= _handMovementOffset;
            itemScreenPosition.x += _handMovementOffset;
            _handIcon.position = itemScreenPosition;
            EnableHandIcon();
            _handMoveAnimation?.Kill();
            _handMoveAnimation = _handIcon
                .DOMove(new Vector3(cartonBox.position.x + _cartonBoxOffset, cartonBox.position.y - _cartonBoxOffset), 1.85f)
                .SetLoops(-1, LoopType.Restart)
                .SetEase(Ease.InOutSine);
        }

        public void StopRobotTutorial()
        {
            IsTutorial = false;
            DisableHandIcon();
            _robotScreenOverlay.gameObject.SetActive(false);
            _robotScreenTexts.gameObject.SetActive(false);
        }

        public void StopIntroTutorial()
        {
            IsTutorial = false;
            DisableHandIcon();
            _introScreenOverlay.gameObject.SetActive(false);
            _introTutorialTexts.gameObject.SetActive(false);
        }

        private void EnableHandIcon()
        {
            _handIcon.gameObject.SetActive(true);
        }

        private void DisableHandIcon()
        {
            _handIcon.gameObject.SetActive(false);
        }

        public void OnItemSelected(SelectableItem selectableItem)
        {
            if (selectableItem.type == _currentTargetItem.type)
            {
                DisableHandIcon();
                _handMoveAnimation?.Kill();
                _currentIndex++;
                Invoke(nameof(ShowHandOnItem), _handAppearanceDelay);
            }
            else
            {
                _currentTargetItem = FindNextItem(_currentIndex);
                if (_currentTargetItem)
                {
                    var item = _spawnController.GetGoalItem(_currentIndex);
                    MoveHand(item.transform, _cartonBoxTarget.transform);
                }
                else
                {
                    _handMoveAnimation?.Kill();
                    DisableHandIcon();
                    Debug.Log("No more active items available!");
                }
            }
        }
        
        public void MoveHandToNextItem()
        {
            _currentIndex++;
            _currentTargetItem = FindNextItem(_currentIndex);
            if (_currentTargetItem != null)
            {
                var item = _spawnController.GetGoalItem(_currentIndex);
                MoveHand(item.transform, _cartonBoxTarget.transform);
            }
            else
            {
                _handMoveAnimation?.Kill();
                DisableHandIcon();
                Debug.Log("No more active items available!");
            }
        }
    }
}