using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Slime_StunnedState : EnemyState
{
    private Enemy_Slime slime;
    public Slime_StunnedState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName, Enemy_Slime _slime) : base(_statemachine, _enemyBase, _animBoolName)
    {
        this.slime = _slime;
    }

    public override void Enter()
    {
        base.Enter();
        slime.fx.InvokeRepeating("RedColorBlink", 0, .1f);//第一次调用的延迟时间，调用的时间间隔
        statetimer = slime.stunnedDuration;
        rb.velocity = new Vector2(-slime.facing_direction * slime.stunnedDirection.x, slime.stunnedDirection.y);
    }

    public override void Exit()
    {
        base.Exit();
        slime.fx.Invoke("CancelColorChange", 0);
    }

    public override void Update()
    {
        base.Update();
        if (statetimer < 0)
            statemachine.change_state(slime.idleState);
    }
}
