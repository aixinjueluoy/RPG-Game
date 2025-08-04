using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AirState : PlayerState
{
    public AirState(Player _player, StateMachine _statemachine, string _state_name) : base(_player, _statemachine, _state_name)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        player.animator.SetFloat("y_velocity", rb.velocity.y);

        if(player.IsWallDetected())
        {
            statemachine.change_state(player.wallslide);
        }
        if (x_input!=0)
        {
            player.set_velocity((player.MOVE_SPEED *.8f * x_input), rb.velocity.y);
        }
    }
}
