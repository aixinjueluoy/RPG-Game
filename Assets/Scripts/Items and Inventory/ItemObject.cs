using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class ItemObject : MonoBehaviour//∆’Õ®ŒÔ∆∑
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private ItemDate itemDate;
    private void Start()
    {
        SetupItem(itemDate, Vector2.zero);
    }
    private void SetupItemVisial()
    {
        if (itemDate == null)
            return;
        GetComponent<SpriteRenderer>().sprite = itemDate.icon;
        gameObject.name = "game object - " + itemDate.itemName;
    }

    public void SetupItem(ItemDate _itemDate,Vector2 _velocity)
    {
        itemDate = _itemDate;
        rb.velocity = _velocity;

        SetupItemVisial();
    }


    public void PickupItem()
    {
        AudioManager.instance.PlaySFX(18);
        if (!Inventory.instance.CanAddItem() && itemDate.itemType == ItemType.Equipment)
        {
            rb.velocity =new Vector2(0,7);
            return;
        }
        Inventory.instance.AddItem(itemDate);
        Destroy(gameObject);
    }
}
