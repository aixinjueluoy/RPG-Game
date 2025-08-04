using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_ItemSlot : MonoBehaviour,IPointerDownHandler,IPointerEnterHandler,IPointerExitHandler//背包物品UI，相当于背包格子
{
    [SerializeField] protected Image itemImage;
    [SerializeField] protected TextMeshProUGUI itemText;
    [SerializeField] protected InventoryItem item;

    protected UI ui;

    protected virtual void Start()
    {
        ui = GetComponentInParent<UI>();
    }
    public void UpdateSlot(InventoryItem _newItem)
    {
        item = _newItem;
        itemImage.color = Color.white;
        if(item!=null)
        {
            itemImage.sprite = item.date.icon;
            if (item.stackSize > 1)
            {
                itemText.text = item.stackSize.ToString();
            }
            else
            {
                itemText.text = "";
            }
        }
        
    }
    public virtual void OnPointerDown(PointerEventData eventData)
    {
        if (item == null)
            return;
        if (Input.GetKey(KeyCode.LeftControl))
        {
            Inventory.instance.RemoveItem(item.date);
            ui.uiItemToolTip.HideToolTip();
            return;
        }

        if (item.date.itemType==ItemType.Equipment)
        {
            Inventory.instance.EquipItem(item.date);
        }
        ui.uiItemToolTip.HideToolTip();
    }
    public void CleanUp()
    {
        item=null;
        itemImage.sprite=null;
        itemImage.color=Color.clear;
        itemText.text = "";
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (item == null)
            return;
        ui.uiItemToolTip.ShowToolTip(item.date as ItemDate_Equipment);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (item == null)
            return;
        ui.uiItemToolTip.HideToolTip();
    }
}
