using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Crystal_Skill : Skill
{
    [SerializeField] private GameObject crystalPrefab;
    private GameObject currentcrystal;
    [SerializeField] private float crystalDuration;

    [Header("Crystal mirage")]//水晶幻象
    [SerializeField] private UI_SkillTreeSlot unlockCrystalMirageButton;
    private bool cloneInsteadOfCrystal;

    [Header("Crystal Simple")]
    [SerializeField] private UI_SkillTreeSlot unlockCrystalButton;
    public bool unlockedCrystal;

    [Header("Crystal Explode")]
    [SerializeField] private UI_SkillTreeSlot unlockCrystalExplodeButton;
    private bool canExplode;

    [Header("Crystal Moving")]
    [SerializeField] private UI_SkillTreeSlot unlockCrystalMovingButton;
    private bool canMoveToEnemy;
    [SerializeField] private float moveSpeed;

    [Header("Multi stacking crystal")]
    [SerializeField] private UI_SkillTreeSlot unlockMultiCrystalButton;
    private bool canUseMultiStacks;
    [SerializeField] private int amountOfStacks;
    [SerializeField] private float multiStackCooldown;
    [SerializeField] private float useTimeWindow;
    [SerializeField] List<GameObject> crystalList=new List<GameObject>();

    protected override void Start()
    {
        base.Start();

        unlockCrystalMirageButton.GetComponent<Button>().onClick.AddListener(() => UnlockCrystalMirage());
        unlockCrystalButton.GetComponent<Button>().onClick.AddListener(() => UnlockCrystal());
        unlockCrystalExplodeButton.GetComponent<Button>().onClick.AddListener(() => UnlockCrystalExplode());
        unlockCrystalMovingButton.GetComponent<Button>().onClick.AddListener(() => UnlockCrystalMoving());
        unlockMultiCrystalButton.GetComponent<Button>().onClick.AddListener(() => UnlockMultiCrystal());
    }
    protected override void UnlockSkills()
    {
        UnlockCrystal();
        UnlockCrystalMirage();
        UnlockCrystalExplode();
        UnlockCrystalMoving();
        UnlockMultiCrystal();
    }
    protected override void useSkill()
    {
        base.useSkill();

        if (CanUseMultiCrystal())
            return;

        if (currentcrystal == null)//创造水晶
        {
            CreatCrystal();
        }
        else//水晶换位
        {
            if (canMoveToEnemy)
                return;

            Vector2 playerPosition = player.transform.position;
            player.transform.position = currentcrystal.transform.position;
            currentcrystal.transform.position = playerPosition;

            if(cloneInsteadOfCrystal)
            {
                SkillManager.instance.clone.creatClone(currentcrystal.transform, Vector3.zero);
                Destroy(currentcrystal);
            }
            else
            {
                currentcrystal.GetComponent<Crystal_Skill_Controller>()?.CrystalFinished();
            }
        }
    }
    #region Unlock Skills
    private void UnlockCrystal()
    {
        if (unlockCrystalButton.unlock)
            unlockedCrystal = true;
    }
    private void UnlockCrystalMirage()
    {
        if (unlockCrystalMirageButton.unlock)
            cloneInsteadOfCrystal = true;
    }
    private void UnlockCrystalExplode()
    {
        if (unlockCrystalExplodeButton.unlock)
            canExplode = true;
    }
    private void UnlockCrystalMoving()
    {
        if (unlockCrystalMovingButton.unlock)
            canMoveToEnemy = true;
    }
    private void UnlockMultiCrystal()
    {
        if (unlockMultiCrystalButton.unlock)
            canUseMultiStacks = true;
    }
#endregion
    public void CreatCrystal()
    {
        currentcrystal = Instantiate(crystalPrefab, player.transform.position, Quaternion.identity);
        Crystal_Skill_Controller crystalController = currentcrystal.GetComponent<Crystal_Skill_Controller>();
        crystalController.SetupCrystal(crystalDuration, canExplode, canMoveToEnemy, moveSpeed, FindClosestTarget(currentcrystal.transform));
    }

    public void CurrentCrystalChooseRandomEnemy() => currentcrystal.GetComponent<Crystal_Skill_Controller>().ChooseRandomEnemy();

    private bool CanUseMultiCrystal()
    {
        if(canUseMultiStacks)
        {
            if(crystalList.Count > 0)
            {
                if (crystalList.Count == amountOfStacks)//满水晶释放的第一个水晶开始
                    Invoke("ResetAbility", useTimeWindow);
                GameObject crystalToSpwan = crystalList[crystalList.Count - 1];
                GameObject newCrystal=Instantiate(crystalToSpwan, player.transform.position, Quaternion.identity);
                crystalList.Remove(crystalToSpwan);
                newCrystal.GetComponent<Crystal_Skill_Controller>().SetupCrystal
                    (crystalDuration,canExplode,canMoveToEnemy,moveSpeed, FindClosestTarget(newCrystal.transform));
                if (crystalList.Count <= 0)
                {
                    cooldownTimer = multiStackCooldown;
                    RefillCrystal();
                }
                return true;
            }
        }
        return false;
    }
    private void RefillCrystal()//充填水晶
    {
        int crystalToAdd=amountOfStacks-crystalList.Count;
        for (int i = 0; i < crystalToAdd; i++)
        {
            crystalList.Add(crystalPrefab);
        }
    }
    private void ResetAbility()
    {
        if (cooldownTimer > 0)
            return;
        //cooldownTimer = multiStackCooldown;
        RefillCrystal();
    }
}
