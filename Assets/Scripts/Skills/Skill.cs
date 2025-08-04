using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Skill : MonoBehaviour
{
    public float cooldown;
    public float cooldownTimer;
    protected Player player;

    protected virtual void Start()
    {
        player = PlayerManager.instance.player;
        Invoke("UnlockSkills",.1f);
    }
    protected virtual void Update()
    {
        cooldownTimer-=Time.deltaTime;
    }
    protected virtual void UnlockSkills()
    {
        Debug.Log("unlock the skills");
    }

    public virtual bool canUseSkill()
    {
        if (cooldownTimer<0)
        {
            cooldownTimer = cooldown;
            useSkill();
            return true;
        }
        player.fx.CreatPopText("CoolDown");
        return false;
    }
    protected virtual void useSkill()
    {

    }
    protected virtual Transform FindClosestTarget(Transform _checkTransform)
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(_checkTransform.position, 10);
        float closestDistance = Mathf.Infinity;//ÎÞÇî´ó
        Transform closestTarget = null;
        foreach (var hit in colliders)
        {
            if (hit.GetComponent<Enemy>() != null)
            {
                float distanceToEnemy = Vector2.Distance(_checkTransform.position, hit.transform.position);
                if (distanceToEnemy < closestDistance)
                {
                    closestDistance = distanceToEnemy;
                    closestTarget = hit.transform;
                }
            }
        }
        return closestTarget;
    }
}
