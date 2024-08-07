using DG.Tweening;
using Packing.Gameplay;
using Packing.LevelGeneration;
using Packing.Utils;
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
        [SerializeField] private RectTransform _cartonBoxTarget;
        [SerializeField] private GameObject _screenOverlay;
        [SerializeField] private RectTransform _overlayMask;
        [SerializeField] private Button _overlayButton;
        
        [Header("Intro Refs")] 
        [SerializeField] private GameObject _introScreenOverlay;
        [SerializeField] private Button _introOverlayButton;
        [SerializeField] private GameObject _introTutorialTexts;
        [SerializeField] private SpawnController _spawnController;

        [Header("Robot Refs")] 
        [SerializeField] private BotController _robotGameObject;
        [SerializeField] private GameObject _robotScreenOverlay;
        [SerializeField] private GameObject _robotScreenTexts;

        [Header("Magnet Refs")] 
        // [SerializeField] private Button _magnetTutorialButton;
        [SerializeField] private GameObject _magnetTutorialTexts;

        [Header("Timer Refs")] 
        // [SerializeField] private Button _timerTutorialButton;
        [SerializeField] private GameObject _timerTutorialTexts;
        
        private Tweener _handAnimation;
        private Tweener _handMoveAnimation;
        private float _methodInvokeDelay = 0.5f;
        private float _handAppearanceDelay = 0.15f;
        private int _handIconOffsetX = 110;
        private int _handIconOffsetY = 20;
        private int _handMovementOffset = 40;
        private int _cartonBoxOffset = 50;
        private int _currentIndex;
        private SelectableItem _currentTargetItem;
        private SelectableItem _item;

        public bool IsIntroTutorial { get; private set; }
        public bool IsRobotTutorial { get; private set; }
        public bool IsMagnetTutorial { get; private set; }
        public bool IsTimerTutorial { get; private set; }
        public bool OnIntroScreenOverlay { get; private set; }
        public bool OnMagnetScreenOverlay { get; private set; }
        public bool OnTimerScreenOverlay { get; private set; }

        private void OnEnable()
        {
            _introOverlayButton.onClick.AddListener(OnContinueIntroTutorial);
            _overlayButton.onClick.AddListener(OnContinueTutorial);
            // _magnetTutorialButton.onClick.AddListener(OnStartMagnetTutorial);
            // _timerTutorialButton.onClick.AddListener(OnStartTimerTutorial);
        }

        private void OnDisable()
        {
            _introOverlayButton.onClick.RemoveListener(OnContinueIntroTutorial);
            _overlayButton.onClick.RemoveListener(OnContinueTutorial);
            // _magnetTutorialButton.onClick.RemoveListener(OnStartMagnetTutorial);
            // _timerTutorialButton.onClick.RemoveListener(OnStartTimerTutorial);
        }

        public void CheckLevelForSpecificTutorialActivation()
        {
            var currentLevel = SaveData.Instance.currentLevel;
            switch (currentLevel) // Adjust level number for each tutorial below:
            {
                case 0 when SaveData.Instance.level == currentLevel:
                    Invoke(nameof(StartIntroTutorial), _handAppearanceDelay);
                    break;
                // case 200:
                //     Invoke(nameof(StartRobotTutorial), _handAppearanceDelay);
                //     break;
                case 3 when SaveData.Instance.isMagnetAvailable:
                    Invoke(nameof(StartMagnetTutorial), _handAppearanceDelay);
                    break;
                case 3 when  SaveData.Instance.isTimeBoosterAvailable:
                    Invoke(nameof(StartTimerTutorial), _handAppearanceDelay);
                    break;
            }
        }

        #region Intro Tutorial
        
        private void StartIntroTutorial()
        {
            IsIntroTutorial = true;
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
        
        public void StopIntroTutorial()
        {
            IsIntroTutorial = false;
            DisableHandIcon();
            _introScreenOverlay.gameObject.SetActive(false);
            _introTutorialTexts.gameObject.SetActive(false);
        }

        #endregion

        #region Robot Tutorial

        public void StartRobotTutorial()
        {
            IsRobotTutorial = true;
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
        
        public void StopRobotTutorial()
        {
            IsRobotTutorial = false;
            DisableHandIcon();
            _robotScreenOverlay.gameObject.SetActive(false);
            _robotScreenTexts.gameObject.SetActive(false);
        }

        #endregion

        #region Magnet Tutorial

        public void OnStartMagnetTutorial()
        {
            Invoke(nameof(StartMagnetTutorial), _methodInvokeDelay);
        }

        private void StartMagnetTutorial()
        {
           
            IsMagnetTutorial = true;
            GetItemAndMoveMask(Boosters.Magnet);
            OnMagnetScreenOverlay = true;
        }
        
        public void StopMagnetTutorial()
        {
            IsMagnetTutorial = false;
            DisableHandIcon();
            _screenOverlay.gameObject.SetActive(false);
            _magnetTutorialTexts.gameObject.SetActive(false);
            SaveData.Instance.isMagnetAvailable = false;
        }

        #endregion

        #region Timer Tutorial

        public void OnStartTimerTutorial()
        {
            Invoke(nameof(StartTimerTutorial), _methodInvokeDelay);
        }

        private void StartTimerTutorial()
        {
            IsTimerTutorial = true;
            GetItemAndMoveMask(Boosters.Time);
            OnTimerScreenOverlay = true;
           
        }

        private void StopTimerTutorial()
        {
            IsTimerTutorial = false;
            DisableHandIcon();
            _screenOverlay.gameObject.SetActive(false);
            _timerTutorialTexts.gameObject.SetActive(false);
            SaveData.Instance.isTimeBoosterAvailable = false;
        }

        #endregion
        
        private void GetItemAndMoveMask(Boosters type)
        {
            var optionalItemsList = _spawnController.GetCurrentOptionalsList();
            _item = optionalItemsList.Find(item=>item.booster == type); // this only works fine if there is only one optional item in the current level data
            var itemScreenPosition = _mainCamera.WorldToScreenPoint(_item.gameObject.transform.position);
            _overlayMask.position = itemScreenPosition;
            _screenOverlay.gameObject.SetActive(true);
            if (IsMagnetTutorial)
            {
                _magnetTutorialTexts.gameObject.SetActive(true);
            } 
            else if (IsTimerTutorial)
            {
                _timerTutorialTexts.gameObject.SetActive(true);
            }
        }
        
        private void OnContinueTutorial()
        {
            if (IsMagnetTutorial)
            {
                OnMagnetScreenOverlay = false;
            } 
            else if (IsTimerTutorial)
            {
                OnTimerScreenOverlay = false;
            }
            _screenOverlay.gameObject.SetActive(false);
            _magnetTutorialTexts.gameObject.SetActive(false);
            _currentTargetItem = _item;
            if (_currentTargetItem != null)
            {
                MoveHand(_item.gameObject.transform, _cartonBoxTarget.transform);
            }
            else
            {
                if (IsMagnetTutorial)
                {
                    StopMagnetTutorial();
                    Debug.Log("Magnet Tutorial Complete!");
                }
                else if (IsTimerTutorial)
                {
                    StopTimerTutorial();
                    Debug.Log("Timer Tutorial Complete!");
                }
            }
        }

        #region Hand Icon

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
                .DOMove(new Vector3(cartonBox.position.x + _cartonBoxOffset, cartonBox.position.y - _cartonBoxOffset), 1.8f)
                .SetLoops(-1, LoopType.Restart)
                .SetEase(Ease.InOutSine);
        }

        private void EnableHandIcon()
        {
            _handIcon.gameObject.SetActive(true);
        }

        private void DisableHandIcon()
        {
            _handIcon.gameObject.SetActive(false);
        }

        #endregion

        #region Item Selection

        public void OnItemSelected(SelectableItem selectableItem)
        {
            if (!selectableItem) return;
            if (selectableItem.type == _currentTargetItem.type)
            {
                _handMoveAnimation?.Kill();
                DisableHandIcon();
                
                // if (IsIntroTutorial && !OnIntroScreenOverlay)
                // {
                //     _currentIndex++;
                //     _currentTargetItem = FindNextItem(_currentIndex);
                //     if (_currentTargetItem)
                //     {
                //         var item = _spawnController.GetGoalItem(_currentIndex);
                //         MoveHand(item.transform, _cartonBoxTarget.transform);
                //     }
                //     else
                //     {
                //         _handMoveAnimation?.Kill();
                //         DisableHandIcon();
                //     }
                // }
                // else if ((IsRobotTutorial && !OnIntroScreenOverlay) ||
                //          (IsMagnetTutorial && !OnMagnetScreenOverlay) ||
                //          (IsTimerTutorial && !OnTimerScreenOverlay))
                // {
                //     _handMoveAnimation?.Kill();
                //     DisableHandIcon();
                // }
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
            var currentGoalsList = _spawnController.GetCurrentGoalsList();
            if (currentGoalsList.Count == 0)
            {
                Debug.Log("No more active items available!");
                _handMoveAnimation?.Kill();
                DisableHandIcon();
                return;
            }
            _currentIndex = Random.Range(0, currentGoalsList.Count);
            _currentTargetItem = currentGoalsList[_currentIndex];
            if (_currentTargetItem != null)
            {
                var item = _spawnController.GetGoalItem(_currentIndex);
                MoveHand(item.transform, _cartonBoxTarget.transform);
            }
            else
            {
                _handMoveAnimation?.Kill();
                DisableHandIcon();
            }
        }

        #endregion
        
    }
}