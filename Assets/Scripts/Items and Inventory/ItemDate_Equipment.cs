using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EquipmentType
{
    Weapon,//武器
    Armor,//护甲
    Amulet,//护符
    Flask//药瓶
}
[CreateAssetMenu(fileName = "New item Date", menuName = "Date/Equipment")]
public class ItemDate_Equipment : ItemDate
{
    public EquipmentType equipmentType;
    [Header("Unique effect")]
    public ItemEffect[] itemEffects;
    [SerializeField] public float Cooldown;

    private int descriptionLength;

    [Header("Major stats")]//如果做剑附魔的效果（同一把武器加伤害buff之类的）把int改为Stats类型即可
    public int strength;//1力量=>增加1点基础伤害和1点暴击伤害倍率
    public int agility;//1敏捷=>增加1点闪避和暴击几率
    public int intelligence;//1智力=>增加1点法伤和3点法抗
    public int vitality;//1活力=>增加3或5点健康值

    [Header("Offensive stats")]
    public int damage;
    public int critChange;//暴击率
    public int critPower;//爆伤倍率=>默认为150%

    [Header("Defensive stats")]
    public int maxHealth;
    public int armor;//护甲
    public int evasion;//闪避
    public int magicResistance;//法抗

    [Header("Magic Stats")]
    public int fireDamage;//火伤
    public int iceDamage;//冰伤
    public int lightningDamage;//雷系伤害

    [Header("Craft requirements")]
    public List<InventoryItem> craftingMaterial;

    public void Effects(Transform _targetPosition)
    {
        if(itemEffects==null)
        {
            Debug.Log("have no effects");
            return;
        }
        foreach(var item in itemEffects)
        {
            item.ExecutedEffect(_targetPosition);
        }
    }
    public void AddModifiers()
    {
        PlayerStats playerStats=PlayerManager.instance.player.GetComponent<PlayerStats>();
        playerStats.strength.AddModifier(strength);
        playerStats.agility.AddModifier(agility);
        playerStats.intelligence.AddModifier(intelligence);
        playerStats.vitality.AddModifier(vitality);

        playerStats.damage.AddModifier(damage);
        playerStats.critChange.AddModifier(critChange);
        playerStats.critPower.AddModifier(critPower);

        playerStats.maxHealth.AddModifier(maxHealth);
        playerStats.armor.AddModifier(armor);
        playerStats.evasion.AddModifier(evasion);
        playerStats.magicResistance.AddModifier(magicResistance);

        playerStats.fireDamage.AddModifier(fireDamage);
        playerStats.iceDamage.AddModifier(iceDamage);
        playerStats.lightningDamage.AddModifier(lightningDamage);
    }
    public void RemoveModifiers()
    {
        PlayerStats playerStats = PlayerManager.instance.player.GetComponent<PlayerStats>();
        playerStats.strength.RemoveModifier(strength);
        playerStats.agility.RemoveModifier(agility);
        playerStats.intelligence.RemoveModifier(intelligence);
        playerStats.vitality.RemoveModifier(vitality);

        playerStats.damage.RemoveModifier(damage);
        playerStats.critChange.RemoveModifier(critChange);
        playerStats.critPower.RemoveModifier(critPower);

        playerStats.maxHealth.RemoveModifier(maxHealth);
        playerStats.armor.RemoveModifier(armor);
        playerStats.evasion.RemoveModifier(evasion);
        playerStats.magicResistance.RemoveModifier(magicResistance);

        playerStats.fireDamage.RemoveModifier(fireDamage);
        playerStats.iceDamage.RemoveModifier(iceDamage);
        playerStats.lightningDamage.RemoveModifier(lightningDamage);
    }

    public override string GetDescription()
    {
        sb.Length = 0;
        descriptionLength = 0;
        AddItemDescription(strength, "Strength");
        AddItemDescription(agility, "Agility");
        AddItemDescription(intelligence, "Intelligence");
        AddItemDescription(vitality, "Vitality");

        AddItemDescription(damage, "damage");
        AddItemDescription(critChange, "CritChance");
        AddItemDescription(critPower, "CritPower");

        AddItemDescription(maxHealth, "MaxHealth");
        AddItemDescription(armor, "Armor");
        AddItemDescription(evasion, "Evasion");
        AddItemDescription(magicResistance, "Magic Resist");

        AddItemDescription(fireDamage, "FireDamage");
        AddItemDescription(iceDamage, "IceDamage");
        AddItemDescription(lightningDamage, "lightDamage");


        for(int i=0;i<itemEffects.Length;i++)
        {
            if (itemEffects[i].effectDescription.Length>0)
            {
                sb.AppendLine();
                sb.Append("Unique: "+itemEffects[i].effectDescription);
                descriptionLength++;
            }
        }

        if(descriptionLength<5)
        {
            for(int i=0;i<5-descriptionLength;i++)
            {
                sb.AppendLine();
                sb.Append("");
            }
        }

        return sb.ToString();
    }

    private void AddItemDescription(int _value,string _name)
    {
        if(_value!=0)
        {
            if (_name.Length > 0)
                sb.AppendLine();
            if (_value > 0)
                sb.Append("+ " + _value + " " + _name );
            descriptionLength++;
        }
    }
}
