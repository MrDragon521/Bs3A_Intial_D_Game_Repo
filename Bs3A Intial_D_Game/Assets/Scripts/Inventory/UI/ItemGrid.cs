using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class ItemGrid : InventoryManager
{
    private Vector2 posOnGrid = new Vector2();
    private Vector2Int tileGridPos = new Vector2Int();

    private Item tempOverlapItem;

    RectTransform rectTransform;

    protected override void Awake()
    {
        base.Awake();

        rectTransform = GetComponent<RectTransform>();
    }

    private void OnEnable()
    {
        Debug.Log(inventory);
        InitializeGrid(inventory.id.gridWidth, inventory.id.gridHeight);
    }

    private void Start()
    {
        InitializeItems();
    }

    private void InitializeGrid(int width, int height)
    {
        Player.itemSlots = new Item[width, height];
        Vector2 size = new Vector2(width * inventory.id.tileWidth, height * inventory.id.tileHeight);
        rectTransform.sizeDelta = size;
    }

    public Vector2Int GetTileGridPos(Vector2 mousePos)
    {
        posOnGrid.x = mousePos.x - rectTransform.position.x;
        posOnGrid.y = rectTransform.position.y - mousePos.y;

        tileGridPos.x = (int)(posOnGrid.x / inventory.id.tileWidth);
        tileGridPos.y = (int)(posOnGrid.y / inventory.id.tileHeight);

        return tileGridPos;
    }

    public Item PickUpItem(int x, int y)
    {
        Item selected = Player.itemSlots[x, y];

        if (selected == null) { return null; }

        SetTileItem(null, selected.itemData.tileSize, selected.onGridPos);
        return selected;
    }

    public bool PlaceItem(Item pItem, int x, int y, ref Item overlapItem)
    {
        if (BorderCheck(new Vector2Int(x,y), pItem.itemData.tileSize) == false)
        { 
            return false; 
        }

        if (OverlapCheck(new Vector2Int(x,y), pItem.itemData.tileSize, ref overlapItem) == false)
        {
            overlapItem = null;
            return false;
        }

        if (overlapItem != null)
        {
            SetTileItem(null, pItem.itemData.tileSize, pItem.onGridPos);
        }

        RectTransform rTransform = pItem.GetComponent<RectTransform>();
        rTransform.SetParent(this.rectTransform);

        Player.itemSlots[x, y] = pItem;

        SetTileItem(pItem, pItem.itemData.tileSize, new Vector2Int(x,y));

        pItem.onGridPos = new Vector2Int(x, y);

        Vector2 position = new Vector2();

        position.x = x * inventory.id.tileWidth;
        position.y = -(y * inventory.id.tileHeight);

        rTransform.localPosition = position;

        return true;
    }

    private bool OverlapCheck(Vector2Int pos, Vector2Int tileSize, ref Item overlapItem)
    {
        for (int x = 0; x < tileSize.x; x++)
        {
            for (int y = 0; y < tileSize.y; y++)
            {
                if (Player.itemSlots[pos.x + x, pos.y + y] != null)
                {
                    if (overlapItem == null)
                    {
                        overlapItem = Player.itemSlots[pos.x + x, pos.y + y];
                    }
                        
                    else if (overlapItem != Player.itemSlots[pos.x + x, pos.y + y])
                        {
                            return false;
                        }
                    }
                }
        }
        return true;
    }

    private void SetTileItem(Item item, Vector2Int tileSize, Vector2Int gridTile)
    {
        for (int x = 0; x < tileSize.x; x++)
        {
            for (int y = 0; y < tileSize.y; y++)
            {
                Player.itemSlots[gridTile.x + x, gridTile.y + y] = item;
            }
        }
    }

    private bool PositionCheck(Vector2Int pos)
    {
        if (pos.x < 0 || pos.y < 0) { return false; }

        if (pos.x >= inventory.id.gridWidth || pos.y >= inventory.id.gridHeight) { return false; }

        return true;
    }

    private bool BorderCheck(Vector2Int pos, Vector2Int size)
    {
        if (PositionCheck(pos) == false) { return false; }

        pos.x += size.x -1;
        pos.y += size.y -1;

        if (PositionCheck(pos) == false) { return false; }

        return true;
    }

    private void InitializeItems()
    {
        for (int i = 0; i < inventory.id.startItems.Count; i++)
        {
            Item cur = SpawnItem(inventory.id.prefab);
            cur.Set(inventory.id.startItems[i], inventory);
            PlaceItem(cur, i, 0, ref tempOverlapItem);
        }
    }

    private Item SpawnItem(GameObject prefab)
    {
        return Instantiate(prefab).GetComponent<Item>();
    }
}
