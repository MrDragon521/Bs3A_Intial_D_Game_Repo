using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public Inventory inventory;

    protected virtual void Awake()
    {
        inventory = transform.GetComponent<Inventory>();
    }


}
