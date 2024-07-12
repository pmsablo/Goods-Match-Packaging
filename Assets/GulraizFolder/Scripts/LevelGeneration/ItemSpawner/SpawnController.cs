using UnityEngine;
using System.Collections.Generic;
using Packing.Utils;
using SufianAhmad;

namespace Packing.LevelGeneration
{
    public class SpawnController : MonoBehaviour
    {
        [SerializeField] private LevelsData _levelsData;
        [SerializeField] private Transform _itemsParent;
        [SerializeField] private SpawnLayersManager _spawnLayersManager;
        private LevelPrefsHandler _levelPrefsHandler;
        private List<Item> _itemsList;

        private void Start()
        {
            _levelPrefsHandler = new LevelPrefsHandler();
            _itemsList = new List<Item>();
            var levelNumber = _levelPrefsHandler.GetCurrentLevelNumber();
            SpawnItemsForLevel(levelNumber);
        }

        private void SpawnItemsForLevel(int levelIndex)
        {
            if (levelIndex < 0 || levelIndex >= _levelsData.data.Count)
            {
                Debug.LogError("Invalid level index.");
                return;
            }

            var levelData = _levelsData.data[levelIndex];
            foreach (var itemData in levelData.goals)
            {
                SpawnItem(itemData, true);
            }
            foreach (var itemData in levelData.optionals)
            {
                SpawnItem(itemData, false);
            }
        }

        private void SpawnItem(ItemData itemData, bool isGoal)
        {
            foreach (var layer in itemData.layers)
            {
                var spawnPoints = GetSpawnPoints(layer);
                for (int index = 0; index < itemData.count; index++)
                {
                    var itemObject = Instantiate(itemData.item, spawnPoints._GetRandomPosition(), Quaternion.identity);
                    itemObject.transform.SetParent(_itemsParent);
                    itemData.goal = isGoal;
                    _itemsList.Add(itemObject);
                }
            }
        }

        private SpawnPoints GetSpawnPoints(LayerOrders layerOrder)
        {
            switch (layerOrder)
            {
                case LayerOrders.Top:
                    return _spawnLayersManager.toplayer;
                case LayerOrders.CenterTop:
                    return _spawnLayersManager.centerTopLayer;
                case LayerOrders.CenterBottom:
                    return _spawnLayersManager.centerBottomLayer;
                case LayerOrders.Bottom:
                    return _spawnLayersManager.bottomlayer;
                default:
                    return null;
            }
        }

        public List<Item> GetAllItemsList()
        {
            return _itemsList;
        }
    }
}
