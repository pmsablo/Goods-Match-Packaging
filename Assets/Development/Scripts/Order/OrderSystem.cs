using System;
using System.Collections;
using System.Collections.Generic;
using Packing.Utils;
using UnityEngine;

namespace Packing.Gameplay
{
    public class OrderSystem : MonoBehaviour, IOrderHandler
    {
        [SerializeField] private OrderData _orderData;
        [SerializeField] private List<OrderItem> _orderCards;
        [SerializeField] private OrderBox _orderBox;
        [SerializeField] private Order _currentOrder;
        [SerializeField] private OrderInfo _currentSubOrder;
        [SerializeField] ProgressionManager _progression;
        private void Start()
        {
            _orderBox.orderController = this;
            LoadLevel();
        }

        public void CallOrder()
        {
            
            if (LevelNumber >= _orderData.OrdersPacket.Count )
            {
                Debug.LogError("LevelFinish");
                GameStates.gameStates = State.LevelComplete;
                return;
            }
            if (SubLevelNumber >= _currentOrder.Orders.Count)
            {
                LevelComplete();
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

        private void LoadLevel()
        {
            _currentOrder = _orderData.OrdersPacket[LevelNumber];
            SetSublevel();
            _orderBox.InitBox();
        }

        private void SetSublevel()
        {
            
            if ( LevelNumber>=_orderData.OrdersPacket.Count|| SubLevelNumber>=_orderData.OrdersPacket[LevelNumber].Orders.Count)
            {
                Debug.LogError("complete");
            }
            else
            {
                _currentSubOrder = _orderData.OrdersPacket[LevelNumber].Orders[SubLevelNumber];
                ReadyBox();
            }
            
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

        public void VerifyOrder()
        {
            if (SubLevelNumber >= _currentOrder.Orders.Count - 1)
            {
                SubLevelNumber = 0;
                LevelComplete();
            }
            else
            {
                SubLevelNumber++;
            }
        }

        private void LevelComplete()
        {
            LevelNumber++;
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
        }

        void OnDisable()
        {
            LevelNumber = 0;
            SubLevelNumber = 0;
        }

        public int LevelNumber
        {
            get => PlayerPrefs.GetInt("Level");
            set => PlayerPrefs.SetInt("Level", value);
        }

        public int SubLevelNumber
        {
            get => PlayerPrefs.GetInt("SubLevel");
            set => PlayerPrefs.SetInt("SubLevel", value);
        }
    }
    
}
