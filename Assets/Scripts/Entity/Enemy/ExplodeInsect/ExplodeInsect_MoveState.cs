using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplodeInsect_MoveState : ExplodeInsect_GroundState
{
    public ExplodeInsect_MoveState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName, Enemy_ExplodeInsect explodeInsect) : base(_statemachine, _enemyBase, _animBoolName, explodeInsect)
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
        explodeInsect.set_velocity(explodeInsect.moveSpeed * explodeInsect.facing_direction, explodeInsect.rb.velocity.y);
        if (!explodeInsect.IsGroundDetected() || explodeInsect.IsWallDetected())
        {
            explodeInsect.Flip();
            statemachine.change_state(explodeInsect.idleState);
        }
    }
}
