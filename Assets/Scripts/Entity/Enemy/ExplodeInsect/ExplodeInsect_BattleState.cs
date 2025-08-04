using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplodeInsect_BattleState : EnemyState
{
    private Enemy_ExplodeInsect explodeInsect;
    private Transform player;
    private int Movedir;
    public ExplodeInsect_BattleState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName, Enemy_ExplodeInsect explodeInsect) : base(_statemachine, _enemyBase, _animBoolName)
    {
        this.explodeInsect = explodeInsect;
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

        if (player.position.x > explodeInsect.transform.position.x)
            Movedir = 1;
        else if (player.position.x < explodeInsect.transform.position.x)
            Movedir = -1;

        if (explodeInsect.IsPlayerDetected())
        {
            statetimer = explodeInsect.battleTime;
            if (explodeInsect.IsPlayerDetected().distance < explodeInsect.Attackdistance)
            {
                if (CanAttack())
                {
                    statemachine.change_state(explodeInsect.attackState);
                    return;
                }
            }
        }
        else
        {
            if (statetimer < 0 || Vector2.Distance(explodeInsect.transform.position, player.position) > explodeInsect.battleDistance)
                statemachine.change_state(explodeInsect.idleState);
        }
        if (Vector2.Distance(explodeInsect.transform.position, player.transform.position) > .5f)
            explodeInsect.set_velocity(Movedir * explodeInsect.moveSpeed * 2, rb.velocity.y);
    }

    private bool CanAttack()
    {
        if (Time.time > explodeInsect.lastAttaccktime + explodeInsect.AttackCooldown)
            return true;
        return false;
    }
}
