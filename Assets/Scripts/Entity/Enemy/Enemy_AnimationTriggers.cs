using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_AnimationTriggers : MonoBehaviour
{
    private Enemy enemy=>GetComponentInParent<Enemy>();
    private void AnimationTrigger()
    {
        enemy.AnimationFinishTrigger();
    }
    private void AttackTrigger()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(enemy.attackChecker.position, enemy.attackCheckerRadius);
        foreach(var hit in colliders)
        {
            if(hit.GetComponent<Player>()!=null)
            {
                PlayerStats targetStats = hit.GetComponent<PlayerStats>();
                enemy.stats.Dodamage(targetStats);
            }
        }
    }
    private void SpecialAttackTrigger()
    {
        enemy.SpecialAttackTrigger();
    }
    private void OpenCounterAttackWindow() => enemy.OpenCounterAttackWindow();
    private void CloseCounterAttackWindow()=> enemy.CloseCounterAttackWindow();

}
