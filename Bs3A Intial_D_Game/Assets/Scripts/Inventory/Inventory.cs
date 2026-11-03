using UnityEngine;

public class Inventory : MonoBehaviour
{
    public int columns = 1;
    public Vector2 cellSize;
    public Vector2 spacing;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void LateUpdate()
    {
        ArrangeChildren();
    }

    private void ArrangeChildren()
    {
        int count = transform.childCount;

        for (int i = 0; i < count; i++)
        {
            Transform child = transform.GetChild(i);
            if (child.gameObject.activeSelf)
            {
                int row = i / columns;
                int col = i % columns;

                Vector3 newPosition = new(col * (cellSize.x + spacing.x), -row * (cellSize.y + spacing.y), 0f);
                child.localPosition = newPosition;
            }
        }
    }
}
