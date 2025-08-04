using System.Collections;
using System.Collections.Generic;
using System.Xml;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;

public class Enemy_ExplodeInsect : Enemy
{
    [Header("ExplodeInsect specific")]
    [SerializeField] private GameObject explodeFXPrefab;
    #region States
    public ExplodeInsect_IdleState idleState { get; private set; }
    public ExplodeInsect_MoveState moveState { get; private set; }
    public ExplodeInsect_BattleState battleState { get; private set; }
    public ExplodeInsect_AttackState attackState { get;private set; }
    public ExplodeInsect_StunnedState stunnedState { get; private set; }
    public ExplodeInsect_DeadState deadState { get; private set; }
    #endregion
    protected override void Awake()
    {
        base.Awake();
        idleState = new ExplodeInsect_IdleState(statemachine, this, "idle", this);
        moveState = new ExplodeInsect_MoveState(statemachine, this, "walk", this);
        battleState = new ExplodeInsect_BattleState(statemachine, this, "run", this);
        attackState = new ExplodeInsect_AttackState(statemachine, this, "attack", this);
        stunnedState = new ExplodeInsect_StunnedState(statemachine, this, "idle", this);
        deadState = new ExplodeInsect_DeadState(statemachine, this, "dead", this);
    }

    protected override void Start()
    {
        base.Start();
        statemachine.Initialize(idleState);
        SetupDefaultFacingDir(-1);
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
        GameObject newExplode = Instantiate(explodeFXPrefab, transform.position, Quaternion.identity);
        Invoke("Die", .2f);
        Destroy(gameObject, .5f);
        Destroy(newExplode, 1f);
    }
}