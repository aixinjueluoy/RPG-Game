using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class InventoryItem//±³°üÎïÆ·
{
    public ItemDate date;
    public int stackSize;

    public InventoryItem(ItemDate _newItemdate)
    {
        date = _newItemdate;
        AddStack();
    }

    public void AddStack()=>stackSize++;
    public void RemoveStack()=>stackSize--;
}
