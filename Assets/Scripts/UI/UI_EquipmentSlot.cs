using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UI_EquipmentSlot : UI_ItemSlot
{
    public EquipmentType equipmentType;
    private void OnValidate()
    {
        gameObject.name="Equipment Slot - "+equipmentType.ToString();
    }
    public override void OnPointerDown(PointerEventData eventData)
    {
        if (item == null||item.date==null)
            return;
        Inventory.instance.UnEquipItem(item.date as ItemDate_Equipment);
        Inventory.instance.AddItem(item.date);
        CleanUp();
        ui.uiItemToolTip.HideToolTip();
    }
}
