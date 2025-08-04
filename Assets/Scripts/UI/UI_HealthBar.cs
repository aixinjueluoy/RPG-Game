using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_HealthBar : MonoBehaviour
{
    private Entity entity;
    private RectTransform myTransform;
    private CharacterStats myStats;
    private Slider mySlider;
    private void Start()
    {
        entity = GetComponentInParent<Entity>();
        myTransform = GetComponent<RectTransform>();
        mySlider = GetComponentInChildren<Slider>();
        myStats=GetComponentInParent<CharacterStats>();

        entity.OnFlipped += FlipUI;
        myStats.OnHealthChanged += UpdateHealthBar;

        UpdateHealthBar();
    }


    private void UpdateHealthBar()
    {
        mySlider.maxValue = myStats.GetMaxHealthValue();
        mySlider.value = myStats.currentHealth;
    }
    private void FlipUI()
    {
        myTransform.Rotate(0, 180, 0);
    }

    private void OnDisable()
    {
        entity.OnFlipped -= FlipUI;
    }

}
