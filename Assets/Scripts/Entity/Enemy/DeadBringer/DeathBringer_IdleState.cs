using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathBringer_IdleState : DeathBringer_GroundState
{
    public DeathBringer_IdleState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName, Enemy_DeathBringer deathBringer) : base(_statemachine, _enemyBase, _animBoolName, deathBringer)
    {
    }

    public override void Enter()
    {
        base.Enter();
        statetimer = deathBringer.idletime;
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        if (Vector2.Distance(player.transform.position, deathBringer.transform.position) < deathBringer.battleDistance)
            deathBringer.statemachine.change_state(deathBringer.battleState);

    }
}
