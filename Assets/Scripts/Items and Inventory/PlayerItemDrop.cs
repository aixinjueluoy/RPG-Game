using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerItemDrop : ItemDrop
{
    [Header("Player's Drop")]
    [SerializeField] private float chanceToLoseEquipments;
    [SerializeField] private float chanceToLoseMaterials;

    public override void GenerateDropItem()
    {
        Inventory inventory =Inventory.instance;

        List<InventoryItem> equipmentsToUnequip=new List<InventoryItem>();
        List<InventoryItem> materialsToLose=new List<InventoryItem>();
        foreach(InventoryItem item in inventory.GetCurrentEquipments())//掉落装备
        {
            if(Random.Range(1,101)<chanceToLoseEquipments)
            {
                DropItem(item.date);
                equipmentsToUnequip.Add(item);
            }
        }
        for(int i=0;i<equipmentsToUnequip.Count;i++)
        {
            inventory.UnEquipItem(equipmentsToUnequip[i].date as ItemDate_Equipment);
        }

        foreach(InventoryItem item in inventory.GetMaterialsInStash())//掉落材料
        {
            if(Random.Range(1,101)<chanceToLoseMaterials)
            {
                DropItem(item.date);
                materialsToLose.Add(item);
            }
        }
        for (int i=0; i<materialsToLose.Count;i++)
        {
            inventory.RemoveItem(materialsToLose[i].date);
            //for(int j=0;j<materialsToLose[i].stackSize;j++)//对材料数量（即同种材料的每一个材料）在做一次随机掉落
            //{
            //    if (Random.Range(1, 101) < chanceToLoseMaterials)
            //        inventory.RemoveItem(materialsToLose[i].date);
            //}
        }

        //对玩家的inventory更新
        //将inventory的字典将掉落的物品进行删除
        //然后调用更新函数inventory.UpdateSlotUI();
    }
}
