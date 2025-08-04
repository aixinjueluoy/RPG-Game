using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemDrop : MonoBehaviour
{
    [SerializeField] private GameObject dropPrefab;
    //[SerializeField] private ItemDate item;

    [SerializeField] private ItemDate[] possibleDropItems;//可能掉落的物品
    private List<ItemDate> dropItems = new List<ItemDate>();//筛选后能掉落的物品
    [SerializeField]private int amountOfDropItems;//能掉落物品的数量


    public virtual void GenerateDropItem()
    {
        if (possibleDropItems == null||amountOfDropItems==0)
            return;
        for(int i=0;i<possibleDropItems.Length;i++)
        {
            if (Random.Range(1, 101) < possibleDropItems[i].dropChance)
                dropItems.Add(possibleDropItems[i]);
        }
        for(int i=0;i<amountOfDropItems;i++)
        {
            //if (dropItems.Count == 0)
            //    return;
            ItemDate randomItem= dropItems[Random.Range(0,dropItems.Count)];
            //dropItems.Remove(randomItem);//不重复掉落，最多掉落数量取决于dropItems.Count
            DropItem(randomItem);

        }

    }

    protected void DropItem(ItemDate _dropItem)
    {
        GameObject newDropItem = Instantiate(dropPrefab,transform.position,Quaternion.identity);
        
        Vector2 randomVelocity = new Vector2(Random.Range(-5, 5), Random.Range(12, 15));
        newDropItem.GetComponent<ItemObject>().SetupItem(_dropItem, randomVelocity);

    }
}
