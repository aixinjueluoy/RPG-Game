using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Archer_SaveJumpState : EnemyState
{
    private Enemy_Archer archer;
    public Archer_SaveJumpState(EnemyStateMachine _statemachine, Enemy _enemyBase, string _animBoolName,Enemy_Archer _archer) : base(_statemachine, _enemyBase, _animBoolName)
    {
        archer = _archer;
    }
    public override void Enter()
    {
        base.Enter();
        rb.velocity = new Vector2(-archer.facing_direction * archer.safeJumpVelocity.x, archer.safeJumpVelocity.y);
    }
    public override void Update()
    {
        base.Update();
        if (archer.IsGroundDetected() && rb.velocity.y > 0)
            archer.statemachine.change_state(archer.battleState);
    }
    public override void Exit()
    {
        base.Exit();
    }
}
