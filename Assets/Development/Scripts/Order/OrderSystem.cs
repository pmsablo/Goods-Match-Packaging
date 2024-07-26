using System;
using System.Collections;
using System.Collections.Generic;
using Development.Scripts;
using DG.Tweening;
using Packing.Utils;
using Sirenix.OdinInspector;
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
        [SerializeField] ProgressionManager _progression;
        [SerializeField] TextMeshProUGUI currentSubLevelText;
        [SerializeField] TextMeshProUGUI totalSubLevelText;
        [SerializeField] RectTransform _goalUI;
        [SerializeField] BoxCollisionHandle _magnet;
        [SerializeField] BoxCollisionHandle _nonMagnet;
        public int SubLevelNumber;
        private void Start()
        {
            
            _orderBox.orderController = this;
        }

        void OnEnable()
        {
            EventSystem._magnet += MagnetEffect;
        }

        void OnDisable()
        {
            EventSystem._magnet -= MagnetEffect;
        }

        [Button]
        public void MagnetEffect()
        {
            //if (on)
            {
                _nonMagnet.gameObject.SetActive(false);
                _magnet.gameObject.SetActive(true);
            }
            // else
            // {
            //     _nonMagnet.gameObject.SetActive(true);
            //     _magnet.gameObject.SetActive(false);
            // }
        }
        public void CallOrder()
        {
            if (SubLevelNumber >= _currentOrder.Orders.Count)
            {
                print("No OrderLeft");
                LevelComplete();
              //  _progression.gameObject.SetActive(true);
               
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
            
            if (  SubLevelNumber>=_currentOrder.Orders.Count)
            {
                Debug.LogError("complete");
            }
            else
            {
                _currentSubOrder = _currentOrder.Orders[SubLevelNumber];
              
                ReadyBox();
            }
            currentSubLevelText.SetText($"{SubLevelNumber+1}");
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
            
            _progression.AddCollectedItems(_currentSubOrder);
        }

        public bool VerifyOrder()
        {
            bool levelDone = false;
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
            UIController.Instance.LoadProgressionPanel();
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
            GameStates.gameStates = State.Play;
        }

        public void RevelOrder()
        {
            StartCoroutine(ShowItems());
            _goalUI.DOAnchorPosY(0, .4f).SetEase(Ease.OutQuint);
        }
        
    }
    
}
