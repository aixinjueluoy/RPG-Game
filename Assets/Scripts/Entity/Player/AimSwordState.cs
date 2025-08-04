using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AimSwordState : PlayerState
{
    public AimSwordState(Player _player, StateMachine _statemachine, string _state_name) : base(_player, _statemachine, _state_name)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.skill.sword.DotsActive(true);
    }

    public override void Exit()
    {
        base.Exit();
        player.StartCoroutine("BusyFor", .2f);
    }

    public override void Update()
    {
        base.Update();
        player.setZeroVelocity();
        if(Input.GetKeyUp(KeyCode.Mouse1))
        {
            statemachine.change_state(player.idlestate);
        }
        Vector2 mousePosition=Camera.main.ScreenToWorldPoint(Input.mousePosition);
        if (mousePosition.x < player.transform.position.x && player.facing_direction == 1)
            player.Flip();
        if (mousePosition.x > player.transform.position.x && player.facing_direction == -1)
            player.Flip();
    }
}
