using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathBringer_BattleState : EnemyState
{
    private Transform player;
    private Enemy_DeathBringer deathBringer;
    private int Movedir;
    public DeathBringer_BattleState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName,Enemy_DeathBringer deathBringer) : base(_statemachine, _enemyBase, _animBoolName)
    {
        this.deathBringer = deathBringer;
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

        if (player.position.x > deathBringer.transform.position.x)
            Movedir = 1;
        else if (player.position.x < deathBringer.transform.position.x)
            Movedir = -1;

        if (deathBringer.IsPlayerDetected())
        {
            statetimer = deathBringer.battleTime;
            if (deathBringer.IsPlayerDetected().distance < deathBringer.Attackdistance)
            {
                if (CanAttack())
                {
                    statemachine.change_state(deathBringer.attackState);
                    return;
                }
            }
        }
        if (Vector2.Distance(deathBringer.transform.position, player.transform.position) > .5f)
            deathBringer.set_velocity(Movedir * deathBringer.moveSpeed * 2, rb.velocity.y);
    }

    private bool CanAttack()
    {
        if (Time.time > deathBringer.lastAttaccktime + deathBringer.AttackCooldown)
            return true;
        return false;
    }
}
