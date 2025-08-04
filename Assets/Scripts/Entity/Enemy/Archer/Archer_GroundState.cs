using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Archer_GroundState : EnemyState
{
    protected Enemy_Archer archer;
    protected Transform player;

    public Archer_GroundState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName, Enemy_Archer _archer) : base(_statemachine, _enemyBase, _animBoolName)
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
        if (archer.IsPlayerDetected() || Vector2.Distance(player.position, archer.transform.position) < 2 && !player.GetComponent<PlayerStats>().isDead)
            statemachine.change_state(archer.battleState);
    }
}

