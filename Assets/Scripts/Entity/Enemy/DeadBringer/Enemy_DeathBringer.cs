using System.Collections;
using System.Collections.Generic;
using System.Xml;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;

public class Enemy_DeathBringer : Enemy
{
    private Player player;
    [Header("DeathBringer specific")]
    [SerializeField] private BoxCollider2D area;
    [SerializeField] private Vector2 surroundChecksize;
    public float disappearChangetoDistance;
    public int defaultchanceToDisappear;
    public int amountofCast;
    [SerializeField] private GameObject handCastPrefab;
    public float casthandCooldown;
    [SerializeField] private Vector2 handcastOffset;
    #region States
    public DeathBringer_IdleState idleState { get; private set; }
    public DeathBringer_MoveState moveState { get; private set; }
    public DeathBringer_AttackState attackState { get;private set; }
    public DeathBringer_BattleState battleState { get; private set; }
    public DeathBringer_DisappearState disappearState { get;private set; }
    public DeathBringer_CasthandState casthandState { get;private set; }
    public DeathBringer_DeadState deadState { get;private set; }
    #endregion

    protected override void Awake()
    {
        base.Awake();
        idleState = new DeathBringer_IdleState(statemachine, this, "idle", this);
        moveState = new DeathBringer_MoveState(statemachine, this, "move", this);
        attackState = new DeathBringer_AttackState(statemachine, this, "attack", this);
        battleState = new DeathBringer_BattleState(statemachine, this, "move", this);
        disappearState = new DeathBringer_DisappearState(statemachine, this, "disappear", this);
        casthandState = new DeathBringer_CasthandState(statemachine, this, "casthand", this);
        deadState = new DeathBringer_DeadState(statemachine, this, "idle", this);
    }
    protected override void Start()
    {
        base.Start();
        player = PlayerManager.instance.player;
        statemachine.Initialize(idleState);
        SetupDefaultFacingDir(-1);
    }

    protected override void Update()
    {
        base.Update();

    }
    public override void Die()
    {
        base.Die();
        statemachine.change_state(deadState);
    }
    public void FindPosition()
    {
        float x = Random.Range(area.bounds.min.x + 3, area.bounds.max.x - 3);
        float y = Random.Range(area.bounds.min.y + 3, area.bounds.max.y - 3);
        transform.position = new Vector3(x, y);
        transform.position = new Vector3(transform.position.x, transform.position.y - GroundBelow().distance + cd.size.y / 2);
        if (!GroundBelow()||SomethingIsAround())
        {
            Debug.Log("dont find area");
            FindPosition();
        }
    }
    private RaycastHit2D GroundBelow() => Physics2D.Raycast(transform.position, Vector2.down, 100, what_is_ground);
    private bool SomethingIsAround() => Physics2D.BoxCast(transform.position, surroundChecksize, 0, Vector2.zero, 0, what_is_ground);

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
        Gizmos.DrawLine(transform.position, new Vector3(transform.position.x, transform.position.y - GroundBelow().distance));
        Gizmos.DrawWireCube(transform.position, surroundChecksize);
    }
    public void CreatHandcast()
    {
        GameObject newCasthand = Instantiate(handCastPrefab, player.transform.position, Quaternion.identity);
        if (player.rb.velocity.x == 0)
            handcastOffset.x = 0;
        newCasthand.transform.position = new Vector3(newCasthand.transform.position.x + handcastOffset.x * player.facing_direction, newCasthand.transform.position.y + handcastOffset.y);
        newCasthand.GetComponentInChildren<CastHand_Controller>().SetupCastHand(stats);
    }
}
