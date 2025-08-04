using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyStateMachine
{
    public EnemyState current_state { get; private set; }

    public void Initialize(EnemyState _startState)
    {
        current_state = _startState;
        current_state.Enter();
    }

    public void change_state(EnemyState _newState)
    {
        current_state.Exit();
        current_state = _newState;
        current_state.Enter();
    }

}
