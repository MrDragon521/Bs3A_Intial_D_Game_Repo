using UnityEngine;
using UnityEngine.EventSystems;

public class Inventory : MonoBehaviour
{
    //public Player owner;

    public InventoryData ID;
    public Item[,] itemSlots;
    public ItemGrid grid;

    [HideInInspector] public Item selectedItem;
    [HideInInspector] public Item overlapItem;

    private void Awake()
    {
        if (grid != null) { return; }
        grid = GetComponent<ItemGrid>();
    }

    private void OnEnable()
    {
        ID.events.OnUpdateInventoryCount += CountInventory;
    }

    private void Start()
    {
        CountInventory();
    }

    private void CountInventory()
    {
        int count = 0;
        int overCount = 0;
        for (int x = 0; x < ID.gridHeight; x++)
        {
            for (int y = 0; y < ID.gridHeight; y++)
            {
                if (itemSlots[x, y] != null)
                {
                    Debug.Log(itemSlots[x, y]);
                    count++;
                    // this is flawed foreseen bug could be if box is bigger in both directions so far dont need to worry
                    if (itemSlots[x, y].itemData.tileSize.x > 1 || itemSlots[x, y].itemData.tileSize.y > 1)
                    {
                        overCount++;
                    }
                }
            }
        }

        // could also be flawed idk how though
        overCount /= 2;
        count -= overCount;
        ID.events.OnUpdateInventoryHUD.Invoke(count, ID.startItems.Count);
    }
}
