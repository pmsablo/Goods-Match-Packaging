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
       

        public ItemData(Item item, int count, bool goal)
        {
            this.item = item;
            this.count = count;
            this.goal = goal;
            
        }
    }
}