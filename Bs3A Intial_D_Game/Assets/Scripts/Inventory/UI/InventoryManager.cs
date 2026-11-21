using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    protected Inventory inventory;

    protected virtual void Awake()
    {
        inventory = transform.root.GetComponent<Inventory>();
    }


}
