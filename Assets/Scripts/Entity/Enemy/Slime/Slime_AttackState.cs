using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Slime_AttackState : EnemyState
{
    private Enemy_Slime slime;
    public Slime_AttackState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName, Enemy_Slime slime) : base(_statemachine, _enemyBase, _animBoolName)
    {
        this.slime = slime;
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
        slime.lastAttaccktime = Time.time;
    }

    public override void Update()
    {
        base.Update();
        slime.setZeroVelocity();
        if (triggerCalled)
        {
            statemachine.change_state(slime.battleState);
        }
    }
}
