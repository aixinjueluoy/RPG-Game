using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_SkillTreeSlot : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler,ISaveManager
{
    private UI ui;
    [SerializeField] private string skillName;
    [SerializeField] private Color skillLockedColor;
    [SerializeField] private int skillPrice;
    [TextArea]
    [SerializeField] private string skillDescription;

    public bool unlock;
    private Image skillImage;
    [SerializeField] private UI_SkillTreeSlot[] shouldUnLocked;
    [SerializeField] private UI_SkillTreeSlot[] shouldBeLocked;

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(() => UnLockSkillSlot());
        
    }
    private void OnValidate()
    {
        gameObject.name = "SkillTreeSlot-" + skillName;
    }
    private void Start()
    {
        skillImage = GetComponent<Image>();
        ui = GetComponentInParent<UI>();
        skillImage.color = skillLockedColor;

        if (unlock)
            skillImage.color = Color.white;
    }

    private void UnLockSkillSlot()
    {
        for(int i=0;i<shouldUnLocked.Length;i++)
        {
            if (shouldUnLocked[i].unlock==false)
            {
                Debug.Log("can not unlock the skill");
                return;
            }
        }
        for(int i=0;i<shouldBeLocked.Length;i++)
        {
            if (shouldBeLocked[i].unlock==true)
            {
                Debug.Log("can not unlock the skill");
                return;
            }
        }
        if (PlayerManager.instance.HaveEnoughMoney(skillPrice) == false)
            return;

        unlock = true;
        skillImage.color = Color.white;

    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        ui.uiSkillToolTip.ShowSkillToolTip(skillName, skillDescription,skillPrice.ToString());
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ui.uiSkillToolTip.HideSkillToolTip();
    }

    public void LoadGame(GameDate _gameDate)
    {
        Debug.Log("load the skill");
        if (_gameDate.skillTree.TryGetValue(skillName, out bool value))
            unlock = value;
    }

    public void SaveGame(ref GameDate _gameDate)
    {
        if (_gameDate.skillTree.TryGetValue(skillName, out bool value))
        {
            _gameDate.skillTree.Remove(skillName);
            _gameDate.skillTree.Add(skillName, unlock);
        }
        else
            _gameDate.skillTree.Add(skillName, unlock);
    }
}
