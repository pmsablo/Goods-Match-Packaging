using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Packing.Tutorial;
using Packing.Utils;
using TMPro;
using UnityEngine;

namespace Packing.Gameplay
{
    public class OrderSystem : MonoBehaviour, IOrderHandler
    {
        [SerializeField] private List<OrderItem> _orderCards;
        [SerializeField] private OrderBox _orderBox;
        [SerializeField] private Order _currentOrder;
        [SerializeField] private OrderInfo _currentSubOrder;
        [SerializeField] private ProgressionManager _progression;
        [SerializeField] private TextMeshProUGUI currentSubLevelText;
        [SerializeField] private TextMeshProUGUI totalSubLevelText;
        [SerializeField] private RectTransform _goalUI;
        [SerializeField] private TutorialController _tutorialController;
        private bool tutorialTriggered = false;
        
        public int SubLevelNumber;

        private void Start()
        {
            _orderBox.orderController = this;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.A))
            {
               LevelComplete();
            }
        }

        public void CallOrder()
        {
            if (SubLevelNumber >= _currentOrder.Orders.Count)
            {
                print("No OrderLeft");
                LevelComplete();
                return;
            }
            else
            {
                SetSublevel();
                _orderBox.InitBox();
            }
        }

        public void HideOrder()
        {
            foreach (var order in _orderCards)
            {
                order.RestOrderItem();
            }
        }

        public void LoadLevel(Order _order)
        {
            _currentOrder = _order;
            SetSublevel();
            //  _goalUI.DOAnchorPosY(0, .4f).SetEase(Ease.OutQuint);
            _orderBox.InitBox();
        }

        private void SetSublevel()
        {
            if (SubLevelNumber >= _currentOrder.Orders.Count)
            {
                Debug.LogError("complete");
            }
            else
            {
                _currentSubOrder = _currentOrder.Orders[SubLevelNumber];
                ReadyBox();
            }
            currentSubLevelText.SetText($"{SubLevelNumber + 1}");
            totalSubLevelText.SetText($"{_currentOrder.Orders.Count}");
        }

        private void ReadyBox()
        {
            HideOrder();
            for (int i = 0; i < _currentSubOrder.orderInfo.Count; i++)
            {
                _orderCards[i].Init(_currentSubOrder.orderInfo[i]);
                _orderBox.order.Add(_orderCards[i]);
            }
        }

        public bool VerifyOrder()
        {
            var levelDone = false;
            SubLevelNumber++;
            _goalUI.DOAnchorPosY(170, .4f).SetEase(Ease.OutQuint);
            if (SubLevelNumber >= _currentOrder.Orders.Count)
            {
                levelDone = true;
            }
            return levelDone;
        }
        
        public void LevelComplete()
        {
            GameStates.gameStates = State.LevelComplete;
            _progression.Active();
            UIController.Instance.GameWin();
            foreach (var orderInfo in _currentOrder.Orders)
            {
                _progression.AddCollectedItems(orderInfo);
            }
            // _progression.AddCollectedItems(_currentSubOrder);
            foreach (var order in _orderCards)
            {
                order.RestOrderItem();
            }
            Debug.LogError("Order Finish");
        }

        private IEnumerator ShowItems()
        {
            for (int i = 0; i < _currentSubOrder.orderInfo.Count; i++)
            {
                _orderCards[i].gameObject.SetActive(true);
                yield return new WaitForSeconds(.05f);
            }
            if (!tutorialTriggered && !_tutorialController.IsIntroTutorial)
            {
                tutorialTriggered = true;
                _tutorialController.CheckLevelForSpecificTutorialActivation();
            }
            GameStates.gameStates = State.Play;
        }

        public void RevelOrder()
        {
            StartCoroutine(ShowItems());
            _goalUI.DOAnchorPosY(0, .4f).SetEase(Ease.OutQuint);
        }
    }
}