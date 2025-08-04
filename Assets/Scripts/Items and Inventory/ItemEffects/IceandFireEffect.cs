using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
[CreateAssetMenu(fileName = "IceAndFireEffect", menuName = "Date/Item effect/IceAndFireEffect")]
public class IceandFireEffect : ItemEffect
{
    [SerializeField] private GameObject iceAndFirePrefab;
    [SerializeField] private float xVelocity;

    public override void ExecutedEffect(Transform _targetPosition)
    {
        Player player = PlayerManager.instance.player;

        bool canShoot = player.attack.combocounter == 2;

        if (canShoot)
        {
            GameObject newIceAndFire = Instantiate(iceAndFirePrefab, _targetPosition.position, player.transform.rotation);
            newIceAndFire.GetComponent<Rigidbody2D>().velocity = new Vector3(xVelocity*player.facing_direction, 0);
            Destroy(newIceAndFire,7f);
        }
    }
}
