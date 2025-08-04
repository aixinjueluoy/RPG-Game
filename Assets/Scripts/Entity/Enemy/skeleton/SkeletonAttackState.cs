using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonAttackState : EnemyState
{
    private EnemySkeleton skeleton;
    public SkeletonAttackState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName,EnemySkeleton _skeleton) : base(_statemachine, _enemyBase, _animBoolName)
    {
        this.skeleton = _skeleton;
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
        skeleton.lastAttaccktime=Time.time;
    }

    public override void Update()
    {
        base.Update();
        skeleton.setZeroVelocity();
        if (triggerCalled)
        {
            statemachine.change_state(skeleton.battleState);
        }
    }
}
