using System;
using System.Collections.Generic;
using Packing.Utils;

namespace Packing.LevelGeneration
{
    [Serializable]
    public class UserLevelData
    {
        public int duration;
        public LayerOrders difficulty;
        public List<ItemData> goals = new List<ItemData>();
        public List<ItemData> optionals = new List<ItemData>();
    }
}