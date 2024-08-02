using System;
using System.Collections.Generic;
using Packing.Gameplay;
using Packing.Utils;
using Sirenix.OdinInspector;
using UnityEngine.Serialization;

namespace Packing.LevelGeneration
{
    [Serializable]
    public class UserLevelData
    { 
        [FoldoutGroup("LevelData")] public int time;
        [FoldoutGroup("LevelData")] public bool isBot;
        [FoldoutGroup("LevelData")] public bool isFan; 
        [FoldoutGroup("LevelData")] public bool isEarthquake;
        [FoldoutGroup("LevelData")]public LayerOrders difficulty;
        [FoldoutGroup("LevelData")] public List<ItemData> goals = new List<ItemData>();
        [FoldoutGroup("LevelData")] public List<ItemData> optionals = new List<ItemData>();
        [FoldoutGroup("LevelData")] public Order orderData;
    }
}