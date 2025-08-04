using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Archer_BattleState : EnemyState
{
    private Transform player;
    private Enemy_Archer archer;
    public Archer_BattleState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName,Enemy_Archer _archer) : base(_statemachine, _enemyBase, _animBoolName)
    {
        archer = _archer;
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
        BattleFlipController();

        if (archer.IsPlayerDetected())
        {
            if (Vector2.Distance(archer.transform.position, player.transform.position) < archer.shouldJumpdistance && CanJump())
                archer.statemachine.change_state(archer.jumpState);
            statetimer = archer.battleTime;
            if (archer.IsPlayerDetected().distance < archer.Attackdistance)
            {
                if (CanAttack())
                {
                    statemachine.change_state(archer.attackState);
                    return;
                }
            }
        }
        else
        {
            if (statetimer < 0 || Vector2.Distance(archer.transform.position, player.position) > archer.battleDistance)
            {
                statemachine.change_state(archer.idleState);
            }
        }
    }

    private void BattleFlipController()
    {
        if (player.position.x > archer.transform.position.x && archer.facing_direction == -1)
            archer.Flip();
        else if (player.position.x < archer.transform.position.x && archer.facing_direction == 1)
            archer.Flip();
    }

    private bool CanAttack()
    {
        if (Time.time > archer.lastAttaccktime + archer.AttackCooldown)
            return true;
        return false;
    }
    public bool CanJump()
    {
        if (!archer.GroundBehindCheck() || archer.WallBehindCheck())
            return false;
        if (Time.time > archer.lastJumpTime + archer.jumpCooldown)
        {
            archer.lastJumpTime = Time.time;
            return true;
        }
        return false;
    }
}
