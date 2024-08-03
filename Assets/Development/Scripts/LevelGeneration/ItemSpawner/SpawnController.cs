using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using DG.Tweening;
using Packing.Gameplay;
using Packing.Utils;
using Save_System;
using Sirenix.OdinInspector;
using TMPro;

namespace Packing.LevelGeneration
{
    public class SpawnController : MonoBehaviour
    {
        [SerializeField] private List<LevelsData> _levels;
        [SerializeField] private Transform _itemsParent;
        [SerializeField] private SpawnLayersManager _spawnLayersManager;
        [SerializeField] OrderSystem _orderSystem;
        [SerializeField] GameObject colliders;
        [SerializeField] TextMeshProUGUI _levelText;
        [SerializeField] GameTimer _timer;
        [SerializeField] EarthQuake _earthQuake;
        [SerializeField] BotController _bot;
        [SerializeField] GameObject _fan;
        private List<SelectableItem> _goalItems;
        private List<SelectableItem> _optionalItems;
        private List<Item> _goalItemsList;
        public UserLevelData currentUserdata;
        public List<SelectableItem> boosters;
        LevelsData _levelsData;
        private void Start()
        {
            _levelsData = _levels[SaveData.Instance.currentProgressionLevel];
            _goalItems = new List<SelectableItem>();
            _optionalItems = new List<SelectableItem>();
            _goalItemsList = new List<Item>();
            var levelNumber = SaveData.Instance.currentLevel;
            _levelText.SetText($"{levelNumber+1}");
            Play();
            // if (SaveData.Instance.collectedData.Count>0)
            // {
            //     progressionManager.gameObject.SetActive(true);
            //     progressionManager.LoadOldLoadData(true);
            //     UIController.Instance.LoadProgressionScene();
            // }
            // else
            // {
            //     Play();
            // }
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
            SpawnBoosterItem();
            if (currentUserdata.isBot)
            {
                IgniteBot();
            }
            _orderSystem.LoadLevel(currentUserdata.orderData);
           if (currentUserdata.isEarthquake)
           {
               _earthQuake.LoadData(_goalItemsList);
           }
           if (currentUserdata.isFan)
           {
               _fan.SetActive(true);
           }
            Invoke(nameof(OffCollider),4);
        }

        public void OffCollider()
        {
            colliders.SetActive(false);
            
           
        }
        
        private void SpawnItem(ItemData itemData, bool isGoal)
        {
           // foreach (var layer in itemData.layers)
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
        } 
        private void SpawnBoosterItem()
        {
            if (SaveData.Instance.isMagnet>0)
            {
                var spawnPoints = GetSpawnPoints(currentUserdata.difficulty);
                for (int index = 0; index <  SaveData.Instance.isMagnet; index++)
                {
                    var itemObject = Instantiate(_levelsData.magnetBoosters, spawnPoints.GetRandomPosition(), Quaternion.identity);
                    itemObject.transform.SetParent(_itemsParent);
                    boosters.Add(itemObject);
                    SaveData.Instance.isMagnet --;
                }
               
            }
            if (SaveData.Instance.isTime>0)
            {
                var spawnPoints = GetSpawnPoints(currentUserdata.difficulty);
                for (int index = 0; index < SaveData.Instance.isTime; index++)
                {
                    var itemObject = Instantiate(_levelsData.timeBoosters, spawnPoints.GetRandomPosition(), Quaternion.identity);
                    itemObject.transform.SetParent(_itemsParent);
                    boosters.Add(itemObject);
                    SaveData.Instance.isTime --;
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
