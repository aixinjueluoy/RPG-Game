using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI_ItemToolTip : UI_ToolTip
{
    [SerializeField] private TextMeshProUGUI itemNameText;
    [SerializeField] private TextMeshProUGUI itemTypeText;
    [SerializeField] private TextMeshProUGUI itemDescription;
    [SerializeField] private float defaultNameSize;

    void Start()
    {
        gameObject.SetActive(false);
    }
    void Update()
    {
        
    }
    public void ShowToolTip(ItemDate_Equipment _equipment)
    {
        if (_equipment == null)
            return;
        itemNameText.text = _equipment.itemName;
        itemTypeText.text = _equipment.equipmentType.ToString();
        itemDescription.text = _equipment.GetDescription();
        AdjustPosition();
        AdjustFontSize(itemNameText);

            gameObject.SetActive(true);
    }

    public void HideToolTip()
    {
        itemNameText.fontSize = defaultNameSize;
        gameObject.SetActive(false);
    }
}
