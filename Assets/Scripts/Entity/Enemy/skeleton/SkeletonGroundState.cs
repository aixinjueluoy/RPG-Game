using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonGroundState : EnemyState
{
    protected EnemySkeleton skeleton;
    protected Transform player;
    public SkeletonGroundState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName, EnemySkeleton skeleton) : base(_statemachine, _enemyBase, _animBoolName)
    {
        this.skeleton = skeleton;
    }

    public override void Enter()
    {
        base.Enter();
        player = PlayerManager.instance.player.transform;
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        if (skeleton.IsPlayerDetected()||Vector2.Distance(player.position,skeleton.transform.position)<2&&!player.GetComponent<PlayerStats>().isDead)
            statemachine.change_state(skeleton.battleState);
    }
}
