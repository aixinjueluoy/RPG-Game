using System.Collections;
using System.Collections.Generic;
using UnityEngine;



[CreateAssetMenu(fileName = "Buff effect", menuName = "Date/Item effect/Buff Effect")]
public class BuffEffect : ItemEffect
{
    private PlayerStats playerStats;
    [SerializeField] private int amountOfBuff;
    [SerializeField] private float buffDuration;
    [SerializeField] private StatType buffType;

    public override void ExecutedEffect(Transform _targetPosition)
    {
        playerStats=PlayerManager.instance.player.GetComponent<PlayerStats>();

        playerStats.IncreaseStatBy(amountOfBuff, buffDuration, playerStats.GetStat(buffType));
    }

}
