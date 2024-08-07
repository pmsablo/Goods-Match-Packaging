
using System.Collections.Generic;
using Packing.Utils;
using UnityEngine;

namespace Save_System
{
    public sealed class SaveData
    {
        //===================================================
        // PRIVATE FIELDS
        //===================================================
        public int currentLevel;
        public int currentProgressionLevel;
        public int level;
        public List<ItemType> currentRoomData=new();
        public List<ItemType> collectedData=new();
        private static SaveData _instance = null;
        public bool firstTime;
        public bool isMagnet;
        public bool isMagnetAvailable;
        public bool isTime;
        public bool isTimeBoosterAvailable;
        public int haptic;
        public int sfx;
        public int music;
        public bool firstTimeFreeze;
        public int freezeBooster;

        public int totalMagnetBoosters;
        public int totalTimeBoosters;
       // public bool get;
        //===================================================
        // PROPERTIES
        //===================================================
        public static SaveData Instance
        {
            get
            {
                if(_instance is null)
                {
                    _instance = new SaveData();
                    SaveSystem.LoadProgress();
                }//if end
                return _instance;
            }//get end
        }//Property end
        

       
       
        //public float SpeedFactor;
        [HideInInspector]
        public string HashOfSaveData = null;
        public SaveData(){}

       

        private SaveData(SaveData data)
        {
            currentLevel = data.currentLevel;
            currentProgressionLevel = data.currentProgressionLevel;
            currentRoomData = data.currentRoomData;
            collectedData = data.collectedData;
            music = data.music;
            sfx = data.sfx;
            haptic = data.haptic;
           firstTime = data.firstTime;
           isMagnetAvailable = data.isMagnetAvailable;
           isTimeBoosterAvailable = data.isTimeBoosterAvailable;
           level = data.level;
           freezeBooster = data.freezeBooster;
           firstTimeFreeze = data.firstTimeFreeze;
           totalMagnetBoosters = data.totalMagnetBoosters;
           totalTimeBoosters = data.totalTimeBoosters;
        }//CopyConstructor() end

        public SaveData CreateSaveObject() => new SaveData(_instance);

        public void Reset() => _instance = new SaveData();

    }
}//class end