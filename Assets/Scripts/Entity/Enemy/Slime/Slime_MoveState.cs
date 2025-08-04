using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Slime_MoveState : Slime_GroundState
{
    public Slime_MoveState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName, Enemy_Slime _slime) : base(_statemachine, _enemyBase, _animBoolName, _slime)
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

        slime.set_velocity(slime.moveSpeed * slime.facing_direction, slime.rb.velocity.y);
        if (!slime.IsGroundDetected() || slime.IsWallDetected())
        {
            Debug.Log("have wall");
            slime.Flip();
            statemachine.change_state(slime.idleState);
        }
    }
}
