using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundState : PlayerState
{
    public GroundState(Player _player, StateMachine _statemachine, string _state_name) : base(_player, _statemachine, _state_name)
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
        if(Input.GetKeyDown(KeyCode.R)&&player.skill.blackhole.unlockedBlackhole)
        {
            if (player.skill.blackhole.cooldownTimer > 0)
            {
                player.fx.CreatPopText("Cooldown");
                return;
            }
            statemachine.change_state(player.blackholeState);
        }
        if(Input.GetKeyDown(KeyCode.Mouse1)&&HasNoSword()&&player.skill.sword.unlockedSword)
        {
            statemachine.change_state(player.aimSwordState);
        }
        if (Input.GetKeyDown(KeyCode.Q)&&player.skill.parry.parryUnlocked)
        {
            statemachine.change_state(player.counterAttackState);
        }
        if (!player.IsGroundDetected())
        {
            statemachine.change_state(player.fallstate);
            return;
        }
        if(Input.GetKeyDown(KeyCode.Space)&&player.IsGroundDetected())
        {
            statemachine.change_state(player.jumpstate);
            return;
        }
        if(Input.GetKeyDown(KeyCode.Mouse0))
        {
            statemachine.change_state(player.attack);
            return;
        }
    }
    private bool HasNoSword()
    {
        if(!player.sword)
            return true;
        player.sword.GetComponent<Sword_Skill_Controller>().ReturnSword();
        return false;
    }
}
