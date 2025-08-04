using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Inventory : MonoBehaviour, ISaveManager//背包
{
    public static Inventory instance;
    [SerializeField] private List<ItemDate> startingItems = new List<ItemDate>();

    public List<InventoryItem> inventory;//装装备的
    public List<InventoryItem> stash;//装材料的
    public List<InventoryItem> equipment;//人物身上装备列表
    public Dictionary<ItemDate, InventoryItem> inventoryDictionary;
    public Dictionary<ItemDate, InventoryItem> stashDictionary;
    public Dictionary<ItemDate_Equipment, InventoryItem> equipmentDictionary;

    [Header("Inventory UI")]
    [SerializeField] private Transform inventorySlotParent;
    private UI_ItemSlot[] inventoryItemSlot;

    [Header("Stash UI")]
    [SerializeField] private Transform stashSlotParent;
    private UI_ItemSlot[] stashItemSlot;

    [Header("Equipment UI")]
    [SerializeField] private Transform equipmentSlotParent;
    private UI_EquipmentSlot[] equipmentSlot;

    [Header("Stats UI")]
    [SerializeField] private Transform statSlotsParent;
    private UI_StatSlot[] statSlots;

    [Header("Items Cooldown")]
    private float itemCooldown;
    private float lastTimeToUsedFlask;
    private float lastTimeToUsedArmor;

    [Header("Date base")]
    public List<ItemDate> itemDatebase;
    public List<InventoryItem> loadedItems;
    public List<ItemDate_Equipment> loadedEquipments;
    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }
    private void Start()
    {
        inventory = new List<InventoryItem>();
        inventoryDictionary = new Dictionary<ItemDate, InventoryItem>();
        inventoryItemSlot = inventorySlotParent.GetComponentsInChildren<UI_ItemSlot>();

        stash = new List<InventoryItem>();
        stashDictionary = new Dictionary<ItemDate, InventoryItem>();
        stashItemSlot = stashSlotParent.GetComponentsInChildren<UI_ItemSlot>();

        equipment = new List<InventoryItem>();
        equipmentDictionary = new Dictionary<ItemDate_Equipment, InventoryItem>();
        equipmentSlot = equipmentSlotParent.GetComponentsInChildren<UI_EquipmentSlot>();

        statSlots = statSlotsParent.GetComponentsInChildren<UI_StatSlot>();
        GetStartItems();
    }

    private void GetStartItems()
    {
        Debug.Log(loadedEquipments.Count);
        Debug.Log(loadedItems.Count);
        foreach (ItemDate_Equipment equipment in loadedEquipments)
        {
            EquipItem(equipment);
        }

        if (loadedItems.Count > 0)
        {
            foreach (var item in loadedItems)
            {
                for (int i = 0; i < item.stackSize; i++)
                {
                    AddItem(item.date);
                }
            }
            return;
        }

        for (int i = 0; i < startingItems.Count; i++)
        {
            Debug.Log("add start items");
            if (startingItems[i] != null)
                AddItem(startingItems[i]);
        }
    }

    public void EquipItem(ItemDate _item)
    {
        ItemDate_Equipment newEquipment = _item as ItemDate_Equipment;
        InventoryItem newItem = new InventoryItem(newEquipment);//需要装备的仓库里的新装备

        ItemDate_Equipment oldEquipment = null;//身上穿的同类型的装备
        foreach (KeyValuePair<ItemDate_Equipment, InventoryItem> item in equipmentDictionary)
        {
            if (item.Key.equipmentType == newEquipment.equipmentType)
                oldEquipment = item.Key;
        }
        if (oldEquipment != null)
        {
            UnEquipItem(oldEquipment);
            AddItem(oldEquipment);
        }
        RemoveItem(newEquipment);
        newEquipment.AddModifiers();
        equipment.Add(newItem);
        equipmentDictionary.Add(newEquipment, newItem);
        UpdateSlotUI();
    }

    public void UnEquipItem(ItemDate_Equipment _itemToRemove)
    {
        if (equipmentDictionary.TryGetValue(_itemToRemove, out InventoryItem value))
        {
            _itemToRemove.RemoveModifiers();
            equipment.Remove(value);
            equipmentDictionary.Remove(_itemToRemove);
        }
    }
    public void UpdateSlotUI()
    {
        for (int i = 0; i < equipmentSlot.Length; i++)//更新装备槽
        {
            foreach (KeyValuePair<ItemDate_Equipment, InventoryItem> item in equipmentDictionary)
            {
                if (equipmentSlot[i].equipmentType == item.Key.equipmentType)
                    equipmentSlot[i].UpdateSlot(item.Value);
            }
        }

        for (int i = 0; i < inventoryItemSlot.Length; i++)//先清空
        {
            inventoryItemSlot[i].CleanUp();
        }
        for (int i = 0; i < stashItemSlot.Length; i++)
        {
            stashItemSlot[i].CleanUp();
        }

        for (int i = 0; i < inventory.Count; i++)//在更新存在物品的物品槽
        {
            inventoryItemSlot[i].UpdateSlot(inventory[i]);
        }
        for (int i = 0; i < stash.Count; i++)
        {
            stashItemSlot[i].UpdateSlot(stash[i]);
        }

        UpdateStatsUI();
    }

    public void UpdateStatsUI()
    {
        for (int i = 0; i < statSlots.Length; i++)//更新角色状态面板UI
        {
            statSlots[i].UpdateStatValueUI();
        }
    }

    public void AddItem(ItemDate _item)
    {
        if (_item.itemType == ItemType.Equipment && CanAddItem())
            AddToInventory(_item);
        else if (_item.itemType == ItemType.Material)
            AddToStash(_item);
        UpdateSlotUI();
    }

    private void AddToInventory(ItemDate _item)
    {
        if (inventoryDictionary.TryGetValue(_item, out InventoryItem value))
        {
            value.AddStack();
        }
        else
        {
            InventoryItem newItem = new InventoryItem(_item);
            inventory.Add(newItem);
            inventoryDictionary.Add(_item, newItem);
        }
    }
    private void AddToStash(ItemDate _item)
    {
        if (stashDictionary.TryGetValue(_item, out InventoryItem value))
        {
            value.AddStack();
        }
        else
        {
            InventoryItem newItem = new InventoryItem(_item);
            stash.Add(newItem);
            stashDictionary.Add(_item, newItem);
        }
    }
    public bool CanAddItem()
    {
        if (inventory.Count > inventoryItemSlot.Length)
        {
            Debug.Log("no more Space");
            return false;
        }
        return true;
    }
    public void RemoveItem(ItemDate _item)
    {
        if (inventoryDictionary.TryGetValue(_item, out InventoryItem value))
        {
            if (value.stackSize <= 1)
            {
                inventory.Remove(value);
                inventoryDictionary.Remove(_item);
            }
            else
                value.RemoveStack();//数量-1
        }
        if (stashDictionary.TryGetValue(_item, out InventoryItem stashValue))
        {
            if (stashValue.stackSize <= 1)
            {
                stash.Remove(stashValue);
                stashDictionary.Remove(_item);
            }
            else
                stashValue.RemoveStack();
        }
        UpdateSlotUI();

    }

    public bool CanCraft(ItemDate_Equipment _itemToCraft, List<InventoryItem> _materialToCraft)
    {
        List<InventoryItem> materialToRemove = new List<InventoryItem>();
        for (int i = 0; i < _materialToCraft.Count; i++)
        {
            if (stashDictionary.TryGetValue(_materialToCraft[i].date, out InventoryItem stashValue))
            {
                if (stashValue.stackSize < _materialToCraft[i].stackSize)//数量满足
                {
                    Debug.Log("have no enought material");
                    return false;
                }
                else
                {
                    materialToRemove.Add(_materialToCraft[i]);
                }
            }
            else
            {
                Debug.Log("have no enought material");
                return false;
            }
        }
        for (int i = 0; i < materialToRemove.Count; i++)
        {
            for (int j = 0; j < materialToRemove[i].stackSize; j++)
            {
                RemoveItem(materialToRemove[i].date);
            }
        }
        AddItem(_itemToCraft);
        Debug.Log("You Craft " + _itemToCraft.itemName + "!");
        return true;
    }

    public List<InventoryItem> GetCurrentEquipments() => equipment;
    public List<InventoryItem> GetMaterialsInStash() => stash;

    public ItemDate_Equipment GetEquipment(EquipmentType _equipmentType)
    {
        ItemDate_Equipment equipment = null;
        foreach (KeyValuePair<ItemDate_Equipment, InventoryItem> _equipment in equipmentDictionary)
        {
            if (_equipment.Key.equipmentType == _equipmentType)
                equipment = _equipment.Key;
        }
        return equipment;
    }
    public void UsedFlask()
    {
        ItemDate_Equipment currentFlask = GetEquipment(EquipmentType.Flask);
        if (currentFlask == null)
            return;
        bool canUseFlask = Time.time > lastTimeToUsedFlask + itemCooldown;
        if (canUseFlask)
        {
            currentFlask.Effects(transform);
            lastTimeToUsedFlask = Time.time;
            itemCooldown = currentFlask.Cooldown;
        }
        else
            Debug.Log("Flask is cooldown");
    }

    public bool CanUseArmor()
    {
        ItemDate_Equipment currentArmor = GetEquipment(EquipmentType.Armor);
        if (currentArmor == null)
            return false;
        if (Time.time > lastTimeToUsedArmor + itemCooldown)
        {
            lastTimeToUsedArmor = Time.time;
            itemCooldown = currentArmor.Cooldown;
            return true;
        }
        else
            Debug.Log("Armor is Cooldown");
        return false;
    }

    public void LoadGame(GameDate _gameDate)
    {
        foreach (KeyValuePair<string, int> pair in _gameDate.inventory)
        {
            foreach (var item in itemDatebase)
            {
                if (item != null && item.itemID == pair.Key)
                {
                    InventoryItem newItem = new InventoryItem(item);
                    newItem.stackSize = pair.Value;
                    loadedItems.Add(newItem);
                }
            }
        }

        foreach (string loadedItemID in _gameDate.equipmentID)
        {
            foreach (var item in itemDatebase)
            {
                if (item != null && item.itemID == loadedItemID)
                {
                    loadedEquipments.Add(item as ItemDate_Equipment);
                }
            }
        }
    }

    public void SaveGame(ref GameDate _gameDate)
    {
        _gameDate.inventory.Clear();
        _gameDate.equipmentID.Clear();
        foreach (KeyValuePair<ItemDate, InventoryItem> pair in inventoryDictionary)
        {
            _gameDate.inventory.Add(pair.Key.itemID, pair.Value.stackSize);
        }
        foreach (KeyValuePair<ItemDate, InventoryItem> pair in stashDictionary)
        {
            _gameDate.inventory.Add(pair.Key.itemID, pair.Value.stackSize);
        }
        foreach (KeyValuePair<ItemDate_Equipment, InventoryItem> pair in equipmentDictionary)
        {
            _gameDate.equipmentID.Add(pair.Key.itemID);
        }
    }
#if UNITY_EDITOR
    [ContextMenu("Fill up item Datebase")]
    private void FillItemDatebase() => itemDatebase = new List<ItemDate>(GetItemDatebase());
    private List<ItemDate> GetItemDatebase()
    {
        List<ItemDate> itemDatebase = new List<ItemDate>();//Assets文件里所有的装备
        string[] assetNames = AssetDatabase.FindAssets("", new[] { "Assets/Date/Items" });//Assets文件里所有文件的ID

        foreach (string SOname in assetNames)
        {
            var SOpath = AssetDatabase.GUIDToAssetPath(SOname);
            var itemDate = AssetDatabase.LoadAssetAtPath<ItemDate>(SOpath);
            itemDatebase.Add(itemDate);
        }
        return itemDatebase;
    }
#endif
}