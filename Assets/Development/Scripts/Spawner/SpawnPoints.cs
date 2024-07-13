using System.Collections.Generic;
using UnityEngine;

namespace Packing.LevelGeneration
{
    public class SpawnPoints : MonoBehaviour
    {
        public List<Transform> spawnPoints = new List<Transform>();
        private List<int> _availableIndices = new List<int>();
        private int _startIndex;

        private void Start()
        {
            _startIndex = -1;
        }

        public Vector3 GetRespectiveSpawnPosition()
        {
            if (_startIndex >= spawnPoints.Count - 1)
            {
                _startIndex = -1;
            }
            _startIndex++;
            return spawnPoints[_startIndex].position;
        }

        public Vector3 GetRandomPosition()
        {
            var index = Random.Range(0, spawnPoints.Count - 1);
            return spawnPoints[index].position;
        }

        public Vector3 _GetRandomPosition()
        {
            if (_availableIndices.Count == 0)
            {
                Debug.Log("All spawn points have been used.");
                InitializeSpawnPoints();
                return Vector3.zero; // Handle the case when all spawn points have been used.
            }

            var randomIndex = Random.Range(0, _availableIndices.Count);
            var selectedIndex = _availableIndices[randomIndex];
            _availableIndices.RemoveAt(randomIndex);

            if (spawnPoints[selectedIndex] != null)
            {
                return spawnPoints[selectedIndex].position;
            }
            else
            {
                InitializeSpawnPoints();
                return Vector3.zero; // Handle the case when all spawn points have been used.
            }
        }

        private void InitializeSpawnPoints()
        {
            for (int index = 0; index < spawnPoints.Count; index++)
            {
                _availableIndices.Add(index);
            }
        }
    }
}