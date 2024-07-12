using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Packing.LevelGeneration
{
    [CreateAssetMenu(fileName = "LevelsData", menuName = "ScriptableObjects/LevelsData", order = 1)]
    public class LevelsData : ScriptableObject
    {
        [TableList(ShowIndexLabels = true)]
        public List<UserLevelData> data = new List<UserLevelData>();
    }
}