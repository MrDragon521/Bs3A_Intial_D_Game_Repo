using UnityEngine;

public class BasicInventory : MonoBehaviour
{
    private Item[] itemSlots;

    private void Awake()
    {
        Initialize(5);
    }

    private void Initialize(int size)
    {
        itemSlots = new Item[size];
    }
}
