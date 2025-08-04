using System.Text;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif
public enum ItemType
{
    Material,//材料
    Equipment//装备
}
[CreateAssetMenu(fileName = "New item Date", menuName = "Date/Item")]
public class ItemDate : ScriptableObject
{
    public ItemType itemType;
    public string itemName;
    public Sprite icon;
    public string itemID;

    [Range(0, 100)]
    public float dropChance;//掉落概率

    protected StringBuilder sb = new StringBuilder();

    private void OnValidate()
    {
#if UNITY_EDITOR
        string path = AssetDatabase.GetAssetPath(this);
        itemID = AssetDatabase.AssetPathToGUID(path);
#endif
    }
    public virtual string GetDescription()
    {
        return " ";
    }
}
