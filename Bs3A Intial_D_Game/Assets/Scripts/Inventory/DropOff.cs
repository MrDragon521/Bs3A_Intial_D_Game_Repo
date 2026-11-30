using UnityEngine;

public class DropOff : MonoBehaviour
{
    bool collected = false;
    private void OnTriggerEnter(Collider collider)
    {
        Player player = collider.transform.GetComponent<Player>();
        if (player == null) { return; }

        for (int x = 0; x < 5; x++)
        {
            for (int y = 0; y < 5; y++)
            {
                if (Player.itemSlots[x,y] != null)
                { Player.itemSlots[x, y] = null; collected = true; }
            }
        }
        Debug.Log("collected = " + collected);
        Destroy(gameObject);
    }
}
