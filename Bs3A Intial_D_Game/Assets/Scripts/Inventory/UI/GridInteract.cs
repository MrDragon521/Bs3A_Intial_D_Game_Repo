using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(ItemGrid))]

public class GridInteract : InventoryManager, IPointerEnterHandler, IPointerExitHandler
{
    private ItemGrid itemGrid;

    protected override void Awake()
    {
        base.Awake();

        itemGrid = transform.GetComponent<ItemGrid>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        inventory.ID.events.OnSetActiveGrid(itemGrid);
        Debug.Log("grid = "+ itemGrid);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        inventory.ID.events.OnSetActiveGrid(null);

    }


}
