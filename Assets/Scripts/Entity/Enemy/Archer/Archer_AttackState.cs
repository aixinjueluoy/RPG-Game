using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Archer_AttackState : EnemyState
{
    private Enemy_Archer archer;
    private Transform player;
    public Archer_AttackState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName, Enemy_Archer archer) : base(_statemachine, _enemyBase, _animBoolName)
    {
        this.archer = archer;
    }

    public override void Enter()
    {
        base.Enter();
        player = PlayerManager.instance.player.transform;
    }

    public override void Exit()
    {
        base.Exit();
        archer.lastAttaccktime = Time.time;
    }

    public override void Update()
    {
        base.Update();
        archer.setZeroVelocity();
        if (Vector2.Distance(archer.transform.position, player.transform.position) < archer.shouldJumpdistance &&archer.battleState.CanJump())
            archer.statemachine.change_state(archer.jumpState);
        if (triggerCalled)
        {
            statemachine.change_state(archer.battleState);
        }
    }
}
