using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI_SkillToolTip : UI_ToolTip
{
    [SerializeField] private TextMeshProUGUI skillName;
    [SerializeField] private TextMeshProUGUI skillDescription;
    [SerializeField] private TextMeshProUGUI skillPrice;
    [SerializeField] private float defaultNameFontSize;

    public void ShowSkillToolTip(string _skillName,string _skillDescription,string _skillPrice)
    {

        skillName.text = _skillName;
        skillDescription.text = _skillDescription;
        skillPrice.text = "Cost: "+_skillPrice;
        AdjustPosition();
        AdjustFontSize(skillName);

        gameObject.SetActive(true);
    }
    public void HideSkillToolTip()
    {
        skillName.fontSize = defaultNameFontSize;
        gameObject.SetActive(false);
    }
}
