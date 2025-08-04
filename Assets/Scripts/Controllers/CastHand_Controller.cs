using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CastHand_Controller : MonoBehaviour
{
    private CharacterStats myStats;
    [SerializeField] private Vector2 castSize;
    [SerializeField] private Vector3 castOffset;


    public void SetupCastHand(CharacterStats _Stats)
    {
        myStats = _Stats;
    }
    private void CastHandDamageEvent()
    {
        Collider2D[] colliders = Physics2D.OverlapBoxAll(transform.position + castOffset, castSize,0);
        foreach (var hit in colliders)
        {
            if (hit.GetComponent<Player>() != null)
            {
                hit.GetComponent<Entity>().SetupKnockbackDir(transform);
                PlayerStats targetStats = hit.GetComponent<PlayerStats>();
                myStats.DoMagicDamage(targetStats);

            }
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position+castOffset, castSize);
    }
    private void DestoryMyself()
    {
        Destroy(GetComponentInParent<Image>().gameObject);
    }
}
