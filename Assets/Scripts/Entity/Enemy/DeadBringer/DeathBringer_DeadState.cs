using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathBringer_DeadState : EnemyState
{
    private Enemy_DeathBringer deathBringer;
    public DeathBringer_DeadState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName,Enemy_DeathBringer deathBringer) : base(_statemachine, _enemyBase, _animBoolName)
    {
        this.deathBringer = deathBringer;
    }

    public override void AnimationFinishTrigger()
    {
        base.AnimationFinishTrigger();
    }

    public override void Enter()
    {
        base.Enter();
        deathBringer.animator.SetBool(deathBringer.lastAnimBoolName, true);
        deathBringer.animator.speed = 0;
        deathBringer.cd.enabled = false;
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