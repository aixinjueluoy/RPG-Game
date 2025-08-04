using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonBattleState : EnemyState
{
    private EnemySkeleton skeleton;
    private Transform player;
    private int Movedir;
    public SkeletonBattleState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName, EnemySkeleton skeleton) : base(_statemachine, _enemyBase, _animBoolName)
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

        if (player.position.x > skeleton.transform.position.x)
            Movedir = 1;
        else if(player.position.x<skeleton.transform.position.x)
            Movedir = -1;

        if (skeleton.IsPlayerDetected())
        {
            statetimer=skeleton.battleTime;
            if (skeleton.IsPlayerDetected().distance < skeleton.Attackdistance)
            {
                if (CanAttack())
                {
                    statemachine.change_state(skeleton.attackState);
                    return;
                }
            }
        }
        else
        {
            if (statetimer < 0||Vector2.Distance(skeleton.transform.position,player.position)>skeleton.battleDistance)
                statemachine.change_state(skeleton.idleState);
        }
        if (Vector2.Distance(skeleton.transform.position, player.transform.position) > .5f)
            skeleton.set_velocity(Movedir * skeleton.moveSpeed*2, rb.velocity.y);
    }

    private bool CanAttack()
    {
        if (Time.time>skeleton.lastAttaccktime+skeleton.AttackCooldown)
            return true;
        return false;
    }
}
