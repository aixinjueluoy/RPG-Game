using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Slime_DeadState : EnemyState
{
    private Enemy_Slime slime;
    public Slime_DeadState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName,Enemy_Slime _slime) : base(_statemachine, _enemyBase, _animBoolName)
    {
        this.slime = _slime;
    }

    public override void AnimationFinishTrigger()
    {
        base.AnimationFinishTrigger();
    }

    public override void Enter()
    {
        base.Enter();
        slime.animator.SetBool(slime.lastAnimBoolName, true);
        slime.animator.speed = 0;
        slime.cd.enabled = false;
        statetimer = .15f;

    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        if (statetimer > 0)
            rb.velocity = new Vector2(0, 15);
    }
}
