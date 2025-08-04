using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CatchSwordState : PlayerState
{
    private Transform sword;
    public CatchSwordState(Player _player, StateMachine _statemachine, string _state_name) : base(_player, _statemachine, _state_name)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.fx.CreatDustFX();
        player.fx.ScreenShake(player.fx.catchswordImpactShake);
        sword = player.sword.transform;
        if (sword.position.x < player.transform.position.x && player.facing_direction == 1)
            player.Flip();
        if (sword.position.x > player.transform.position.x && player.facing_direction == -1)
            player.Flip();
        rb.velocity = new Vector2(player.swordReturnImpact * -player.facing_direction, rb.velocity.y);
    }

    public override void Exit()
    {
        base.Exit();
        player.StartCoroutine("BusyFor", .2f);
    }

    public override void Update()
    {
        base.Update();
        if (triggerCalled)
            statemachine.change_state(player.idlestate);
    }
}
