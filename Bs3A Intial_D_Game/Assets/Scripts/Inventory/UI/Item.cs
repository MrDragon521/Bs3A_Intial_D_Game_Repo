using UnityEngine;
using UnityEngine.UI;

public class Item : InventoryManager
{
    public ItemData itemData;

    public Vector2Int onGridPos;

    public void Set(ItemData newData)
    {
        this.itemData = newData;

        GetComponent<Image>().sprite = itemData.itemIcon;

        Vector2 size = new Vector2 (itemData.tileSize.x * inventory.id.tileWidth, itemData.tileSize.y * inventory.id.tileHeight);
        GetComponent<RectTransform>().sizeDelta = size;
    }
}
