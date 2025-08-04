using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Archer_StunnedState : EnemyState
{
    private Enemy_Archer archer;
    public Archer_StunnedState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName, Enemy_Archer _archer) : base(_statemachine, _enemyBase, _animBoolName)
    {
        archer = _archer;
    }

    public override void Enter()
    {
        base.Enter();
        archer.fx.InvokeRepeating("RedColorBlink", 0, .1f);//第一次调用的延迟时间，调用的时间间隔
        statetimer = archer.stunnedDuration;
        rb.velocity = new Vector2(-archer.facing_direction * archer.stunnedDirection.x, archer.stunnedDirection.y);
    }

    public override void Exit()
    {
        base.Exit();
        archer.fx.Invoke("CancelColorChange", 0);
    }

    public override void Update()
    {
        base.Update();
        if (statetimer < 0)
            statemachine.change_state(archer.idleState);
    }
}