using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplodeInsect_GroundState : EnemyState
{
    protected Enemy_ExplodeInsect explodeInsect;
    protected Transform player;
    public ExplodeInsect_GroundState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName, Enemy_ExplodeInsect explodeInsect) : base(_statemachine, _enemyBase, _animBoolName)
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
        if (explodeInsect.IsPlayerDetected() || Vector2.Distance(player.position, explodeInsect.transform.position) < 2 && !player.GetComponent<PlayerStats>().isDead)
            statemachine.change_state(explodeInsect.battleState);
    }
}