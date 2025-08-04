using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UI_CraftList : MonoBehaviour,IPointerDownHandler
{
    [SerializeField] private Transform craftSlotsParent;
    [SerializeField] private GameObject craftSlotPrefab;
    [SerializeField] private List<ItemDate_Equipment> craftEquipments;

    void Start()
    {
        transform.parent.GetChild(0).GetComponent<UI_CraftList>().SetupCraftList();
        SetupDefaultCraftWindow();
    }


    private void SetupCraftList()
    {
        for (int i=0;i<craftSlotsParent.childCount;i++)//´úÂëÂß¼­ÉÏµÄ
        {
            Destroy(craftSlotsParent.GetChild(i).gameObject);
        }

        for(int i=0;i<craftEquipments.Count;i++)
        {
            GameObject newslot = Instantiate(craftSlotPrefab, craftSlotsParent);
            newslot.GetComponent<UI_CraftSlot>().SetupCraftSlot(craftEquipments[i]);
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        SetupCraftList();
    }
    private void SetupDefaultCraftWindow()
    {
        if (craftEquipments[0]!=null)
            GetComponentInParent<UI>().craftWindow.SetupCraftWindow(craftEquipments[0]);
    }
}
