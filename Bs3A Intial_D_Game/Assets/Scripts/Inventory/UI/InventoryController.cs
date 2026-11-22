using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;


public class InventoryController : MonoBehaviour
{
    //[HideInInspector]
    public ItemGrid selectedItemGrid;

    public Inventory inventory;

    private Vector2 cursorPos;
    private RectTransform tileTransform;

    private Item selectedItem;
    private Item overlapItem;

    private void Awake()
    {

    }

    private void OnEnable()
    {
        inventory.id.iEvents.OnSetActiveGrid += SetGrid;
    }

    private void Update()
    {
        if (selectedItemGrid == null) { return; }

        if (tileTransform != null)
        {
            tileTransform.position = cursorPos;
        }
    }

    private void OnCursorPos(InputValue value)
    {
        cursorPos = value.Get<Vector2>();
    }

    private void OnSelect(InputValue value)
    {

        if (selectedItemGrid == null) { return; }

        Vector2Int cGridPos = selectedItemGrid.GetTileGridPos(cursorPos);


        if (selectedItem == null)
        {
            PickUp(cGridPos);
        }

        else if (selectedItem != null)
        {
            Place(cGridPos);
        }
        TileDrag();

    }

    private void PickUp(Vector2Int pos)
    {
        selectedItem = selectedItemGrid.PickUpItem(pos.x, pos.y);
    }

    private void TileDrag()
    {
        if (selectedItem != null)
        {
            tileTransform = selectedItem.GetComponent<RectTransform>();
            return;
        }
        tileTransform = null;
    }

    private void Place(Vector2Int pos)
    {
        bool complete = selectedItemGrid.PlaceItem(selectedItem, pos.x, pos.y, ref overlapItem);

        if (complete)
        {
            selectedItem = null;

            if (overlapItem != null)
            {
                selectedItem = overlapItem;
                overlapItem = null;
                tileTransform = selectedItem.GetComponent<RectTransform>();
            }
        }
    }

    private void SetGrid(ItemGrid grid)
    {
        selectedItemGrid = grid;
    }
}
