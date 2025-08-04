using System.Collections;
using UnityEngine;


public enum StatType
{
    strength,
    agility,
    intelligence,
    vitality,

    damage,
    critChange,
    critPower,

    fireDamage,
    iceDamage,
    lightningDamage,

    maxHealth,
    armor,
    evasion,
    magicResistance
}
public class CharacterStats : MonoBehaviour
{
    [Header("Major stats")]
    public Stats strength;//1力量=>增加1点基础伤害和1点暴击伤害倍率
    public Stats agility;//1敏捷=>增加1点闪避和暴击几率
    public Stats intelligence;//1智力=>增加1点法伤和3点法抗
    public Stats vitality;//1活力=>增加5点健康值

    [Header("Offensive stats")]
    public Stats damage;
    public Stats critChange;//暴击率
    public Stats critPower;//爆伤倍率=>默认为150%

    [Header("Defensive stats")]
    public Stats maxHealth;
    public Stats armor;//护甲
    public Stats evasion;//闪避
    public Stats magicResistance;//法抗

    [Header("Magic Stats")]
    public Stats fireDamage;//火伤
    public Stats iceDamage;//冰伤
    public Stats lightningDamage;//雷系伤害

    public bool isIgnited;//燃烧   does damage over time
    public bool isChilled;//冰冻   reduce armor by 20%
    public bool isShocked;//震惊（僵直）reduce accuracy by 20%

    [SerializeField] private float alimentDuration = 4.0f;
    [SerializeField] private GameObject shockStrikePrefab;
    private float ignitedTimer;
    private float chilledTimer;
    private float shockedTimer;

    private float ignitedDamageCooldown = .3f;
    private float ignitedDamageTimer;
    private int ignitedDamage;//自己燃烧时扣除的血量
    private int shockStrikeDamage;//敌人已受击雷电再次打击敌人而传导到另一个的导电伤害

    public int currentHealth;
    private EntityFX fx;
    public bool isDead;
    public bool isVulnerable;
    private bool isInvincible;//无敌
    public System.Action OnHealthChanged;

    protected virtual void Start()
    {
        currentHealth = GetMaxHealthValue();
        critPower.SetDefaultCritPower(150);
        fx = GetComponent<EntityFX>();
    }

    protected virtual void Update()
    {
        ignitedTimer -= Time.deltaTime;
        chilledTimer -= Time.deltaTime;
        shockedTimer -= Time.deltaTime;
        ignitedDamageTimer -= Time.deltaTime;

        if (ignitedTimer < 0)
            isIgnited = false;
        if (chilledTimer < 0)
            isChilled = false;
        if (shockedTimer < 0)
            isShocked = false;
        if (isIgnited)
            ApplyIgniteDamage();

    }
    public void MakeVulnerableFor(float _duration)
    {
        StartCoroutine(VulnerableCoroutine(_duration));
    }
    private IEnumerator VulnerableCoroutine(float _duration)
    {
        isVulnerable = true;
        yield return new WaitForSeconds(_duration);
        isVulnerable = false;
    }
    public virtual void Dodamage(CharacterStats _targetStats)
    {
        bool isCritcal = false;
        _targetStats.GetComponent<Entity>().SetupKnockbackDir(transform);
        if (TargetCanAvoidAttack(_targetStats))//闪避检测
            return;

        int totaldamage = damage.Getvalue() + strength.Getvalue();

        if (CanCrit())//暴击检测
        {
            totaldamage = CalculateCritDamage(totaldamage);//爆伤计算
            isCritcal = true;
        }
        fx.CreatHitFX(_targetStats.transform, isCritcal);

        totaldamage = CheckTargetArmor(_targetStats, totaldamage);//检查目标护甲
        _targetStats.TakeDamage(totaldamage);
        //DoMagicDamage(_targetStats);
    }
    #region Magical damage and Aliments
    public virtual void DoMagicDamage(CharacterStats _targetStats)
    {
        int _fireDamage = fireDamage.Getvalue();
        int _iceDamage = iceDamage.Getvalue();
        int _lightningDamage = lightningDamage.Getvalue();
        int totalMagicDamage = _fireDamage + _iceDamage + _lightningDamage + intelligence.Getvalue();
        totalMagicDamage = CheckTargetResistance(_targetStats, totalMagicDamage);//检测目标法抗

        _targetStats.TakeDamage(totalMagicDamage);
        if (Mathf.Max(_fireDamage, _iceDamage, _lightningDamage) <= 0)
            return;
        AttemptyToApplyAliments(_targetStats, _fireDamage, _iceDamage, _lightningDamage);

    }

    private void AttemptyToApplyAliments(CharacterStats _targetStats, int _fireDamage, int _iceDamage, int _lightningDamage)
    {
        bool canApplyIgnite = _fireDamage > _iceDamage && _fireDamage > _lightningDamage;
        bool canApplyChill = _iceDamage > _fireDamage && _iceDamage > _lightningDamage;
        bool canApplyShock = _lightningDamage > _fireDamage && _lightningDamage > _iceDamage;

        while (!canApplyIgnite && !canApplyChill && !canApplyShock)//有两个高的就随机选择
        {
            if (Random.value < .35f && _fireDamage > 0)//35%
            {
                canApplyIgnite = true;
                Debug.Log("Ayyly Ignite");
                _targetStats.ApplyAilments(canApplyIgnite, canApplyChill, canApplyShock);
                return;
            }
            if (Random.value < .5f && _iceDamage > 0)//32.5%
            {
                canApplyChill = true;
                Debug.Log("Ayyly Chill");
                _targetStats.ApplyAilments(canApplyIgnite, canApplyChill, canApplyShock);
                return;
            }
            if (Random.value < 1f && _lightningDamage > 0)//32.5%
            {
                canApplyShock = true;
                Debug.Log("Ayyly Shock");
                _targetStats.ApplyAilments(canApplyIgnite, canApplyChill, canApplyShock);
                return;
            }
        }
        if (canApplyIgnite)
            _targetStats.SetupIgnitedDamage(Mathf.RoundToInt(_fireDamage * .2f));
        if (canApplyShock)
            _targetStats.SetupShockStrikeDamage(Mathf.RoundToInt(_lightningDamage * .1f));

        _targetStats.ApplyAilments(canApplyIgnite, canApplyChill, canApplyShock);
    }//尝试应用疾病（debuff）

    public void ApplyAilments(bool _ignited, bool _chilled, bool _shocked)
    {
        bool canApplyIgnite = !isIgnited && !isChilled && !isShocked;
        bool canApplyChill = !isIgnited && !isChilled && !isShocked;
        bool canApplyShock = !isIgnited && !isChilled;
        if (_ignited && canApplyIgnite)
        {
            isIgnited = true;
            ignitedTimer = alimentDuration;
            fx.IgniteFxFor(alimentDuration);
        }
        if (_chilled && canApplyChill)
        {
            isChilled = true;
            chilledTimer = alimentDuration;
            float slowPercentage = .2f;
            GetComponent<Entity>().SlowEntityBy(slowPercentage, alimentDuration);

            fx.ChillFxFor(alimentDuration);
        }
        if (_shocked && canApplyShock)
        {
            if (!isShocked)
            {
                ApplyShock();
            }
            else
            {
                if (GetComponent<Player>())
                    return;
                HitNearestEnemyWithShockStrike();
            }
        }
    }
    private void ApplyIgniteDamage()
    {
        if (ignitedDamageTimer < 0)
        {
            ignitedDamageTimer = ignitedDamageCooldown;
            DecreaseHealth(ignitedDamage);
            if (currentHealth <= 0 && !isDead)
                Die();
        }
    }
    public void ApplyShock()
    {
        if (isShocked)
            return;
        isShocked = true;
        shockedTimer = alimentDuration;
        fx.ShockFxFor(alimentDuration);
    }

    private void HitNearestEnemyWithShockStrike()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, 25);
        float closestDistance = Mathf.Infinity;
        Transform closestTarget = null;
        foreach (var hit in colliders)
        {
            if (hit.GetComponent<Enemy>() != null && Vector2.Distance(hit.transform.position, transform.position) > 1)
            {
                float distanceToEnemy = Vector2.Distance(transform.position, hit.transform.position);
                if (distanceToEnemy < closestDistance)
                {
                    closestDistance = distanceToEnemy;
                    closestTarget = hit.transform;
                }
            }
        }

        if (closestTarget == null)
            closestTarget = transform;
        if (closestTarget != null)
        {
            GameObject newShockStrike = Instantiate(shockStrikePrefab, transform.position, Quaternion.identity);
            newShockStrike.GetComponent<ThunderStrike_Controller>().SetupStrike(shockStrikeDamage, closestTarget.GetComponent<CharacterStats>());
        }
    }

    private void SetupIgnitedDamage(int _ignitedDamage) => ignitedDamage = _ignitedDamage;
    private void SetupShockStrikeDamage(int _shockStrikeDamage) => shockStrikeDamage = _shockStrikeDamage;
    #endregion

    public virtual void TakeDamage(int _damage)
    {
        if (isInvincible)
            return;
        GetComponent<EntityFX>().CreatPopText(_damage.ToString());
        DecreaseHealth(_damage);
        fx.StartCoroutine("FlashFx");//击打特效
        GetComponent<Entity>().DamageImpact();
        if (currentHealth <= 0 && !isDead)
            Die();
    }
    public void MakeInvincible(bool _invincible)
    {
        isInvincible = _invincible;
    }

    public void IncreaseHealth(int _amountOfHeal)
    {
        currentHealth += _amountOfHeal;
        if (currentHealth > GetMaxHealthValue())
            currentHealth = GetMaxHealthValue();
        if (OnHealthChanged != null)
            OnHealthChanged();
    }
    protected virtual void DecreaseHealth(int _damage)
    {
        if (isVulnerable)
            _damage = Mathf.RoundToInt(_damage * 1.3f);
        currentHealth -= _damage;
        if (OnHealthChanged != null)
            OnHealthChanged();
    }
    public virtual void IncreaseStatBy(int _modifier, float _duration, Stats _modifierStat)
    {
        StartCoroutine(StatModCoroutine(_modifier, _duration, _modifierStat));
    }
    private IEnumerator StatModCoroutine(int _modifier, float _duration, Stats _modifierStat)
    {
        _modifierStat.AddModifier(_modifier);
        yield return new WaitForSeconds(_duration);
        _modifierStat.RemoveModifier(_modifier);
    }

    public void KillEntity()
    {
        if (!isDead)
            Die();
    }
    public virtual void Die()
    {
        isDead = true;
    }
    protected virtual void OnEvasion()
    {

    }
    #region Stats calculations
    protected bool TargetCanAvoidAttack(CharacterStats _targetStats)
    {
        int totalEvasion = _targetStats.evasion.Getvalue() + _targetStats.agility.Getvalue();
        if (isShocked)
            totalEvasion += 20;

        if (Random.Range(0, 100) < totalEvasion)
        {
            _targetStats.OnEvasion();
            return true;
        }
        return false;
    }//闪避检测
    private int CheckTargetResistance(CharacterStats _targetStats, int totalMagicDamage)//魔抗检测
    {
        totalMagicDamage -= (_targetStats.magicResistance.Getvalue() + _targetStats.intelligence.Getvalue() * 3);
        totalMagicDamage = Mathf.Clamp(totalMagicDamage, 0, int.MaxValue);
        return totalMagicDamage;
    }
    protected bool CanCrit()
    {
        int totalCritChance = critChange.Getvalue() + agility.Getvalue();
        if (Random.Range(0, 100) < totalCritChance)
            return true;
        return false;
    }//暴击检测
    protected int CalculateCritDamage(int _damage)
    {
        float totalCritPower = (critPower.Getvalue() + strength.Getvalue()) * .01f;
        float critDamage = _damage * totalCritPower;
        return Mathf.RoundToInt(critDamage);//四舍五入
    }//爆伤计算
    protected int CheckTargetArmor(CharacterStats _targetStats, int totaldamage)
    {
        if (_targetStats.isChilled)
            totaldamage -= Mathf.RoundToInt(_targetStats.armor.Getvalue() * .8f);
        else
            totaldamage -= _targetStats.armor.Getvalue();

        totaldamage = Mathf.Clamp(totaldamage, 0, int.MaxValue);
        return totaldamage;
    }//护甲检测
    public int GetMaxHealthValue()
    {
        return maxHealth.Getvalue() + vitality.Getvalue() * 5;
    }
    #endregion
    public Stats GetStat(StatType _buffType)
    {
        if (_buffType == StatType.strength) { return strength; }
        else if (_buffType == StatType.agility) { return agility; }
        else if (_buffType == StatType.intelligence) { return intelligence; }
        else if (_buffType == StatType.vitality) { return vitality; }

        else if (_buffType == StatType.damage) { return damage; }
        else if (_buffType == StatType.critChange) { return critChange; }
        else if (_buffType == StatType.critPower) { return critPower; }

        else if (_buffType == StatType.maxHealth) { return maxHealth; }
        else if (_buffType == StatType.armor) { return armor; }
        else if (_buffType == StatType.evasion) { return evasion; }
        else if (_buffType == StatType.magicResistance) { return magicResistance; }

        else if (_buffType == StatType.fireDamage) { return fireDamage; }
        else if (_buffType == StatType.iceDamage) { return iceDamage; }
        else if (_buffType == StatType.lightningDamage) { return lightningDamage; }

        return null;
    }
}
