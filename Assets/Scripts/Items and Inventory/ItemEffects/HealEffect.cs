using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "Heal effect", menuName = "Date/Item effect/Heal Effect")]
public class HealEffect : ItemEffect
{
    [Range(0f,1f)]
    [SerializeField] private float healPercentage;
    public override void ExecutedEffect(Transform _targetPosition)
    {
        PlayerStats playerStats=PlayerManager.instance.player.GetComponent<PlayerStats>();

        float amountOfHeal = playerStats.GetMaxHealthValue() * healPercentage;
        playerStats.IncreaseHealth(Mathf.RoundToInt(amountOfHeal));

    }
}
