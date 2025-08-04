using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySkeleton : Enemy
{
    #region State
    public SkeletonIdleState idleState { get; private set; }
    public SkeletonMoveState moveState { get; private set; }
    public SkeletonBattleState battleState { get; private set; }
    public SkeletonAttackState attackState { get; private set; }
    public SkeletonStunnedState stunnedState { get; private set; }
    public SkeletonDeadState deadState { get; private set; }
    #endregion

    protected override void Awake()
    {
        base.Awake();
        idleState = new SkeletonIdleState(statemachine,this,"IdleState",this);
        moveState = new SkeletonMoveState(statemachine, this, "MoveState", this);
        battleState = new SkeletonBattleState(statemachine, this, "MoveState", this);
        attackState = new SkeletonAttackState(statemachine, this, "AttackState", this);
        stunnedState = new SkeletonStunnedState(statemachine, this, "StunnedState", this);
        deadState = new SkeletonDeadState(statemachine, this, "IdleState", this);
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
}
