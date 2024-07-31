using DG.Tweening;
using Save_System;
using UnityEngine;

namespace Packing.Tutorial
{
    public class TutorialController : MonoBehaviour
    {
        [Header("Tutorial Refs")]
        [SerializeField] private Camera _mainCamera;
        [SerializeField] private RectTransform _handIcon;
        [SerializeField] private GameObject _screenOverlay;
        [SerializeField] private GameObject _tutorialText;

        [Header("Robot Ref")] 
        [SerializeField] private BotController _robotGameObject;
        
        private Tweener _handAnimation;
        private float _handAppearanceDelay = 1.1f;
        private int _handIconOffsetX = 110;
        private int _handIconOffsetY = 15;
        private int _currentIndex;
    
        public bool IsTutorial { get; set; }
        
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
            // further implementation here
        }
    
        private void StartRobotTutorial()
        {
            IsTutorial = true;
            if (_robotGameObject.ItemsEaten < 2)
            {
                SetHand(_robotGameObject.gameObject.transform);
                EnableScreenOverlay();
                EnableTutorialText();
            }
            else
            {
                StopTutorial();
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

        public void StopTutorial()
        {
            IsTutorial = false;
            DisableHandIcon();
            DisableScreenOverlay();
            DisableTutorialText();
        }

        private void EnableHandIcon()
        {
            _handIcon.gameObject.SetActive(true);
        }

        private void EnableScreenOverlay()
        {
            _screenOverlay.gameObject.SetActive(true);
        }

        private void EnableTutorialText()
        {
            _tutorialText.gameObject.SetActive(true);
        }

        private void DisableHandIcon()
        {
            _handIcon.gameObject.SetActive(false);
        }

        private void DisableScreenOverlay()
        {
            _screenOverlay.gameObject.SetActive(false);
        }

        private void DisableTutorialText()
        {
            _tutorialText.gameObject.SetActive(false);
        }
    }

}
