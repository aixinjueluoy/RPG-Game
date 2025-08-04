using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimationTriggers : MonoBehaviour
{
    private Player player=>GetComponentInParent<Player>();


    private void AnimationTrigger()
    {
        player.AnimationTrigger();
    }
    private void AttackTrigger()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(player.attackChecker.position, player.attackCheckerRadius);
        foreach(var hit in colliders)
        {
            if(hit.GetComponent<Enemy>()!=null)
            {
                EnemyStats targetStats= hit.GetComponent<EnemyStats>();
                player.stats.Dodamage(targetStats);

                Inventory.instance.GetEquipment(EquipmentType.Weapon)?.Effects(hit.transform);
            }
        }
    }
    private void creatSword()
    {
        SkillManager.instance.sword.CreatSword();
    }
}
