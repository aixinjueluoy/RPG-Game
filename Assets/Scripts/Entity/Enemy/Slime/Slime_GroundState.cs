using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Slime_GroundState : EnemyState
{
    protected Enemy_Slime slime;
    private Transform player;
    public Slime_GroundState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName,Enemy_Slime _slime) : base(_statemachine, _enemyBase, _animBoolName)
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
        if (slime.IsPlayerDetected() || Vector2.Distance(player.position, slime.transform.position) < slime.agrodistance && !player.GetComponent<PlayerStats>().isDead)
            statemachine.change_state(slime.battleState);
    }
}
