using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplodeInsect_StunnedState : EnemyState
{
    private Enemy_ExplodeInsect explodeInsect;
    public ExplodeInsect_StunnedState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName, Enemy_ExplodeInsect explodeInsect) : base(_statemachine, _enemyBase, _animBoolName)
    {
        this.explodeInsect = explodeInsect;
    }

    public override void Enter()
    {
        base.Enter();
        explodeInsect.fx.InvokeRepeating("RedColorBlink", 0, .1f);//第一次调用的延迟时间，调用的时间间隔
        statetimer = explodeInsect.stunnedDuration;
        rb.velocity = new Vector2(-explodeInsect.facing_direction * explodeInsect.stunnedDirection.x, explodeInsect.stunnedDirection.y);
    }

    public override void Exit()
    {
        base.Exit();
        explodeInsect.fx.Invoke("CancelColorChange", 0);
    }

    public override void Update()
    {
        base.Update();
        if (statetimer < 0)
            statemachine.change_state(explodeInsect.idleState);
    }
}