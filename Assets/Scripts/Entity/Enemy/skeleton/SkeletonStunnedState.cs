using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonStunnedState : EnemyState
{
    private EnemySkeleton skeleton;
    public SkeletonStunnedState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName,EnemySkeleton _skeleton) : base(_statemachine, _enemyBase, _animBoolName)
    {
        this.skeleton = _skeleton;
    }

    public override void Enter()
    {
        base.Enter();
        skeleton.fx.InvokeRepeating("RedColorBlink", 0, .1f);//第一次调用的延迟时间，调用的时间间隔
        statetimer = skeleton.stunnedDuration;
        rb.velocity = new Vector2(-skeleton.facing_direction * skeleton.stunnedDirection.x, skeleton.stunnedDirection.y);
    }

    public override void Exit()
    {
        base.Exit();
        skeleton.fx.Invoke("CancelColorChange", 0);
    }

    public override void Update()
    {
        base.Update();
        if (statetimer < 0)
            statemachine.change_state(skeleton.idleState);
    }
}
