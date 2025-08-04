using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public enum SlimeType
{
    Big,
    Middle,
    Small
}
public class Enemy_Slime : Enemy
{
    [Header("Slime Spesific")]
    [SerializeField] private SlimeType slimeType;
    [SerializeField] private GameObject slimePrefab;
    [SerializeField] private int creatSlimeAmount;
    [SerializeField] private Vector2 mincreatVelocity;
    [SerializeField] private Vector2 maxcreatVelocity;
    #region States
    public Slime_IdleState idleState { get;private set;}
    public Slime_MoveState moveState { get; private set;}
    public Slime_AttackState attackState { get; private set; }
    public Slime_BattleState battleState { get; private set; }
    public Slime_StunnedState stunnedState { get;private set; }
    public Slime_DeadState deadState { get; private set; }
    #endregion
    protected override void Awake()
    {
        base.Awake();
        idleState = new Slime_IdleState(statemachine, this, "idle", this);
        moveState = new Slime_MoveState(statemachine, this, "move", this);
        attackState = new Slime_AttackState(statemachine, this, "attack", this);
        battleState = new Slime_BattleState(statemachine, this, "move", this);
        stunnedState = new Slime_StunnedState(statemachine, this, "stunned", this);
        deadState = new Slime_DeadState(statemachine, this, "move", this);

    }
    protected override void Start()
    {
        base.Start();
        statemachine.Initialize(idleState);
        SetupDefaultFacingDir(-1);
        Debug.Log("setupdir");
    }

    protected override void Update()
    {
        base.Update();
    }
    public override bool CanBeStunned()
    {
        if (base.CanBeStunned())
        {
            statemachine.change_state(stunnedState);
            return true;
        }
        return false;
    }
    public override void Die()
    {
        base.Die();
        statemachine.change_state(deadState);
        if(slimeType!=SlimeType.Small)
        {
            CreatSlimeInDead(slimePrefab,creatSlimeAmount);
        }
    }
    private void CreatSlimeInDead(GameObject _slimePrefab,int _creatSlimeAmount)
    {
        for(int i=0;i<_creatSlimeAmount;i++)
        {
            GameObject newSlime = Instantiate(_slimePrefab, transform.position, Quaternion.identity);
            newSlime.GetComponent<Enemy_Slime>().SetupSlimeInCreat(facing_direction);
        }
    }
    public void SetupSlimeInCreat(int _facingDir)
    {
        float creatVelocity_x = Random.Range(mincreatVelocity.x, maxcreatVelocity.x);
        float creatVelocity_y = Random.Range(mincreatVelocity.y, maxcreatVelocity.y);

        isKnockback = true;

        GetComponent<Rigidbody2D>().velocity = new Vector2(creatVelocity_x*facing_direction, creatVelocity_y);
        Invoke("CanleKnockBack", 1.5f);
    }
    public void CanleKnockBack() => isKnockback = false;
}
