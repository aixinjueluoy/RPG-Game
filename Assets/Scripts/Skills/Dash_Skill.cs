using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Dask_skill : Skill
{
    [Header("Dash")]
    [SerializeField] private UI_SkillTreeSlot dashUnlockButton;
    public bool dashUnlocked { get; private set; }

    [Header("Clone on Dash")]
    [SerializeField] private UI_SkillTreeSlot cloneOnDashUnlockButton;
    public bool cloneOnDashUnlocked { get; private set; }

    [Header("Clone on Arrive")]
    [SerializeField] private UI_SkillTreeSlot cloneOnArriveUnlockButton;
    public bool cloneOnArriveUnlocked { get; private set; }

    protected override void useSkill()
    {
        base.useSkill();
    }
    protected override void Start()
    {
        base.Start();
        dashUnlockButton.GetComponent<Button>().onClick.AddListener(() => UnlockDash());
        cloneOnDashUnlockButton.GetComponent<Button>().onClick.AddListener(() => UnlockCloneOnDash());
        cloneOnArriveUnlockButton.GetComponent<Button>().onClick.AddListener(() => UnlockCloneOnArrive());
    }
    protected override void UnlockSkills()
    {
        UnlockDash();
        UnlockCloneOnDash();
        UnlockCloneOnArrive();
    }
    private void UnlockDash()
    {
        if(dashUnlockButton.unlock)
            dashUnlocked = true;
    }
    private void UnlockCloneOnDash()
    {
        if(cloneOnDashUnlockButton.unlock)
            cloneOnDashUnlocked = true;
    }
    private void UnlockCloneOnArrive()
    {
        if(cloneOnArriveUnlockButton.unlock)
            cloneOnArriveUnlocked = true;
    }
    public void CloneOnDash()
    {
        if (cloneOnDashUnlocked)
            SkillManager.instance.clone.creatClone(player.transform, Vector3.zero);
    }
    public void CloneOnArrive()
    {
        if (cloneOnArriveUnlocked)
        {
            SkillManager.instance.clone.creatClone(player.transform, Vector3.zero);
        }
    }
}
