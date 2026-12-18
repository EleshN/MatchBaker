using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public class SaveValue
{
    public enum SaveValueType { INT, FLOAT, STRING }

    public int intValue;
    public float floatValue;
    public string stringValue;
    public object GetValue(SaveValueType valueType)
    {
        switch (valueType)
        {
            case SaveValueType.INT: return intValue;
            case SaveValueType.FLOAT: return floatValue;
            case SaveValueType.STRING: return stringValue;
            default: return null;
        }
    }
}

/// <summary>
/// Built for html5. For downloadable games, this will not work.
/// </summary>
public class SaveDataManager : MonoBehaviour
{
    [System.Serializable]
    public class Slot
    {
        [SerializeField] public SaveValue.SaveValueType type = SaveValue.SaveValueType.INT;
        public string key;       // the PlayerPrefs key
        public SaveValue value;  // the default value

        public void SaveSlot()
        {
            switch (type)
            {
                case SaveValue.SaveValueType.INT:
                    PlayerPrefs.SetInt(key, value.intValue);
                    break;
                case SaveValue.SaveValueType.FLOAT:
                    PlayerPrefs.SetFloat(key, value.floatValue);
                    break;
                case SaveValue.SaveValueType.STRING:
                    PlayerPrefs.SetString(key, value.stringValue);
                    break;
            }
            PlayerPrefs.Save();
        }

        public void SaveSlot(int newValue)
        {
            if (type != SaveValue.SaveValueType.INT)
            {
                throw new Exception("Error! Cannot save an int to save slot " + key + ", expected a value of type " + type);
            }
            value.intValue = newValue;
            SaveSlot();
        }

        public void SaveSlot(float newValue)
        {
            if (type != SaveValue.SaveValueType.FLOAT)
            {
                throw new Exception("Error! Cannot save a float to save slot " + key + ", expected a value of type " + type);
            }
            value.floatValue = newValue;
            SaveSlot();
        }

        public void SaveSlot(string newValue)
        {
            if (type != SaveValue.SaveValueType.STRING)
            {
                throw new Exception("Error! Cannot save a string to save slot " + key + ", expected a value of type " + type);
            }
            value.stringValue = newValue;
            SaveSlot();
        }
    }

    [SerializeField] public bool ResetOnStart = false;

    [SerializeField] List<Slot> SaveData;

    [HideInInspector]
    public SaveDataManager instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }

        DontDestroyOnLoad(gameObject);

        if (ResetOnStart)
        {
            ResetSaveData();
        }
        else
        {
            //Either load or create save data
            foreach (var slot in SaveData)
            {
                if (!PlayerPrefs.HasKey(slot.key))
                {
                    slot.SaveSlot();
                }
                else
                {
                    switch (slot.type)
                    {
                        case SaveValue.SaveValueType.INT:
                            slot.value.intValue = PlayerPrefs.GetInt(slot.key);
                            break;
                        case SaveValue.SaveValueType.FLOAT:
                            slot.value.floatValue = PlayerPrefs.GetFloat(slot.key);
                            break;
                        case SaveValue.SaveValueType.STRING:
                            slot.value.stringValue = PlayerPrefs.GetString(slot.key);
                            break;
                    }
                }
            }
        }
    }

    public void UpdateSaveValue(string key, int value)
    {
        foreach (var slot in SaveData)
        {
            if (slot.key == key)
            {
                slot.SaveSlot(value);
                return;
            }
        }
        throw new Exception("Savesystem Error: Cannot find save slot with name " + key);
    }

    public void UpdateSaveValue(string key, float value)
    {
        foreach (var slot in SaveData)
        {
            if (slot.key == key)
            {
                slot.SaveSlot(value);
                return;
            }
        }
        throw new Exception("Savesystem Error: Cannot find save slot with name " + key);
    }

    public void UpdateSaveValue(string key, string value)
    {
        foreach (var slot in SaveData)
        {
            if (slot.key == key)
            {
                slot.SaveSlot(value);
                return;
            }
        }
        throw new Exception("Savesystem Error: Cannot find save slot with name " + key);
    }

    public SaveValue GetSaveValue(string key)
    {
        foreach (var slot in SaveData)
        {
            if (slot.key == key)
            {
                return slot.value;
            }
        }
        throw new Exception("Savesystem Error: Cannot find save slot with name " + key + " to fetch.");
    }

    public void SampleSave()
    {
        this.UpdateSaveValue("Score", GetSaveValue("Score").intValue + 1);
    }

    public void ClearSaveData()
    {
        PlayerPrefs.DeleteAll();
    }

    /// <summary>
    /// CAUTION: Only works if called BEFORE The setup in Awake!
    /// </summary>
    public void ResetSaveData()
    {
        ClearSaveData();
        foreach (var slot in SaveData)
        {
            slot.SaveSlot();
        }
    }
}
