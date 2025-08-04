using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallJump : PlayerState
{
    public WallJump(Player _player, StateMachine _statemachine, string _state_name) : base(_player, _statemachine, _state_name)
    {
    }

    public override void Enter()
    {
        base.Enter();
        state_timer = -.4f;
        player.set_velocity(player.MOVE_SPEED * -player.facing_direction, player.JUMP_VELOCITY);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        player.animator.SetFloat("y_velocity", rb.velocity.y);
        if (state_timer > 0)
        {
            statemachine.change_state(player.fallstate);
        }
    }
}
