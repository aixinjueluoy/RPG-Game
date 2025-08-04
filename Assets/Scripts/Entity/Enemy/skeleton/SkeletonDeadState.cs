using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonDeadState : EnemyState
{
    private EnemySkeleton skeleton;
    public SkeletonDeadState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName, EnemySkeleton skeleton) : base(_statemachine, _enemyBase, _animBoolName)
    {
        this.skeleton = skeleton;
    }

    public override void AnimationFinishTrigger()
    {
        base.AnimationFinishTrigger();
    }

    public override void Enter()
    {
        base.Enter();
        skeleton.animator.SetBool(skeleton.lastAnimBoolName, true);
        skeleton.animator.speed = 0;
        skeleton.cd.enabled = false;
        statetimer = .15f;

    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        if (statetimer > 0)
            rb.velocity = new Vector2(0, 15);
    }
}
