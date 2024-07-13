using UnityEngine;

namespace Packing.LevelGeneration
{
    public class LevelPrefsHandler
    {
        public int GetCurrentLevelNumber()
        {
            var soundStatus = PlayerPrefs.GetInt(Constants.LevelNumberConstant.LevelNumber, 0);
            return soundStatus;
        }

        public void SetCurrentLevelNumber(int status)
        {
            PlayerPrefs.SetInt(Constants.LevelNumberConstant.LevelNumber, status);
        }
    }
}

