using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathBringer_DisappearState : EnemyState
{
    private Enemy_DeathBringer deathBringer;
    public DeathBringer_DisappearState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName,Enemy_DeathBringer deathBringer) : base(_statemachine, _enemyBase, _animBoolName)
    {
        this.deathBringer = deathBringer;
    }
    public override void Enter()
    {
        base.Enter();
    }


    public override void Update()
    {
        base.Update();
    }
    public override void Exit()
    {
        base.Exit();
        deathBringer.attackState.chanceTodisappear = deathBringer.defaultchanceToDisappear;
    }
}
