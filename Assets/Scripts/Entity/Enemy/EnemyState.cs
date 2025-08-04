using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class EnemyState
{
    protected EnemyStateMachine statemachine;
    protected Enemy enemyBase;
    private string animBoolName;
    protected bool triggerCalled;
    protected float statetimer;
    protected Rigidbody2D rb;

    public EnemyState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName)
    {
        this.statemachine = _statemachine;
        this.enemyBase = _enemyBase;
        this.animBoolName = _animBoolName;
    }

    public virtual void Enter()
    {
        triggerCalled = false;
        enemyBase.animator.SetBool(animBoolName, true);
        rb = enemyBase.rb;
    }

    public virtual void Exit()
    {
        enemyBase.animator.SetBool(animBoolName, false);
        enemyBase.AssignLastAnimBoolName(animBoolName);
    }
    public virtual void Update()
    {
        statetimer-=Time.deltaTime;
    }
    public virtual void AnimationFinishTrigger()
    {
        triggerCalled=true;
    }
}
