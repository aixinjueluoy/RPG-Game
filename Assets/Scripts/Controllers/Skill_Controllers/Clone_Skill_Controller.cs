using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Clone_Skill_Controller : MonoBehaviour
{
    private SpriteRenderer sr;
    private Animator anim;
    [SerializeField] private Transform attackChecker;
    private float attackCheckerRadius=.8f;
    [SerializeField] private float colorLoseSpeed;
    private float cloneTimer;
    private Transform closestEnemy;

    private float attackMultipiler;
    private bool canDuplicateClone;
    private float chanceToDuplicate;
    private int faceDir = 1;
    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
    }
    private void Update()
    {
        cloneTimer -= Time.deltaTime;
        if (cloneTimer < 0)
        {
            sr.color = new Color(1, 1, 1, sr.color.a - (Time.deltaTime * colorLoseSpeed));
        }
        if (sr.color.a <= 0)
            Destroy(gameObject);
    }
    public void SetupClone(Transform _newTransform,float _cloneDuration,bool _canAttack,Vector3 _offset,Transform _closestTarget,bool _canDuplicateClone,float _chanceToDuplicate,float _attackMultipiler)
    {
        if (_canAttack)
            anim.SetInteger("AttackNumber",Random.Range(1,4));
        transform.position = _newTransform.position+_offset;
        cloneTimer = _cloneDuration;
        closestEnemy = _closestTarget;
        canDuplicateClone = _canDuplicateClone;
        chanceToDuplicate = _chanceToDuplicate;
        attackMultipiler = _attackMultipiler;


        FaceClosestTarget();
    }

    private void AnimationTrigger()
    {
        cloneTimer = -.1f;
    }
    private void AttackTrigger()
    {
        bool firstDuplicate = true;
        Collider2D[] colliders = Physics2D.OverlapCircleAll(attackChecker.position,attackCheckerRadius);
        foreach (var hit in colliders)
        {
            if (hit.GetComponent<Enemy>() != null)
            {
                hit.GetComponent<Entity>().SetupKnockbackDir(transform);
                EnemyStats targetStats = hit.GetComponent<EnemyStats>();
                PlayerStats playerStats = PlayerManager.instance.player.GetComponent<PlayerStats>();
                playerStats.CloneDoDamage(targetStats, attackMultipiler);
                if(PlayerManager.instance.player.skill.clone.canApplyHitEffect)
                {
                    ItemDate_Equipment weapon = Inventory.instance.GetEquipment(EquipmentType.Weapon);
                    if (weapon != null)
                        weapon.Effects(hit.transform);
                }


                if (canDuplicateClone)
                {
                    if(Random.Range(0,100)<chanceToDuplicate*100 && firstDuplicate)//多个敌人时概率叠加
                    {
                        SkillManager.instance.clone.creatClone(hit.transform, new Vector3(.5f * faceDir, 0));
                        firstDuplicate = false;
                    }
                }
            }
        }
    }

    private void FaceClosestTarget()
    {
        if(closestEnemy != null)
        {
            if (transform.position.x > closestEnemy.position.x)
            {
                faceDir = -1;
                transform.Rotate(0, 180, 0);
            }
        }
    }
}
