using System.Collections;
using System.Collections.Generic;
using System.Xml;
using UnityEditor;
using UnityEngine;

public class Enemy_Archer : Enemy
{
    [Header("Archer specific")]
    [SerializeField] private GameObject arrowPrefab;
    [SerializeField] private int arrowSpeed;
    [SerializeField] private Transform arrowShotPlace;
    [SerializeField] public float shouldJumpdistance;
    [SerializeField] public Vector2 safeJumpVelocity;
    [SerializeField] public float jumpCooldown;
    public float lastJumpTime;
    [SerializeField] private Transform groundBehindCheck;
    [SerializeField] private Vector2 checkerBoxSize;

    #region States
    public Archer_IdleState idleState { get; private set; }
    public Archer_MoveState moveState { get; private set; }
    public Archer_BattleState battleState { get;private set; }
    public Archer_AttackState attackState { get; private set; }
    public Archer_StunnedState stunnedState { get; private set; }
    public Archer_SaveJumpState jumpState { get; private set; }
    public Archer_DeadState deadState { get;private set; }
    #endregion
    protected override void Awake()
    {
        base.Awake();
        idleState = new Archer_IdleState(statemachine, this, "idle", this);
        moveState = new Archer_MoveState(statemachine, this, "run", this);
        battleState = new Archer_BattleState(statemachine, this, "idle", this);
        attackState = new Archer_AttackState(statemachine, this, "attack", this);
        stunnedState = new Archer_StunnedState(statemachine, this, "idle", this);
        jumpState = new Archer_SaveJumpState(statemachine, this, "inair", this);
        deadState = new Archer_DeadState(statemachine, this, "idle", this);
    }
    protected override void Start()
    {
        base.Start();
        statemachine.Initialize(idleState);
    }
    protected override void Update()
    {
        base.Update();
    }
    public override bool CanBeStunned()
    {
        if (base.CanBeStunned())
        {
            statemachine.change_state(stunnedState);
            return true;
        }
        return false;
    }
    public override void Die()
    {
        base.Die();
        statemachine.change_state(deadState);
    }
    public override void SpecialAttackTrigger()
    {
        GameObject newArrow = Instantiate(arrowPrefab, arrowShotPlace.position, Quaternion.identity);
        newArrow.GetComponent<Arrow_Controller>().SetupArrow(stats, arrowSpeed*facing_direction);
    }
    public bool GroundBehindCheck() => Physics2D.BoxCast(groundBehindCheck.position, checkerBoxSize, 0, Vector2.zero, 0, what_is_ground);
    public bool WallBehindCheck() => Physics2D.Raycast(transform.position, Vector2.right * -facing_direction, wall_checker_distance, what_is_ground);
    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
        Gizmos.DrawWireCube(groundBehindCheck.position, checkerBoxSize);
    }
}
