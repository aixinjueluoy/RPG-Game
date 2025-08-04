using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateMachine
{
    public Player player;
    public PlayerState current_state { get; private set; }

    public void Initialize(PlayerState init_state)
    {
        current_state = init_state;
        current_state.Enter();
    }

    public void change_state(PlayerState _new_state)
    {
        current_state.Exit();
        current_state = _new_state;
        current_state.Enter();
    }

}
