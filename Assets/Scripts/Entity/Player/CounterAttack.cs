using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CounterAttackState : PlayerState
{
    private bool canCreatClone;
    public CounterAttackState(Player _player, StateMachine _statemachine, string _state_name) : base(_player, _statemachine, _state_name)
    {
    }

    public override void Enter()
    {
        base.Enter();
        canCreatClone = true;
        state_timer = -player.counterAttackDuration;
        player.animator.SetBool("CounterAttackSuccessful", false);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();
        player.setZeroVelocity();

        Collider2D[] colliders = Physics2D.OverlapCircleAll(player.attackChecker.position, player.attackCheckerRadius);
        foreach(var hit in colliders)
        {
            if (hit.GetComponent<Arrow_Controller>() != null)
            {
                hit.GetComponent<Arrow_Controller>().BounceTheArrow();
                CounterSuccess();
            }
            if(hit.GetComponent<Enemy>()!=null)
            {
                if(hit.GetComponent<Enemy>().CanBeStunned())
                {
                    CounterSuccess();
                    player.skill.parry.canUseSkill();//parry restore health 
                    if (canCreatClone)
                    {
                        canCreatClone = false;
                        player.skill.parry.MakeMirageOnParry(hit.transform);
                    }
                }
            }
        }
        if (state_timer > 0 || triggerCalled)
            statemachine.change_state(player.idlestate);
    }

    private void CounterSuccess()
    {
        state_timer = -10;//任何小于-1的数，能让成功反击的动画播完就行
        player.animator.SetBool("CounterAttackSuccessful", true);
    }
}
