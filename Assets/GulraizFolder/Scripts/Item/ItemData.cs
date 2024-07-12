using System;
using System.Collections.Generic;
using Packing.Utils;
using UnityEngine;

namespace Packing.LevelGeneration
{
    [Serializable]
    public class ItemData
    {
        public Item item;
        public int count;
        [HideInInspector] public bool goal;
        public List<LayerOrders> layers;

        public ItemData(Item item, int count, bool goal, List<LayerOrders> layers)
        {
            this.item = item;
            this.count = count;
            this.goal = goal;
            this.layers = layers;
        }
    }
}