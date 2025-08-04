using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonIdleState : SkeletonGroundState
{
    public SkeletonIdleState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName, EnemySkeleton skeleton) : base(_statemachine, _enemyBase, _animBoolName, skeleton)
    {
    }

    public override void Enter()
    {
        base.Enter();
        statetimer = skeleton.idletime;
    }

    public override void Exit()
    {
        base.Exit();
        AudioManager.instance.PlaySFX(24, skeleton.transform);
    }

    public override void Update()
    {
        base.Update();
        if (statetimer < 0)
            statemachine.change_state(skeleton.moveState);
    }
}
