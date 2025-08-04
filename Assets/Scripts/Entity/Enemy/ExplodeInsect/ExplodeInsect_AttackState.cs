using UnityEngine;

public class ExplodeInsect_AttackState : EnemyState
{
    private Enemy_ExplodeInsect explodeInsect;
    public ExplodeInsect_AttackState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName, Enemy_ExplodeInsect explodeInsect) : base(_statemachine, _enemyBase, _animBoolName)
    {
        this.explodeInsect = explodeInsect;
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
        explodeInsect.lastAttaccktime = Time.time;
    }

    public override void Update()
    {
        base.Update();
        explodeInsect.setZeroVelocity();
        if (triggerCalled)
        {
            statemachine.change_state(explodeInsect.battleState);
        }
    }
}