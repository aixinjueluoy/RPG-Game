using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Slime_IdleState : Slime_GroundState
{
    public Slime_IdleState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName, Enemy_Slime _slime) : base(_statemachine, _enemyBase, _animBoolName, _slime)
    {
    }
    public override void Enter()
    {
        base.Enter();
        statetimer = slime.idletime;
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        if (statetimer < 0)
            statemachine.change_state(slime.moveState);
    }
}
