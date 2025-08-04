using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_CraftWindow : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI itemName;
    [SerializeField] private TextMeshProUGUI itemDescription;
    [SerializeField] private Image itemIcon;
    [SerializeField] private Button craftButton;

    [SerializeField] private Image[] materialImages;

    public void SetupCraftWindow(ItemDate_Equipment _date)
    {
        craftButton.onClick.RemoveAllListeners();

        for (int i=0;i<materialImages.Length;i++)
        {
            materialImages[i].color = Color.clear;
            materialImages[i].GetComponentInChildren<TextMeshProUGUI>().color = Color.clear;
        }

        for(int i=0;i<_date.craftingMaterial.Count;i++)
        {
            if (_date.craftingMaterial.Count > materialImages.Length)
                Debug.Log("have no enough craftMaterialSlot");

            materialImages[i].color = Color.white;
            materialImages[i].sprite = _date.craftingMaterial[i].date.icon;

            TextMeshProUGUI itemText = materialImages[i].GetComponentInChildren<TextMeshProUGUI>();
            itemText.color = Color.white;
            itemText.text = _date.craftingMaterial[i].stackSize.ToString();

        }
        itemName.text = _date.itemName;
        itemDescription.text = _date.GetDescription();
        itemIcon.sprite = _date.icon;

        craftButton.onClick.AddListener(() => Inventory.instance.CanCraft(_date, _date.craftingMaterial));
    }

}
