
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
        public List<ItemType> currentRoomData=new();
        public List<ItemType> collectedData=new();
        private static SaveData _instance = null;
       
//private 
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
        }//CopyConstructor() end

        public SaveData CreateSaveObject() => new SaveData(_instance);

        public void Reset() => _instance = new SaveData();

    }
}//class end