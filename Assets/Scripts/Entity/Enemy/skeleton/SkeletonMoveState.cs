using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonMoveState : SkeletonGroundState
{
    public SkeletonMoveState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName, EnemySkeleton skeleton) : base(_statemachine, _enemyBase, _animBoolName, skeleton)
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
        skeleton.set_velocity(skeleton.moveSpeed * skeleton.facing_direction,skeleton.rb.velocity.y);
        if(!skeleton.IsGroundDetected()|| skeleton.IsWallDetected())
        {
            skeleton.Flip();
            statemachine.change_state(skeleton.idleState);
        }    
    }
}
