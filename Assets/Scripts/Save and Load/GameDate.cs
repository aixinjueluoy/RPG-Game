using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GameDate
{
    public int currency;
    public SerializableDictionary<string, int> inventory;
    public SerializableDictionary<string, bool> skillTree;
    public SerializableDictionary<string, bool> checkPoints;
    public string closestCheckpointID;
    public List<string> equipmentID;

    public float lostCurrencyAmount;
    public float lostCurrencyX;
    public float lostCurrencyY;

    public SerializableDictionary<string, float> volumeSettings;
    public GameDate()
    {
        this.lostCurrencyAmount = 0;
        this.lostCurrencyX = 0;
        this.lostCurrencyY = 0;

        this.currency = 0;
        inventory = new SerializableDictionary<string, int>();
        skillTree = new SerializableDictionary<string, bool>();
        equipmentID = new List<string>();
        checkPoints = new SerializableDictionary<string, bool>();
        closestCheckpointID = string.Empty;

        volumeSettings = new SerializableDictionary<string, float>();
    }
}
