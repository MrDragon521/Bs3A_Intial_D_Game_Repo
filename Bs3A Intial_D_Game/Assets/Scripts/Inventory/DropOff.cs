using UnityEngine;

public class DropOff : MonoBehaviour
{
    bool collected = false;
    private void OnTriggerEnter(Collider collider)
    {
        Inventory inv = collider.transform.GetComponent<Inventory>();
        if (inv == null) { return; }

        for (int x = 0; x < inv.ID.gridWidth; x++)
        {
            for (int y = 0; y < inv.ID.gridHeight; y++)
            {
                if (inv.itemSlots[x,y] != null)
                { inv.itemSlots[x, y] = null; collected = true; }
            }
        }
        inv.ID.events.OnUpdateInventoryCount?.Invoke();
        Destroy(gameObject);
    }
}
