using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "Level", menuName = "LevelData/Level", order = 1)]
    public class OrderData :ScriptableObject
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
  public List<ItemTypes> orderInfo;
}
