using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(ItemGrid))]

public class GridInteract : InventoryManager, IPointerEnterHandler, IPointerExitHandler
{
    ItemGrid itemGrid;

    private void Awake()
    {
        itemGrid = GetComponent<ItemGrid>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        inventory.id.iEvents.OnSetActiveGrid(itemGrid);
        Debug.Log("on grid");
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        inventory.id.iEvents.OnSetActiveGrid(null);
        Debug.Log("off grid");
    }


}
