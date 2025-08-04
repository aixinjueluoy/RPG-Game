using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI_ToolTip : MonoBehaviour
{
    [SerializeField] protected float xLimit=940;
    [SerializeField] protected float yLimit=540;
    [SerializeField] protected float xOffset;
    [SerializeField] protected float yOffset;

    protected void AdjustPosition()
    {
        Vector2 mousePosition = Input.mousePosition;
        float newXOffset = 0;
        float newYOffset = 0;
        if (mousePosition.x < xLimit)
            newXOffset = xOffset;
        else
            newXOffset = -xOffset;
        if (mousePosition.y < yLimit)
            newYOffset = yOffset;
        else
            newYOffset = -yOffset;
        transform.position = new Vector2(mousePosition.x + newXOffset, mousePosition.y + newYOffset);
    }
    protected void AdjustFontSize(TextMeshProUGUI _text)
    {
        if (_text.text.Length > 12)
            _text.fontSize = _text.fontSize * .8f;
    }
}
