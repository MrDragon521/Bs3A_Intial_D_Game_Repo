using UnityEngine;
using UnityEngine.EventSystems;

public class Inventory : MonoBehaviour
{
    public Player owner;

    public InventoryData id;

    public Item selectedItem;
    public Item overlapItem;

    private ItemGrid grid;

    private void Awake()
    {
        if (grid == null) { grid = GetComponent<ItemGrid>(); }
    }
}
