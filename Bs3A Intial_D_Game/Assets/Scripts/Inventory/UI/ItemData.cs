using UnityEngine;

[CreateAssetMenu(fileName = "ItemData", menuName = "Scriptable Objects/ItemData")]
public class ItemData : ScriptableObject
{
    public Vector2Int tileSize = new Vector2Int(1,1);

    public Sprite itemIcon;
}
