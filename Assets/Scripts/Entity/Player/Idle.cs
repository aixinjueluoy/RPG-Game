using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IdleState : GroundState
{
    public IdleState(Player _player, StateMachine _statemachine, string _state_name) : base(_player, _statemachine, _state_name)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.setZeroVelocity();
    }
    public override void Update()
    {
        base.Update();
        if (x_input != 0&&!player.isBusy)
            statemachine.change_state(player.runstate);
    }
    public override void Exit()
    {
        base.Exit();
    }
}
