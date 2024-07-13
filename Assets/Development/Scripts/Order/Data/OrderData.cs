using System;
using System.Collections.Generic;
using Packing.Utils;
using UnityEngine;

namespace Packing.Gameplay
{
    [CreateAssetMenu(fileName = "LevelOrders", menuName = "LevelOrdersData/LevelOrders", order = 1)]
    public class OrderData : ScriptableObject
    {
        public List<Order> OrdersPacket;
    }

    [Serializable]
    public class Order
    {
        public List<OrderInfo> Orders;
    }

    [Serializable]
    public class OrderInfo
    {
        public List<ItemType> orderInfo;
    }
}