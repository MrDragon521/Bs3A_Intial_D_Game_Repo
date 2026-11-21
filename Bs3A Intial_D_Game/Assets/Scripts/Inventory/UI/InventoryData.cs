using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[CreateAssetMenu(fileName = "InventoryData", menuName = "Scriptable Objects/InventoryData")]
public class InventoryData : ScriptableObject
{
    public InventoryEvents iEvents;

    public float tileWidth = 32f;
    public float tileHeight = 32f;

    public int gridWidth = 10;
    public int gridHeight = 10;

    public List<ItemData> startItems;
    public GameObject prefab;
}
