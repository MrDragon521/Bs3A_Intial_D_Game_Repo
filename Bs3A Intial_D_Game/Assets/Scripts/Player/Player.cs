using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{ 
    public PlayerID ID;
    public static Item[,] itemSlots;
    public float currentSpeed;


    private void Start()
    {
        for (int x = 0; x < 5; x++)
        {
            for (int y = 0; y < 5; y++)
            {
                Debug.Log("slot = " + itemSlots[x,y]);
            }
        }
    }
}