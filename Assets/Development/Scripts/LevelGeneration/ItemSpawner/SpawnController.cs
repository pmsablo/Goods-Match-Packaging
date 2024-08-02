using UnityEngine;
using System.Collections.Generic;
using Packing.Gameplay;
using Packing.Utils;
using Save_System;
using Sirenix.OdinInspector;
using TMPro;

namespace Packing.LevelGeneration
{
    public class SpawnController : MonoBehaviour
    {
        [SerializeField] private LevelsData _levelsData;
        [SerializeField] private Transform _itemsParent;
        [SerializeField] private SpawnLayersManager _spawnLayersManager;
        [SerializeField] private OrderSystem _orderSystem;
        [SerializeField] private GameObject colliders;
        [SerializeField] private TextMeshProUGUI _levelText;
        [SerializeField] private GameTimer _timer;
       // [SerializeField] Moves _moves;
        [SerializeField] private BotController _bot;
        private List<SelectableItem> _goalItems;
        private List<SelectableItem> _optionalItems;
        private List<Item> _goalItemsList;
        
        public UserLevelData currentUserdata;
        public ProgressionManager progressionManager;
        
        private void Start()
        {
            _goalItems = new List<SelectableItem>();
            _optionalItems = new List<SelectableItem>();
            _goalItemsList = new List<Item>();
            var levelNumber = SaveData.Instance.currentLevel;
            _levelText.SetText($"{levelNumber+1}");
            if (SaveData.Instance.collectedData.Count>0)
            {
                progressionManager.gameObject.SetActive(true);
                progressionManager.LoadOldLoadData(true);
                UIController.Instance.LoadProgressionScene();
            }
            else
            {
                Play();
            }
        }

        [Button]
        public void Play()
        {
            var levelNumber = SaveData.Instance.currentLevel;
            SpawnItemsForLevel(levelNumber);
        }

        private void SpawnItemsForLevel(int levelIndex)
        {
            if (levelIndex < 0 || levelIndex >= _levelsData.data.Count)
            {
                Debug.LogError("Invalid level index.");
                return;
            }

            currentUserdata = _levelsData.data[levelIndex];
            _timer.StartTime(currentUserdata.time);
            
           // _moves.Init(currentUserdata.time);
            foreach (var itemData in currentUserdata.goals)
            {
                SpawnItem(itemData, true);
            }
            foreach (var itemData in currentUserdata.optionals)
            {
                SpawnItem(itemData, false);
            }
            if (currentUserdata.isBot)
            {
                IgniteBot();
            }
            _orderSystem.LoadLevel(currentUserdata.orderData);
            Invoke(nameof(OffCollider),4);
        }

        public void OffCollider()
        {
            colliders.SetActive(false);
        }
        
        private void SpawnItem(ItemData itemData, bool isGoal)
        {
            var spawnPoints = GetSpawnPoints(currentUserdata.difficulty);
            for (int index = 0; index < itemData.count; index++)
            {
                var itemObject = Instantiate(itemData.item, spawnPoints.GetRandomPosition(), Quaternion.identity);
                itemObject.transform.SetParent(_itemsParent);
                itemData.goal = isGoal;
                _goalItemsList.Add(itemObject);
                if (isGoal)
                {
                    _goalItems.Add(itemObject.gameObject.GetComponent<SelectableItem>());
                }
                else
                {
                    _optionalItems.Add(itemObject.gameObject.GetComponent<SelectableItem>());
                }
            }
        }

        [Button]
        public void IgniteBot()
        {
            _bot.StartRobot(_goalItemsList);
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

        public List<SelectableItem> GetCurrentGoalsList()
        {
            return _goalItems;
        }

        public List<SelectableItem> GetCurrentOptionalsList()
        {
            return _optionalItems;
        }

        public SelectableItem GetGoalItem(int index)
        {
            return _goalItems[index];
        }

        public List<Item> GetAllItemsList()
        {
            return _goalItemsList;
        }
    }
}
