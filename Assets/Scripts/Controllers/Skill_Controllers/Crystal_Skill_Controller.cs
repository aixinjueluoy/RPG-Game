using UnityEngine;

public class Crystal_Skill_Controller : MonoBehaviour
{
    private Animator anim=>GetComponent<Animator>();
    private CircleCollider2D cd=>GetComponent<CircleCollider2D>();
    private float crystalExistTimer;
    private bool canExplode;
    private bool canMoveToEnemy;
    private float moveSpeed;
    private bool canGrow;
    private float growSpeed = 5;

    private Transform closestTarget;
    [SerializeField] private LayerMask WhatIsEnemy; 

    public void SetupCrystal(float _crystalDuration,bool _canExplode,bool _canMoveToEnemy,float _moveSpeed,Transform _closestTarget)
    {
        crystalExistTimer = _crystalDuration;
        canExplode = _canExplode;
        canMoveToEnemy = _canMoveToEnemy;
        moveSpeed = _moveSpeed;
        closestTarget = _closestTarget;
    }
    public void ChooseRandomEnemy()
    {
        float radius = SkillManager.instance.blackhole.GetBlackholeRadius();
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, radius, WhatIsEnemy);
        if (colliders.Length > 0)
            closestTarget = colliders[Random.Range(0, colliders.Length)].transform;
    }

    public void Update()
    {
        crystalExistTimer -= Time.deltaTime; 
        if (crystalExistTimer < 0)
        {
            CrystalFinished();
        }

        if(canMoveToEnemy&&closestTarget!=null)
        {
            transform.position = Vector2.MoveTowards(transform.position, closestTarget.position, moveSpeed * Time.deltaTime);
            if (Vector2.Distance(transform.position, closestTarget.position) < 1)
            {
                CrystalFinished();
                canMoveToEnemy=false;
            }
        }

        if(canGrow)
        {
            transform.localScale = Vector2.Lerp(transform.localScale, new Vector2(3, 3), growSpeed * Time.deltaTime);
        }
    }

    private void AnimationExplodeEvent()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, cd.radius);
        foreach(var hit in colliders)
        {
            if(hit.GetComponent<Enemy>()!=null)
            {
                hit.GetComponent<Entity>().SetupKnockbackDir(transform);
                EnemyStats targetStats = hit.GetComponent<EnemyStats>();
                PlayerManager.instance.player.stats.DoMagicDamage(targetStats);

                ItemDate_Equipment equipedAmulet=Inventory.instance.GetEquipment(EquipmentType.Amulet);//检查项链带来的收益
                if (equipedAmulet != null)
                    equipedAmulet.Effects(targetStats.transform);
            }
        }
    }

    public void CrystalFinished()
    {
        if (canExplode)
        {
            canGrow = true;
            anim.SetTrigger("CrystalExplode");
        }
        else
        {
            DestorySelf();
        }
    }

    public void DestorySelf() => Destroy(gameObject);
}
