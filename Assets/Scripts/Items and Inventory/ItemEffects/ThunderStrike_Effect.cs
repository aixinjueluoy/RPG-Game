using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ThunderEffect", menuName = "Date/Item effect/ThunderStrikeEffect")]
public class ThunderStrike_Effect :ItemEffect
{
    [SerializeField] private GameObject thunderStrikePrefab;
    public override void ExecutedEffect(Transform _targetPosition)
    {
        GameObject newThunderStrikeEffect=Instantiate(thunderStrikePrefab,_targetPosition.position,Quaternion.identity);

        Destroy(newThunderStrikeEffect,1f);
    }
}
