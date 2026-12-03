using UnityEngine;
using TMPro;

public class UpdateInventory : MonoBehaviour
{
    public Inventory inventory;
    private TextMeshProUGUI inventoryCountText;

    private void Awake()
    {
        inventoryCountText = GetComponent<TextMeshProUGUI>();
    }

    private void OnEnable()
    {
        inventory.ID.events.OnUpdateInventoryHUD += SetInventoryText;
    }

    private void SetInventoryText(int count, int max)
    {
        inventoryCountText.text = "Inventory: " + count.ToString() + "/" + max.ToString();
    }
}
