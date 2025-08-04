using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class ThunderStrike_Controller : MonoBehaviour
{
    [SerializeField] private CharacterStats targetStats;
    [SerializeField] private float moveSpeed;
    private Animator anim;
    private bool isTrigger;
    private int strikeDamage;

    public void SetupStrike(int _strikeDamage,CharacterStats _targetStats)
    {
        this.strikeDamage = _strikeDamage;
        this.targetStats = _targetStats;
    }
    private void Start()
    {
        anim = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        if (isTrigger)
            return;

        transform.position = Vector2.MoveTowards(transform.position, targetStats.transform.position, moveSpeed * Time.deltaTime);
        transform.right = transform.position- targetStats.transform.position;
        if (Vector2.Distance(transform.position,targetStats.transform.position)<.1f)
        {
            anim.transform.localPosition = new Vector3(0, .5f);
            transform.localRotation= Quaternion.identity;
            anim.transform.localRotation = Quaternion.identity;
            transform.localScale = new Vector3(3, 3);

            anim.SetTrigger("Hit");
            isTrigger = true;
            Invoke("DamageAndDestorySelf", .2f);
        }
    }

    private void DamageAndDestorySelf()
    {
        targetStats.ApplyShock();
        targetStats.TakeDamage(strikeDamage);
        Destroy(gameObject, .2f);
    }

}
