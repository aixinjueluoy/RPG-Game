using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Attack : PlayerState
{
    public int combocounter=0;
    private float lastComboAttack;
    private float cooltime=2;
    private float attackDir;
    public Attack(Player _player, StateMachine _statemachine, string _state_name) : base(_player, _statemachine, _state_name)
    {
    }

    public override void Enter()
    {
        base.Enter();
        AudioManager.instance.PlaySFX(2);
        if (combocounter==3||Time.time>lastComboAttack+cooltime)
        {
            combocounter=0;
        }
        player.animator.SetInteger("ComboCount", combocounter);

        attackDir = player.facing_direction;
        if(x_input!=0)
            attackDir= x_input;
        player.set_velocity(player.attackMovement[combocounter].x*attackDir, player.attackMovement[combocounter].y);
        player.animator.speed = 1.2f;
        state_timer = -.03f;
    }

    public override void Exit()
    {
        base.Exit();

        combocounter++;
        lastComboAttack = Time.time;
        player.animator.speed = 1;

        player.StartCoroutine("BusyFor", 0.15f);
    }

    public override void Update()
    {
        base.Update();

        if (state_timer > 0)
            player.setZeroVelocity();
        if(triggerCalled)
        {
            statemachine.change_state(player.idlestate);
        }
    }
}
