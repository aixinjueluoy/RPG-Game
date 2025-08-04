using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Archer_MoveState : Archer_GroundState
{
    public Archer_MoveState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName, Enemy_Archer _archer) : base(_statemachine, _enemyBase, _animBoolName, _archer)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        archer.set_velocity(archer.moveSpeed * archer.facing_direction, archer.rb.velocity.y);
        if (!archer.IsGroundDetected() || archer.IsWallDetected())
        {
            archer.Flip();
            statemachine.change_state(archer.idleState);
        }
    }
}