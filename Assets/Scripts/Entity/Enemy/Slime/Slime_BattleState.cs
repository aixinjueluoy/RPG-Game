using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Slime_BattleState : EnemyState
{
    private Enemy_Slime slime;
    private Transform player;
    private int Movedir;
    public Slime_BattleState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName,Enemy_Slime _slime) : base(_statemachine, _enemyBase, _animBoolName)
    {
        this.slime = _slime;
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
        if (player.GetComponent<PlayerStats>().isDead)
            slime.statemachine.change_state(slime.moveState);

        if (player.position.x > slime.transform.position.x)
            Movedir = 1;
        else if (player.position.x < slime.transform.position.x)
            Movedir = -1;

        if (slime.IsPlayerDetected())
        {
            statetimer = slime.battleTime;
            if (slime.IsPlayerDetected().distance < slime.Attackdistance)
            {
                if (CanAttack())
                {
                    statemachine.change_state(slime.attackState);
                    return;
                }
            }
        }
        else
        {
            if (statetimer < 0 || Vector2.Distance(slime.transform.position, player.position) > slime.battleDistance)
                statemachine.change_state(slime.idleState);
        }
        if (Vector2.Distance(slime.transform.position, player.transform.position) >.5f)
            slime.set_velocity(Movedir * slime.moveSpeed * 2, rb.velocity.y);
    }

    private bool CanAttack()
    {
        if (Time.time > slime.lastAttaccktime + slime.AttackCooldown)
            return true;
        return false;
    }
}
