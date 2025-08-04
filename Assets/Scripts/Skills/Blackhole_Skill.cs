using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Blackhole_Skill : Skill
{
    [SerializeField] private UI_SkillTreeSlot unlockBlackholeButton;
    public bool unlockedBlackhole;
    [SerializeField] int amountOfAttack;
    [SerializeField] float cloneAttackCooldown;
    [Space]
    [SerializeField] GameObject blackHolePrefab;
    [SerializeField] float maxSize;
    [SerializeField] float growSpeed;
    [SerializeField] float shrinkSpeed;
    [SerializeField] float blackholeDuration;

    public Blackhole_Skill_Controller currentBlackholeController;

    protected override void Start()
    {
        base.Start();
        unlockBlackholeButton.GetComponent<Button>().onClick.AddListener(() => UnlockBlackhole());
    }
    protected override void UnlockSkills()
    {
        UnlockBlackhole();
    }
    private void UnlockBlackhole()
    {
        if (unlockBlackholeButton.unlock)
            unlockedBlackhole = true;
    }
    protected override void Update()
    {
        base.Update();
    }
    public override bool canUseSkill()
    {
        return base.canUseSkill();
    }

    protected override void useSkill()
    {
        base.useSkill();
        GameObject newBlackhole=Instantiate(blackHolePrefab,player.transform.position,Quaternion.identity);
        currentBlackholeController = newBlackhole.GetComponent<Blackhole_Skill_Controller>();
        currentBlackholeController.SetupBlackhole(maxSize,growSpeed, shrinkSpeed,amountOfAttack,cloneAttackCooldown,blackholeDuration);

    }
    public bool BlackholeFinished()
    {
        if(!currentBlackholeController)
            return false;

        if(currentBlackholeController.playerCanExitBlackhole)
        {
            currentBlackholeController = null;
            return true;
        }
        return false;
    }
    public float GetBlackholeRadius()
    {
        return maxSize / 2;
    }
}
