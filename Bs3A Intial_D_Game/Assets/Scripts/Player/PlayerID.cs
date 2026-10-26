using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[CreateAssetMenu(fileName = "PlayerID", menuName = "Scriptable Objects/PlayerID")]
public class PlayerID : ScriptableObject
{
    public string name;
    public SystemEvents events;
}


