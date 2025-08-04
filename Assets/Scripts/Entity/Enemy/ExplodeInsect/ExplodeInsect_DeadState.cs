using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplodeInsect_DeadState : EnemyState
{
    private Enemy_ExplodeInsect explodeInsect;
    public ExplodeInsect_DeadState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName, Enemy_ExplodeInsect explodeInsect) : base(_statemachine, _enemyBase, _animBoolName)
    {
        this.explodeInsect = explodeInsect;
    }

    public override void AnimationFinishTrigger()
    {
        base.AnimationFinishTrigger();
    }

    public override void Enter()
    {
        base.Enter();
        explodeInsect.stats.TakeDamage(explodeInsect.stats.GetMaxHealthValue());
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
    }
}
