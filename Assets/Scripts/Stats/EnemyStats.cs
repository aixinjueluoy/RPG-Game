using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

public class EnemyStats : CharacterStats
{
    private Enemy enemy;

    [Header("Level details")]
    [SerializeField] private int level = 1;
    [SerializeField] private Stats soulAmountOfDrop;

    [Range(0f, 1f)]
    [SerializeField] private float percentageModifier = .2f;
    protected override void Start()
    {
        soulAmountOfDrop.Getvalue();
        ApplyLevelModifier();
        base.Start();
        enemy = GetComponent<Enemy>();

    }
    private void ApplyLevelModifier()//应用属性等级增加
    {
        Modify(strength);
        Modify(agility);
        Modify(intelligence);
        Modify(vitality);

        Modify(damage);
        Modify(critChange);
        Modify(critPower);
        
        Modify(maxHealth);
        Modify(armor);
        Modify(evasion);
        Modify(magicResistance);

        Modify(fireDamage);
        Modify(iceDamage);
        Modify(lightningDamage);
        Modify(soulAmountOfDrop);
    }
    private void Modify(Stats _stats)
    {
        for(int i=1;i<level;i++)
        {
            float modifier = _stats.Getvalue() * percentageModifier;
            _stats.AddModifier(Mathf.RoundToInt(modifier));
        }
    }

    public override void Dodamage(CharacterStats _targetStats)
    {
        base.Dodamage(_targetStats);
    }
    public override void TakeDamage(int _damage)
    {
        base.TakeDamage(_damage);
    }
    public override void Die()
    {
        base.Die();
        PlayerManager.instance.currency += soulAmountOfDrop.Getvalue();
        enemy.Die();

        Destroy(gameObject, 3f);
    }
}
