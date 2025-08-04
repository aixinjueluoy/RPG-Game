using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : Entity
{
    [Header("Move info")]
    public float moveSpeed;
    public float idletime;
    public float defaultSpeed;
    public float agrodistance;
    [Header("Stunned info")]
    public float stunnedDuration;
    public Vector2 stunnedDirection;
    protected bool canBeStunned;
    [SerializeField] protected GameObject counterImage;//敌人身上显示的红色方块

    public EnemyStateMachine statemachine {  get; private set; }
    public EntityFX fx { get; private set; }
    [SerializeField] protected LayerMask WhatIsPlayer;
    public string lastAnimBoolName;
    [Header("Attack info")]
    public float Attackdistance;
    public float AttackCooldown;
    [Header("Detected info")]
    public float battleTime;
    public float battleDistance;

    [HideInInspector] public float lastAttaccktime;
    private ItemDrop myDropSystem;

    protected override void Awake()
    {
        base.Awake();
        statemachine=new EnemyStateMachine();
        defaultSpeed = moveSpeed;
    }

    protected override void Start()
    {
        base.Start();
        fx = GetComponent<EntityFX>();
        myDropSystem =GetComponent<ItemDrop>();
    }

    protected override void Update()
    {
        base.Update();
        statemachine.current_state.Update();
    }
    public override void SlowEntityBy(float _slowPercentage, float _slowDuration)
    {
        moveSpeed = moveSpeed * (1 - _slowPercentage);
        animator.speed = 1 - _slowPercentage;

        Invoke("BackToDefaultSpeed", _slowDuration);
    }
    protected override void BackToDefaultSpeed()
    {
        base.BackToDefaultSpeed();
        moveSpeed = defaultSpeed;
    }
    #region FreezeTime
    public virtual void FreezeTime(bool _freezetime)
    {
        if(_freezetime)
        {
            moveSpeed = 0;
            animator.speed = 0;
        }
        else
        {
            moveSpeed = defaultSpeed;
            animator.speed = 1;
        }
    }
    public virtual void FreezeTimeFor(float _duration) => StartCoroutine(FreezeTimerCoroutine(_duration));
    protected virtual IEnumerator FreezeTimerCoroutine(float _seconds)
    {
        FreezeTime(true);
        yield return new WaitForSeconds(_seconds);
        FreezeTime(false);
    }
    #endregion

    #region CounterAttackWindow
    public virtual void OpenCounterAttackWindow()
    {
        canBeStunned = true;
        counterImage.SetActive(true);
    }
    public virtual void CloseCounterAttackWindow()
    {
        canBeStunned = false;
        counterImage.SetActive(false);
    }
    #endregion
    public virtual bool CanBeStunned()
    {
        if (canBeStunned)
        {
            CloseCounterAttackWindow();
            return true;
        }
        else return false;
    }

    public virtual void AnimationFinishTrigger()=>statemachine.current_state.AnimationFinishTrigger();
    public virtual void SpecialAttackTrigger()
    {

    }
    public virtual RaycastHit2D IsPlayerDetected() => Physics2D.Raycast(wallChecker.position, Vector2.right * facing_direction,battleDistance, WhatIsPlayer);
    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position,new Vector3(transform.position.x+Attackdistance,transform.position.y));
    }
    public void AssignLastAnimBoolName(string _animBoolName)
    {
        lastAnimBoolName = _animBoolName;
    }
    public override void Die()
    {
        base.Die();
        myDropSystem.GenerateDropItem();
    }
}
