using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Archer_DeadState : EnemyState
{
    private Enemy_Archer archer;
    public Archer_DeadState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName, Enemy_Archer archer) : base(_statemachine, _enemyBase, _animBoolName)
    {
        this.archer = archer;
    }

    public override void AnimationFinishTrigger()
    {
        base.AnimationFinishTrigger();
    }

    public override void Enter()
    {
        base.Enter();
        archer.animator.SetBool(archer.lastAnimBoolName, true);
        archer.animator.speed = 0;
        archer.cd.enabled = false;
        statetimer = .15f;

    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        if (statetimer > 0)
            rb.velocity = new Vector2(0, 15);
    }
}

