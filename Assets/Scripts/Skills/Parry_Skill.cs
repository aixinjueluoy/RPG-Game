using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Parry_Skill : Skill
{
    [Header("Parry")]
    [SerializeField] private UI_SkillTreeSlot parryUnLockButton;
    public bool parryUnlocked { get; private set; }

    [Header("Parry Restore")]
    [SerializeField] private UI_SkillTreeSlot restoreUnlockButton;
    [Range(0, 1f)]
    [SerializeField] private float restoreHealthPercentage;
    public bool restoreUnlocked { get; private set; }

    [Header("Parry Mirage")]
    [SerializeField] private UI_SkillTreeSlot mirageUnlockButton;
    public bool mirageUnlocked { get; private set; }


    protected override void Start()
    {
        base.Start();
        parryUnLockButton.GetComponent<Button>().onClick.AddListener(() => UnlockParry());
        restoreUnlockButton.GetComponent<Button>().onClick.AddListener(() => UnlockParryRestore());
        mirageUnlockButton.GetComponent<Button>().onClick.AddListener(() => UnlockParryMirage());
    }
    protected override void UnlockSkills()
    {
        UnlockParry();
        UnlockParryRestore();
        UnlockParryMirage();
    }
    protected override void useSkill()
    {
        base.useSkill();

        if(restoreUnlocked)
        {
            int amountOfRestore = Mathf.RoundToInt(player.stats.GetMaxHealthValue() * restoreHealthPercentage);
            player.stats.IncreaseHealth(amountOfRestore);
        }
    }

    private void UnlockParry()
    {
        if (parryUnLockButton.unlock)
            parryUnlocked = true;
    }
    private void UnlockParryRestore()
    {
        if (restoreUnlockButton.unlock)
            restoreUnlocked = true;
    }
    private void UnlockParryMirage()
    {
        if (mirageUnlockButton.unlock)
            mirageUnlocked = true;
    }

    public void MakeMirageOnParry(Transform _transform)
    {
        if (mirageUnlocked)
            SkillManager.instance.clone.CreatCloneWithDelay(_transform);
    }
}
