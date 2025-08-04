using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UI_CraftSlot : UI_ItemSlot
{

    protected override void Start()
    {
        base.Start();
    }

    public void SetupCraftSlot(ItemDate_Equipment _date)
    {
        if (_date == null)
            return;
        item.date = _date;

        itemImage.sprite = _date.icon;
        itemText.text = _date.itemName;
        if (itemText.text.Length > 12)
            itemText.fontSize *= .8f;
        else
            itemText.fontSize = 24;
        
    }
    public override void OnPointerDown(PointerEventData eventData)
    {
        ui.craftWindow.SetupCraftWindow(item.date as ItemDate_Equipment);
    }
}
