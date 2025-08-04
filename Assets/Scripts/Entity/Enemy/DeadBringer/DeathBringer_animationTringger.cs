using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathBringer_animationTringger : Enemy_AnimationTriggers
{
    private Enemy_DeathBringer deathBringer => GetComponentInParent<Enemy_DeathBringer>();

    private void RePosition() => deathBringer.FindPosition();

    private void DisappearChangeTo()
    {
        if (Vector2.Distance(deathBringer.transform.position, PlayerManager.instance.player.transform.position) < deathBringer.disappearChangetoDistance)
            deathBringer.statemachine.change_state(deathBringer.battleState);
        else
            deathBringer.statemachine.change_state(deathBringer.casthandState);
    }

    private void CreatCastHand()
    {
        if (deathBringer.casthandState.CanCastHand())
        {
            deathBringer.CreatHandcast();
            deathBringer.casthandState.amountofCast--;
        }
        if (deathBringer.casthandState.amountofCast == 0)
            deathBringer.statemachine.change_state(deathBringer.battleState);
    }
}
