using UnityEngine;
using UnityEngine.UI;

public class Item : MonoBehaviour
{
    public ItemData itemData;

    [HideInInspector] public Vector2Int onGridPos;

    private Inventory inventory;

    public void Set(ItemData newData, Inventory inventory)
    {
        this.itemData = newData;

        GetComponent<Image>().sprite = itemData.itemIcon;

        Vector2 size = new Vector2 (itemData.tileSize.x * inventory.ID.tileWidth, itemData.tileSize.y * inventory.ID.tileHeight);
        GetComponent<RectTransform>().sizeDelta = size;
    }
}
