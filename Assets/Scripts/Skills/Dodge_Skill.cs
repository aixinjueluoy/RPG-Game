using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Dodge_Skill : Skill
{
    [Header("Dodge")]
    [SerializeField] private UI_SkillTreeSlot unlockDodgeButton;
    public bool unlockedDodge;
    [SerializeField] private int amountOfEvasion;
    [Header("Dodge Mirage")]
    [SerializeField] private UI_SkillTreeSlot unlockDodgeMirageButton;
    public bool unlockDodgeMirage;

    protected override void Start()
    {
        base.Start();
        unlockDodgeButton.GetComponent<Button>().onClick.AddListener(() => UnlockDodge());
        unlockDodgeMirageButton.GetComponent<Button>().onClick.AddListener(() => UnlockDodgeMirage());

    }

    protected override void UnlockSkills()
    {
        UnlockDodge();
        UnlockDodgeMirage();
    }
    private void UnlockDodge()
    {
        if(unlockDodgeButton.unlock&&!unlockedDodge)
        {
            unlockedDodge = true;
            player.stats.evasion.AddModifier(amountOfEvasion);
            Inventory.instance.UpdateStatsUI();
        }
    }
    private void UnlockDodgeMirage()
    {
        if (unlockDodgeMirageButton.unlock)
            unlockDodgeMirage = true;
    }
    public void CreatMirageOnDodge()
    {
        if(unlockDodgeMirage)
            player.skill.clone.creatClone(player.transform, new Vector3(2 * player.facing_direction, 0, 0));
    }
}
