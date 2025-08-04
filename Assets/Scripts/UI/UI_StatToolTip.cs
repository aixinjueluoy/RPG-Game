using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI_StatToolTip : UI_ToolTip
{
    [SerializeField] private TextMeshProUGUI statDescription;

    private void Start()
    {
        gameObject.SetActive(false);
    }
    public void ShowStatToolTip(string _text)
    {
        gameObject.SetActive(true);

        AdjustPosition();
        statDescription.text = _text;
    }
    public void HideStatToolTip()
    {
        statDescription.text = "";
        gameObject.SetActive(false);
    }
}
