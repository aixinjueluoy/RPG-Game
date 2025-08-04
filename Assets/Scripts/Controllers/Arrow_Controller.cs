using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Arrow_Controller : MonoBehaviour
{
    [SerializeField] private string targetLayer = "Player";
    [SerializeField] private bool canMove;
    [SerializeField] private Rigidbody2D rb;
    private CharacterStats ownerStats;
    private int damage;
    private float xvelocity;

    private bool bounced;//是否被玩家弹反
    void Update()
    {
        if (canMove)
            rb.velocity = new Vector2(xvelocity, 0);
    }
    public void SetupArrow(CharacterStats _ownerStats,int _arrowSpeed)
    {
        ownerStats = _ownerStats;
        damage = ownerStats.damage.Getvalue();
        xvelocity = _arrowSpeed;
        if (xvelocity < 0)
            FlipArrow();
    }
    private void FlipArrow()
    {
        transform.Rotate(0, 180, 0);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer(targetLayer))
        {
            //collision.GetComponent<CharacterStats>().TakeDamage(damage);
            //collision.GetComponent<Entity>().SetupKnockbackDir(transform);
            ownerStats.Dodamage(collision.GetComponent<CharacterStats>());
            StuckInto(collision);
        }
        else if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            StuckInto(collision);
            GetComponent<SpriteRenderer>().sortingLayerName = "Ground";

        }
    }
    private void StuckInto(Collider2D _collision)
    {
        GetComponentInChildren<ParticleSystem>().Stop();
        GetComponent<CapsuleCollider2D>().enabled = false;
        canMove = false;
        rb.constraints = RigidbodyConstraints2D.FreezeAll;
        rb.isKinematic = true;
        transform.parent = _collision.transform;

        Destroy(gameObject, Random.Range(5, 7));
    }
    public void BounceTheArrow()
    {
        if (bounced)
            return;
        xvelocity = xvelocity * -1;
        bounced = true;
        transform.Rotate(0, 180, 0);
        targetLayer = "Enemy";

    }
}
