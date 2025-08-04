using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Sword_Skill_Controller : MonoBehaviour
{
    private bool isReturning;
    private Animator anim;
    private Rigidbody2D rb;
    private Collider2D collid;
    private Player player;

    private bool canRotate=true;
    private float freezeDuration;
    private float returnSeppd = 12;

    [Header("Bounce onfo")]
    private float bounceSpeed;
    private bool isBouncing;
    private int bounceAmount;
    private List<Transform> enemyTargets;//列表设为private，没有默认对象，要重新创建对象,这里在Start()函数里创建的，如果是public，则unity会自动创建空对象
    private int enemyIndex;

    [Header("Pierce info")]
    private int pierceAmount;

    [Header("Spin info")]
    private float maxTravelDistance;
    private float spinDuration;
    private float spinTimer;
    private bool wasStopped;
    private bool isSpinning;
    private float hitCoolDown;//造成伤害的间隔
    private float hitTimer;
    private int spincounter;//敌人碰撞体进入旋转剑碰撞体的个数
    private float spinDirection;//暂停时，spin剑移动的方向


    private void DestoryMe()
    {
        Destroy(gameObject);
    }
    private void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
        collid = GetComponent<Collider2D>();
    }
    private void Start()
    {
        enemyTargets = new List<Transform>();//创建空列表对象
    }
    private void Update()
    {
        if (canRotate)
            transform.right = rb.velocity;
        ReturnLogic();
        BounceLogic();
        SpinLogic();
    }




    public void SetupSword(Vector2 _velocity, float _swordgravity, Player player,float _returnSpeed,float _freezeDuration)//_velocity是带方向的速度
    {
        rb.velocity = _velocity;
        rb.gravityScale = _swordgravity;
        this.player = player;
        returnSeppd = _returnSpeed;
        freezeDuration = _freezeDuration;
        if(pierceAmount<=0)
            anim.SetBool("Rotation", true);

        spinDirection = Mathf.Clamp(rb.velocity.x, -1, 1);
        Invoke("DestoryMe", 7);//7秒后执行此函数
    }
    public void SetupBounce(bool _isbouncing, int _numberOfbounce,float _bounceSpeed)
    {
        isBouncing = _isbouncing;
        bounceAmount = _numberOfbounce;
        bounceSpeed = _bounceSpeed;

    }
    public void SetupPierce(int _pierceAmount)
    {
        pierceAmount = _pierceAmount;
    }
    public void SetupSpin(bool _isSpinning,float _maxTravelDistance,float _spinDuration,float _hitCoolDown)
    {
        isSpinning = _isSpinning;
        maxTravelDistance = _maxTravelDistance;
        spinDuration = _spinDuration;
        hitCoolDown = _hitCoolDown;

        spincounter = 0;

    }
    private void BounceLogic()
    {
        if (isBouncing && enemyTargets.Count > 1)
        {
            transform.position = Vector2.MoveTowards(transform.position, enemyTargets[enemyIndex].position, bounceSpeed * Time.deltaTime);
            if (Vector2.Distance(transform.position, enemyTargets[enemyIndex].position) < .1f)
            {
                SwordDamageandFreeze(enemyTargets[enemyIndex].GetComponent<Enemy>());
                enemyIndex++;
                bounceAmount--;
                if (bounceAmount <= 0)
                {
                    isBouncing = false;
                    isReturning = true;
                }
                if (enemyIndex >= enemyTargets.Count)
                    enemyIndex = 0;
            }
        }
    }

    private void SpinLogic()
    {
        if (isSpinning)
        {
            if (Vector2.Distance(transform.position, player.transform.position) > maxTravelDistance && !wasStopped)
            {
                StopWhenSpin();
            }
            if (wasStopped)
            {
                transform.position = Vector2.MoveTowards(transform.position, new Vector2(transform.position.x + spinDirection, transform.position.y), 1.5f * Time.deltaTime);
                spinTimer -= Time.deltaTime;
                if (spinTimer < 0)
                {
                    isSpinning = false;
                    isReturning = true;
                }
                hitTimer -= Time.deltaTime;//伤害逻辑
                if (hitTimer < 0)
                {
                    hitTimer = hitCoolDown;
                    Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, 1);
                    foreach (var hit in colliders)
                    {
                        if (hit.GetComponent<Enemy>() != null)
                        {
                            SwordDamageandFreeze(hit.GetComponent<Enemy>());
                        }
                    }
                }


            }
        }
    }
    private void StopWhenSpin()
    {
        rb.constraints = RigidbodyConstraints2D.FreezePosition;
        wasStopped = true;
        spinTimer = spinDuration;
    }
    public void ReturnSword()
    {
        rb.constraints = RigidbodyConstraints2D.FreezeAll;
        //rb.isKinematic = false;
        transform.parent = null;
        isReturning = true;
    }
    private void ReturnLogic()
    {
        if (isReturning)
        {
            transform.position = Vector2.MoveTowards(transform.position, player.transform.position, returnSeppd * Time.deltaTime);
            if (Vector2.Distance(transform.position, player.transform.position) < 1)
                player.CatchTheSword();
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isReturning)
            return;
        if(collision.GetComponent<Enemy>()!=null)
        {
            Enemy enemy = collision.GetComponent<Enemy>();
            SwordDamageandFreeze(enemy);
        }

        SetupTargetsForbounce(collision);
        StuckInto(collision);//
    }

    private void SwordDamageandFreeze(Enemy enemy)
    {
        EnemyStats enemy_Stats = enemy.GetComponent<EnemyStats>();
        if(player.skill.sword.unlockedTimeStop)
            enemy.FreezeTimeFor(freezeDuration);
        if (player.skill.sword.unlockedVulnerable)
            enemy_Stats.MakeVulnerableFor(freezeDuration);
        player.stats.Dodamage(enemy_Stats);
    }

    private void SetupTargetsForbounce(Collider2D collision)
    {
        if (collision.GetComponent<Enemy>() != null)
        {
            if (isBouncing && enemyTargets.Count <= 0)
            {

                Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, 10);
                foreach (var hit in colliders)
                {
                    if (hit.GetComponent<Enemy>() != null)
                        enemyTargets.Add(hit.transform);
                }
            }
        }
    }

    private void StuckInto(Collider2D collision)//粘粘敌人
    {
        if(pierceAmount>0&&collision.GetComponent<Enemy>()!=null)
        {
            pierceAmount--;
            return;
        }
        if(isSpinning)
        {
            spincounter++;
            if(spincounter==1)
                StopWhenSpin();
            return;
        }

        canRotate = false;
        collid.enabled = false;
        rb.isKinematic = true;
        rb.constraints = RigidbodyConstraints2D.FreezeAll;

        if (isBouncing&&enemyTargets.Count>1)//确保在没有弹射对象时或者只有一个敌人时插在对象身上
            return;

        anim.SetBool("Rotation", false);
        transform.parent = collision.transform;
    }
}
