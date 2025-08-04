using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class UI_StatSlot : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler
{
    private UI ui;
    [SerializeField] private string statName;
    [SerializeField] private StatType statType;
    [SerializeField] private TextMeshProUGUI statNameText;
    [SerializeField] private TextMeshProUGUI statValueText;

    [TextArea]
    [SerializeField] private string statDescription;

    private void OnValidate()
    {
        gameObject.name = "Stat - " + statName;

        if (statNameText != null)
            statNameText.text = statName;
    }
    private void Start()
    {
        ui=GetComponentInParent<UI>();
    }
    // Update is called once per frame
    void Update()
    {
        UpdateStatValueUI();
    }
    public void UpdateStatValueUI()
    {
        PlayerStats playerStat=PlayerManager.instance.player.GetComponent<PlayerStats>();

        if(playerStat!=null)
        {
            statValueText.text = playerStat.GetStat(statType).Getvalue().ToString();

            if (statType == StatType.maxHealth)
                statValueText.text = (playerStat.GetMaxHealthValue()).ToString();
            if (statType == StatType.evasion)
                statValueText.text = (playerStat.evasion.Getvalue()+playerStat.agility.Getvalue()).ToString();
            if (statType == StatType.magicResistance)
                statValueText.text = (playerStat.magicResistance.Getvalue()+playerStat.intelligence.Getvalue()*3).ToString();
            if (statType == StatType.damage)
                statValueText.text = (playerStat.damage.Getvalue()+playerStat.strength.Getvalue()).ToString();
            if (statType == StatType.critChange)
                statValueText.text = (playerStat.critChange.Getvalue()+playerStat.agility.Getvalue()).ToString();
            if (statType == StatType.critPower)
                statValueText.text = (playerStat.critPower.Getvalue()+playerStat.strength.Getvalue()).ToString();

        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        ui.uIStatToolTip.ShowStatToolTip(statDescription);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ui.uIStatToolTip.HideStatToolTip();
    }
}
