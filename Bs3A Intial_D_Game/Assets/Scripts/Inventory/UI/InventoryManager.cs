using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    //[HideInInspector] 
    public Inventory inventory;

    protected virtual void Awake()
    {
        if (inventory != null) { return; }
        inventory = GetComponent<Inventory>();
    }


}
