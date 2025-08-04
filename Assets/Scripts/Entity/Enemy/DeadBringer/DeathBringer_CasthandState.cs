using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathBringer_CasthandState : EnemyState
{
    private Enemy_DeathBringer deathBringer;
    private float lastuseCasthand;
    public int amountofCast;
    public DeathBringer_CasthandState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName, Enemy_DeathBringer deathBringer) : base(_statemachine, _enemyBase, _animBoolName)
    {
        this.deathBringer = deathBringer;
    }
    public override void Enter()
    {
        base.Enter();
        this.amountofCast = deathBringer.amountofCast;
    }
    public override void Update()
    {
        base.Update();


        rb.velocity = Vector2.zero;
    }
    public override void Exit()
    {
        base.Exit();
        lastuseCasthand = Time.time;
    }
    public bool CanCastHand()
    {
        if(Time.time>lastuseCasthand+deathBringer.casthandCooldown)
        {
            lastuseCasthand = Time.time;
            return true;
        }
        return false;
    }
}
