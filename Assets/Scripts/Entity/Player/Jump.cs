using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JumpState : AirState
{
    public JumpState(Player _player, StateMachine _statemachine, string _state_name) : base(_player, _statemachine, _state_name)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.set_velocity(rb.velocity.x, player.JUMP_VELOCITY);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        if (rb.velocity.y<0 )
        {
            statemachine.change_state(player.fallstate);
        }
    }
}
