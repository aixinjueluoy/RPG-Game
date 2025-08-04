using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlackholeState : PlayerState
{
    private float flyTime = .4f;
    private bool skillused;
    private float default_gravity;
    public BlackholeState(Player _player, StateMachine _statemachine, string _state_name) : base(_player, _statemachine, _state_name)
    {
    }

    public override void Enter()
    {
        base.Enter();
        AudioManager.instance.PlaySFX(3);
        AudioManager.instance.PlaySFX(6);

        state_timer = -flyTime;
        default_gravity = rb.gravityScale;
        rb.gravityScale = 0;
    }

    public override void Exit()
    {
        base.Exit();
        skillused = false;
        player.fx.MakeTransparent(false);
        rb.gravityScale = default_gravity;
    }

    public override void Update()
    {
        base.Update();
        if(state_timer<0)
            rb.velocity = new Vector2(0, 15);
        if(state_timer>0)
        {
            rb.velocity = new Vector2(0, -0.1f);
            if(!skillused)
            {
                if(player.skill.blackhole.canUseSkill())
                    skillused = true;
            }
        }
        if (player.skill.blackhole.BlackholeFinished())
        {
            statemachine.change_state(player.fallstate);
        }
    }
    public override void AnimationFinishTrigger()
    {
        base.AnimationFinishTrigger();
    }
}
