using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Clone_skill : Skill
{
    [SerializeField] private GameObject clonePrefab;
    [SerializeField] private float cloneDuration;
    private float AttackMultiplier;
    [Space]
    [Header("Clone Attack")]
    [SerializeField] private UI_SkillTreeSlot unlockCloneAttackButton;
    [SerializeField] public bool canAttack { get; private set; }
    [SerializeField] private float cloneAttackMultiplier;
    [Header("Aggressive Clone")]
    [SerializeField] private UI_SkillTreeSlot unlockCloneAggressiveButton;
    [SerializeField] public bool canApplyHitEffect;
    [SerializeField] private float aggressiveAttackMultiplier;
    [Header("Multiple Clone")]
    [SerializeField] private UI_SkillTreeSlot unlockMultiCloneButton;
    [SerializeField] private bool canDuplicateClone;
    [SerializeField] private float multiCloneAttackMultiplier;
    [SerializeField] private float chanceToDuplicate;
    [Header("Crystal instead of clone")]
    [SerializeField] private UI_SkillTreeSlot crystalInsteadButton;
    public bool crystalInsteadOfClone;

    protected override void Start()
    {
        base.Start();

        unlockCloneAttackButton.GetComponent<Button>().onClick.AddListener(() => UnlockCloneAttack());
        unlockCloneAggressiveButton.GetComponent<Button>().onClick.AddListener(() => UnlockAggressiveClone());
        unlockMultiCloneButton.GetComponent<Button>().onClick.AddListener(() => UnlockMultiClone());
        crystalInsteadButton.GetComponent<Button>().onClick.AddListener(() => UnlockCrystalInstead());

    }
    #region Unlock Clone
    protected override void UnlockSkills()
    {
        UnlockCloneAttack();
        UnlockAggressiveClone();
        UnlockMultiClone();
        UnlockCrystalInstead();
    }
    private void UnlockCloneAttack()
    {
        if(unlockCloneAttackButton.unlock)
        {
            canAttack = true;
            AttackMultiplier = cloneAttackMultiplier;
        }
    }
    private void UnlockAggressiveClone()
    {
        if(unlockCloneAggressiveButton.unlock)
        {
            canApplyHitEffect = true;
            AttackMultiplier = aggressiveAttackMultiplier;
        }
    }
    private void UnlockMultiClone()
    {
        if(unlockMultiCloneButton.unlock)
        {
            canDuplicateClone = true;
            AttackMultiplier = multiCloneAttackMultiplier;
        }
    }
    private void UnlockCrystalInstead()
    {
        if (crystalInsteadButton.unlock)
            crystalInsteadOfClone = true;
    }

    #endregion
    public void creatClone(Transform _clonePosition,Vector3 _offset)
    {
        if(crystalInsteadOfClone)
        {
            SkillManager.instance.crystal.CreatCrystal();
            return;
        }

        GameObject newclone = Instantiate(clonePrefab);
        newclone.GetComponent<Clone_Skill_Controller>()
            .SetupClone(_clonePosition, cloneDuration, canAttack,_offset,FindClosestTarget(_clonePosition),canDuplicateClone,chanceToDuplicate,AttackMultiplier);
    }


    public void CreatCloneWithDelay(Transform _enemyTransform)
    {
        StartCoroutine(CloneDelayCoroutine(_enemyTransform, new Vector3(player.facing_direction * 1.5f, 0)));
    }
    private IEnumerator CloneDelayCoroutine(Transform _transform,Vector3 _offset)
    {
        yield return new WaitForSeconds(.3f);
        creatClone(_transform, _offset);
    }
}
