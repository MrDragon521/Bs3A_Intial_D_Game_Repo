using System;
using UnityEngine;

public struct InventoryEvents
{
    public Action<Vector2Int> OnPickUpEvent;
    public Action<Vector2Int> OnPlaceEvent;
    public Action<ItemGrid> OnSetActiveGrid;

    public Action OnUpdateInventoryCount;
    public Action<int,int> OnUpdateInventoryHUD;
}
