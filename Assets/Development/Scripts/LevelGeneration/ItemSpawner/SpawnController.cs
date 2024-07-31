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
        [SerializeField] private LevelsData _levelsData;
        [SerializeField] private Transform _itemsParent;
        [SerializeField] private SpawnLayersManager _spawnLayersManager;
        [SerializeField] OrderSystem _orderSystem;
        [SerializeField] GameObject colliders;
        [SerializeField] TextMeshProUGUI _levelText;
        [SerializeField] GameTimer _timer;
       // [SerializeField] Moves _moves;
        [SerializeField] BotController _bot;
        private List<Item> _itemsList;
        public List<Item> _goalItemsList;
        public UserLevelData currentUserdata;
        public ProgressionManager progressionManager;
        public List<SelectableItem> allData;
        public Transform cam;
        public float delay, force;
        private void Start()
        {
           
            _itemsList = new List<Item>();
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
            foreach (var VARIABLE in _itemsList)
            {
                allData.Add(VARIABLE.GetComponent<SelectableItem>());
            }
           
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
                    _itemsList.Add(itemObject);
                    if (isGoal)
                    {
                        _goalItemsList.Add(itemObject);
                    }
                }

               
            }
        }

        [Button]
        public void IgniteBot()
        {
           
            _bot.StartRobo(_goalItemsList);
        }

        [Button]
        public void MoveLeftAll()
        {
            StartCoroutine(Earthquake());
        }

        IEnumerator Earthquake()
        {
            for (int i = 0; i < 10; i++)
            {
                if (i%2==0)
                {
                    foreach (var item in allData)
                    {
                        item.rigidbody.AddForce(new Vector3(0,0,30)*force,ForceMode.Force);
                    }

                    cam.DOLocalMoveZ(-1, 1f).SetEase(Ease.Linear).SetRelative();
                  //  cam.DOLocalRotate(new Vector3(50, -90, 8), 1f).SetEase(Ease.Linear);
                }
                else
                {
                    foreach (var item in allData)
                    {
                        item.rigidbody.AddForce(new Vector3(0,0,-30)*force,ForceMode.Force);
                    }
                    cam.DOLocalMoveZ(1, 1f).SetEase(Ease.Linear).SetRelative();

                   // cam.DOLocalRotate(new Vector3(50, -90, -8), 1f).SetEase(Ease.Linear);
                }
                

                yield return new WaitForSeconds(delay);
            }
            cam.DOLocalRotate(new Vector3(50, -90, 0), .5f).SetEase(Ease.Linear);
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
