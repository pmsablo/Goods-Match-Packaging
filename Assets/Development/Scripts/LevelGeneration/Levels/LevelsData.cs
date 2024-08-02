using System.Collections.Generic;
using Packing.Gameplay;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Packing.LevelGeneration
{
    [CreateAssetMenu(fileName = "LevelsData", menuName = "LevelsData/Levels", order = 1)]
    public class LevelsData : ScriptableObject
    {
        [TableList(ShowIndexLabels = true)]
        public List<UserLevelData> data = new List<UserLevelData>();

        public SelectableItem magnetBoosters;
        public SelectableItem timeBoosters;
        //public ItemData magnetBoosters;
    }
}