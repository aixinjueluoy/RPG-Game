using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathBringer_GroundState : EnemyState
{
    protected Transform player;
    protected Enemy_DeathBringer deathBringer;
    public DeathBringer_GroundState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName,Enemy_DeathBringer deathBringer) : base(_statemachine, _enemyBase, _animBoolName)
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
        if (deathBringer.IsPlayerDetected() || Vector2.Distance(player.position, deathBringer.transform.position) < deathBringer.battleDistance && !player.GetComponent<PlayerStats>().isDead)
            statemachine.change_state(deathBringer.battleState);
    }
}
