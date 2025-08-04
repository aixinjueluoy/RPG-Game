using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RunState : GroundState
{
    public RunState(Player _player, StateMachine _statemachine, string _state_name) : base(_player, _statemachine, _state_name)
    {
    }

    public override void Enter()
    {
        base.Enter();
        AudioManager.instance.PlaySFX(14);
        //Debug.Log(x_input); 
    }

    public override void Update()
    {
        base.Update();
        player.set_velocity(player.MOVE_SPEED *x_input, rb.velocity.y);
        if (x_input == 0)
            statemachine.change_state(player.idlestate);
    }
    public override void Exit()
    {
        base.Exit();
        AudioManager.instance.StopSFX(14);
        player.set_velocity(0,0);
    }
}
