using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Player : Entity
{
    [Header("Attack details")]
    public Vector2[] attackMovement;
    public float counterAttackDuration;
    public bool isBusy {  get; private set; }

    [Header("move info")]
    public float MOVE_SPEED;
    public float JUMP_VELOCITY;
    public float swordReturnImpact;
    private float defaultMoveSpeed;
    private float defaultJumpVelocity;

    [Header("dash info")]
    public float DASH_SPEED;
    private float defaultDashSpeed;
    public float Dash_duration;
    public float dash_direction { get; private set; }


    public SkillManager skill {  get; private set; }
    public GameObject sword { get; private set; }
    public StateMachine state_machine {  get; private set; }
    public PlayerFX fx { get; private set; }

    #region States
    public IdleState idlestate { get; private set; }
    public RunState runstate { get; private set; }
    public FallState fallstate { get; private set; }
    public JumpState jumpstate { get; private set; }
    public DashState dashstate { get; private set; }
    public WallSlide wallslide { get; private set; }
    public WallJump walljump { get; private set; }
    public Attack attack { get; private set; }
    public CounterAttackState counterAttackState { get; private set; }//反击
    public AimSwordState aimSwordState { get; private set; }
    public CatchSwordState catchSwordState { get; private set; }
    public BlackholeState blackholeState { get; private set; }
    public DeadState deadState { get; private set; }
    #endregion

    protected override void Awake()
    {
        base.Awake();
        state_machine = new StateMachine();
        idlestate = new IdleState(this,state_machine,"Idle");
        runstate=new RunState(this,state_machine,"Run");
        jumpstate = new JumpState(this, state_machine, "In_air");
        fallstate = new FallState(this, state_machine, "In_air");
        dashstate = new DashState(this, state_machine, "Dash");
        wallslide = new WallSlide(this, state_machine, "WallSlide");
        walljump = new WallJump(this, state_machine, "In_air");
        attack = new Attack(this, state_machine, "Attack");
        counterAttackState = new CounterAttackState(this, state_machine, "CounterAttack");
        aimSwordState = new AimSwordState(this, state_machine, "AimSword");
        catchSwordState = new CatchSwordState(this, state_machine, "CatchSword");
        blackholeState = new BlackholeState(this, state_machine, "In_air");
        deadState = new DeadState(this, state_machine, "Die");
    }
    protected override void Start()
    {
        base.Start();
        skill = SkillManager.instance;
        state_machine.Initialize(idlestate);
        fx = GetComponent<PlayerFX>();

        defaultMoveSpeed = MOVE_SPEED;
        defaultJumpVelocity = JUMP_VELOCITY;
        defaultDashSpeed = DASH_SPEED;
    }
    protected override void Update()
    {

        if (Time.timeScale == 0)
            return;

        base.Update();

        state_machine.current_state.Update();
        CheckDashInput();//随时可冲刺
        if (Input.GetKeyDown(KeyCode.F)&&skill.crystal.unlockedCrystal)
            skill.crystal.canUseSkill();
        if (Input.GetKeyDown(KeyCode.Alpha1))
            Inventory.instance.UsedFlask();
    }
    public override void SlowEntityBy(float _slowPercentage, float _slowDuration)
    {
        MOVE_SPEED = MOVE_SPEED * (1 - _slowPercentage);
        JUMP_VELOCITY=JUMP_VELOCITY * (1 - _slowPercentage);
        DASH_SPEED=DASH_SPEED * (1 - _slowPercentage);
        animator.speed = 1- _slowPercentage;

        Invoke("BackToDefaultSpeed", _slowDuration);
    }
    protected override void BackToDefaultSpeed()
    {
        base.BackToDefaultSpeed();
        MOVE_SPEED = defaultMoveSpeed;
        JUMP_VELOCITY= defaultJumpVelocity;
        DASH_SPEED = defaultDashSpeed;
    }
    public void ExitBlackhole()
    {
        state_machine.change_state(fallstate);
    }

    public void assignNewSword(GameObject _newSword)
    {
        sword = _newSword;
    }
    public void CatchTheSword()
    {
        state_machine.change_state(catchSwordState);
        Destroy(sword);
    }
    public IEnumerator BusyFor(float _seconds)
    {
        isBusy = true;
        yield return new WaitForSeconds(_seconds);//将这个函数暂停_second秒后继续执行
        isBusy = false;
    }
    public void AnimationTrigger() => state_machine.current_state.AnimationFinishTrigger();

    private void CheckDashInput()
    {
        if (skill.dash.dashUnlocked == false)
            return;
        if(Input.GetKeyDown(KeyCode.LeftShift)&&SkillManager.instance.dash.canUseSkill())
        {
            dash_direction = Input.GetAxisRaw("Horizontal");
            if (dash_direction == 0)
                dash_direction = facing_direction;

            state_machine.change_state(dashstate);
        }

    }
    public override void Die()
    {
        base.Die();
        state_machine.change_state(deadState);
        GetComponent<PlayerItemDrop>()?.GenerateDropItem();
    }
}
