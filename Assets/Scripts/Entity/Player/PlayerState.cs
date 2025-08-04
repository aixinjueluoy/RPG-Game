using UnityEngine;

public class PlayerState
{

    protected Player player;
    protected StateMachine statemachine;
    protected float x_input;
    protected Rigidbody2D rb;
    protected float state_timer;
    protected bool triggerCalled;

    private string state_name;


    public PlayerState(Player _player, StateMachine _statemachine, string _state_name)
    {
        this.player = _player;
        this.statemachine = _statemachine;
        this.state_name = _state_name;
    }

    public virtual void Enter()
    {
        player.animator.SetBool(this.state_name, true);
        rb = player.rb;
        triggerCalled = false;
    }

    // Update is called once per frame
    public virtual void Update()
    {
        state_timer += Time.deltaTime;
        x_input = Input.GetAxisRaw("Horizontal");
    }

    public virtual void Exit()
    {
        player.animator.SetBool(this.state_name, false);
    }

    public virtual void AnimationFinishTrigger()
    {
        triggerCalled = true;
    }
}
