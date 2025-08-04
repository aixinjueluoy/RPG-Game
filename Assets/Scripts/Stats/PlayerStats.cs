
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : CharacterStats
{
    private Player player;
    protected override void Start()
    {
        base.Start();
        player = GetComponent<Player>();
    }
    public override void Dodamage(CharacterStats _targetStats)
    {
        base.Dodamage(_targetStats);
    }
    public override void TakeDamage(int _damage)
    {
        base.TakeDamage(_damage);
    }
    protected override void DecreaseHealth(int _damage)
    {
        base.DecreaseHealth(_damage);
        if(_damage>GetMaxHealthValue()*.3f)
        {
            player.fx.ScreenShake(player.fx.takehighDamageShake);
            int randomStruggle = Random.Range(34, 36);
            AudioManager.instance.PlaySFX(randomStruggle);
        }
        else
        {
            int randomSign = Random.Range(32, 34);
            AudioManager.instance.PlaySFX(randomSign);
        }

        ItemDate_Equipment currentAromr=Inventory.instance.GetEquipment(EquipmentType.Armor);
        if (currentAromr != null)
            currentAromr.Effects(player.transform);
    }
    public override void Die()
    {
        base.Die();
        GameManager.instance.lostCurrencyAmount = PlayerManager.instance.GetCurrency();
        PlayerManager.instance.currency = 0;

        player.Die();
    }
    protected override void OnEvasion()
    {
        base.OnEvasion();
        player.skill.dodge.CreatMirageOnDodge();
    }
    public void CloneDoDamage(CharacterStats _targetStats,float _attackMultiliper)
    {
        if (TargetCanAvoidAttack(_targetStats))//ÉÁ±Ü¼ì²â
            return;

        int totaldamage = damage.Getvalue() + strength.Getvalue();
        if (player.skill.clone.canAttack)
            totaldamage = Mathf.RoundToInt(totaldamage * (1+_attackMultiliper));

        if (CanCrit())//±©»÷¼ì²â
        {
            totaldamage = CalculateCritDamage(totaldamage);//±¬ÉË¼ÆËã
        }

        totaldamage = CheckTargetArmor(_targetStats, totaldamage);//¼ì²éÄ¿±ê»¤¼×
        _targetStats.TakeDamage(totaldamage);
        //DoMagicDamage(_targetStats);
    }

}
