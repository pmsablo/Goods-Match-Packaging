using DG.Tweening;
using Packing.LevelGeneration;
using SufianAhmad;
using UnityEngine;
using UnityEngine.UI;

namespace Packing.Gameplay.Boosts
{
    public class BoostsController : MonoBehaviour
    {
        [Header("Spawner Refs")] [SerializeField]
        private SpawnController _spawnController;

        [SerializeField] private SpawnPoints _spawnPoints;

        [Header("Fan Booster Refs")] [SerializeField]
        private Button _fanBoosterButton;

        [SerializeField] private ParticleSystem _fanVFX;

        [Header("Magnet Booster Refs")] [SerializeField]
        private MagnetBooster _magnetBooster;

        private void OnEnable()
        {
            _fanBoosterButton.onClick.AddListener(ActivateFanBooster);
        }

        private void OnDisable()
        {
            _fanBoosterButton.onClick.RemoveListener(ActivateFanBooster);
        }

        private void ActivateFanBooster()
        {
            foreach (var item in _spawnController.GetAllItemsList())
            {
                item.ApplyForceToRandomize();
            }

            _fanVFX.Play();
        }
        
        private void ActivateMagnetBooster()
        {
            Debug.Log("Magnet Booster Activated!");
            _magnetBooster.EnableMagnetBooster();
        }
    }
}