using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class DashState : PlayerState
{
    private float defaultGravity = 0;
    public DashState(Player _player, StateMachine _statemachine, string _state_name) : base(_player, _statemachine, _state_name)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.set_velocity(0, 0);
        defaultGravity = player.GetComponent<Rigidbody2D>().gravityScale;
        player.GetComponent<Rigidbody2D>().gravityScale = 0;
        player.skill.dash.CloneOnDash();
        state_timer =0;

        player.stats.MakeInvincible(true);
    }

    public override void Exit()
    {
        base.Exit();
        player.GetComponent<Rigidbody2D>().gravityScale = defaultGravity;
        player.skill.dash.CloneOnArrive();

        player.stats.MakeInvincible(false);
    }

    public override void Update()
    {
        base.Update();
        player.set_velocity(player.DASH_SPEED * player.dash_direction,0);

        if(!player.IsGroundDetected()&&player.IsWallDetected())
        {
            statemachine.change_state(player.wallslide);
            return;
        }
        if (state_timer > player.Dash_duration)
        {
            statemachine.change_state(player.idlestate);
        }
        player.fx.CreatAfterImage();
    }
}
