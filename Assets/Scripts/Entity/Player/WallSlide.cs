using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallSlide : PlayerState
{
    public float wallslide_speed = -1f;
    public WallSlide(Player _player, StateMachine _statemachine, string _state_name) : base(_player, _statemachine, _state_name)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.set_velocity(0, wallslide_speed);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        if (x_input != 0 && x_input == player.facing_direction)
        {
            player.set_velocity(0, wallslide_speed);
        }
        else
        {
            player.set_velocity(0, wallslide_speed * 5);
        }

        if(Input.GetKeyDown(KeyCode.Space))
        {
            statemachine.change_state(player.walljump);
            return;
        }
        if (player.IsGroundDetected())
        {
            statemachine.change_state(player.idlestate);
            return;
        }
        if(x_input!=0&&x_input!=player.facing_direction)
        {
            statemachine.change_state(player.fallstate);
            return;
        }
        if (!player.IsWallDetected())
        {
            statemachine.change_state(player.fallstate);
            return;
        }
    }
}
