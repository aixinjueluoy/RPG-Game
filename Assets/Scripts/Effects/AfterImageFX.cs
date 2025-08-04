using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AfterImageFX : MonoBehaviour
{
    [SerializeField] private SpriteRenderer sr;
    private float colorloseRate;

    public void SetupAfterImage(Sprite _sprite,float _colorloseRate)
    {
        sr.sprite = _sprite;
        colorloseRate = _colorloseRate;
    }
    private void Update()
    {
        float alpha=sr.color.a- colorloseRate * Time.deltaTime;
        sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, alpha);
        if (alpha <= 0)
            Destroy(gameObject);
    }
}
