using UnityEngine;
using UnityEngine.EventSystems;

public class Inventory : MonoBehaviour
{
    public InventoryData id;

    public Item selectedItem;
    public Item overlapItem;

    private Item[,] itemSlots;

    private ItemGrid grid;

    private void Awake()
    {
        if (grid == null) { grid = GetComponent<ItemGrid>(); }
    }
}
