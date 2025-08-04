using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathBringer_MoveState : DeathBringer_GroundState
{
    public DeathBringer_MoveState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName, Enemy_DeathBringer deathBringer) : base(_statemachine, _enemyBase, _animBoolName, deathBringer)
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
        deathBringer.set_velocity(deathBringer.moveSpeed * deathBringer.facing_direction, deathBringer.rb.velocity.y);
        if (!deathBringer.IsGroundDetected() || deathBringer.IsWallDetected())
        {
            deathBringer.Flip();
            statemachine.change_state(deathBringer.idleState);
        }
    }
}
