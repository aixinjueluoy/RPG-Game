using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplodeInsect_IdleState : ExplodeInsect_GroundState
{
    public ExplodeInsect_IdleState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName, Enemy_ExplodeInsect explodeInsect) : base(_statemachine, _enemyBase, _animBoolName, explodeInsect)
    {
    }

    public override void Enter()
    {
        base.Enter();
        statetimer = explodeInsect.idletime;
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        if (statetimer < 0)
            statemachine.change_state(explodeInsect.moveState);
    }
}
