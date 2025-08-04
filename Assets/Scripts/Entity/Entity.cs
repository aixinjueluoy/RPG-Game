using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Entity : MonoBehaviour
{

    [SerializeField] protected SpriteRenderer sr;
    public CapsuleCollider2D cd;
    [Header("Collision info")]
    public Transform attackChecker;
    public float attackCheckerRadius;
    [SerializeField] protected Transform groundChecker;
    [SerializeField] protected float ground_checker_distance;
    [SerializeField] protected Transform wallChecker;
    [SerializeField] protected float wall_checker_distance;
    [SerializeField] protected LayerMask what_is_ground;

    [Header("Knockback info")]//被击退的信息
    [SerializeField] protected Vector2 KnockbackPower;
    [SerializeField] protected float KnockbackDuration;
    protected bool isKnockback;
    private int knockBackDir;

    #region Component
    public Animator animator { get; private set; }
    public Rigidbody2D rb { get; private set; }
    public CharacterStats stats { get; private set; }
    #endregion
    public int facing_direction = 1;// { get; private set; } = 1;
    protected bool facing_right = true;

    public System.Action OnFlipped;
    protected virtual void Awake()
    {

    }
    protected virtual void Start()
    {
        animator = GetComponentInChildren<Animator>();
        sr=GetComponentInChildren<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        stats = GetComponent<CharacterStats>();
        cd = GetComponent<CapsuleCollider2D>();
    }
    protected virtual void Update()
    {
        
    }
    public virtual void DamageImpact()=> StartCoroutine("HitknockBack");

    public virtual void SlowEntityBy(float _slowPercentage,float _slowDuration)
    {

    }
    protected virtual void BackToDefaultSpeed()
    {
        animator.speed = 1;
    }
    public void SetupKnockbackDir(Transform _damageDir)
    {
        if (_damageDir.position.x < transform.position.x)
            knockBackDir = 1;
        else
            knockBackDir = -1;
    }
    protected virtual IEnumerator HitknockBack()//自己被击退击退
    {
        isKnockback = true;
        rb.velocity = new Vector2(KnockbackPower.x * knockBackDir, KnockbackPower.y);
        yield return new WaitForSeconds(KnockbackDuration);
        isKnockback = false;
    }

    #region Velocity
    public virtual void setZeroVelocity()
    {
        if (isKnockback)
            return;
        rb.velocity = new Vector2(0, 0);
    }
    public virtual void set_velocity(float _xvelocity, float _yvelocity)
    {
        if (isKnockback)
            return;
        rb.velocity = new Vector2(_xvelocity, _yvelocity);
        FlipContrellor(_xvelocity);
    }
    #endregion
    #region Collision
    public virtual bool IsGroundDetected() => Physics2D.Raycast(groundChecker.position, Vector2.down, ground_checker_distance, what_is_ground);//检测地面
    public virtual bool IsWallDetected() => Physics2D.Raycast(wallChecker.position, Vector2.right * facing_direction, wall_checker_distance, what_is_ground);
    protected virtual void OnDrawGizmos()//画检测线
    {
        Gizmos.DrawLine(groundChecker.position, new Vector3(groundChecker.position.x, groundChecker.position.y - ground_checker_distance));
        Gizmos.DrawLine(wallChecker.position, new Vector3(wallChecker.position.x + wall_checker_distance, wallChecker.position.y));
        Gizmos.DrawWireSphere(attackChecker.position, attackCheckerRadius);
    }
    #endregion
    #region Flip
    public virtual void Flip()
    {
        facing_direction = -facing_direction;
        facing_right = !facing_right;
        transform.Rotate(0, 180, 0);
        //if(OnFlipped!=null)
        //    OnFlipped();
        OnFlipped?.Invoke();
    }
     protected virtual void FlipContrellor(float _x)
    {
        if (_x > 0 && facing_right == false)
            Flip();
        else if ((_x < 0 && facing_right == true))
            Flip();
    }
    protected void SetupDefaultFacingDir(int _facDir)
    {
        facing_direction = _facDir;
        if (facing_direction == -1)
            facing_right = false;
    }
    #endregion
    public virtual void Die()
    {
    }
}
