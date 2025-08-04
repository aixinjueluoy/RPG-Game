using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathBringer_AttackState : EnemyState
{
    private Enemy_DeathBringer deathBringer;
    public int chanceTodisappear;
    public DeathBringer_AttackState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName,Enemy_DeathBringer _deathBringer) : base(_statemachine, _enemyBase, _animBoolName)
    {
        deathBringer = _deathBringer;
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
        deathBringer.lastAttaccktime = Time.time;
    }

    public override void Update()
    {
        base.Update();
        deathBringer.setZeroVelocity();
        if (triggerCalled)
        {
            if (Random.Range(0, 100) < chanceTodisappear)
            {
                statemachine.change_state(deathBringer.disappearState);
                return;
            }
            statemachine.change_state(deathBringer.battleState);
            chanceTodisappear += 30;
        }
    }
}
