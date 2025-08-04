using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Archer_IdleState : Archer_GroundState
{
    public Archer_IdleState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName, Enemy_Archer _archer) : base(_statemachine, _enemyBase, _animBoolName, _archer)
    {
    }

    public override void Enter()
    {
        base.Enter();
        statetimer = archer.idletime;
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        if (statetimer < 0)
            statemachine.change_state(archer.moveState);
    }
}
