using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EntityFX : MonoBehaviour
{
    protected SpriteRenderer sr;
    [SerializeField] private GameObject popupTextPrefab;

    [Header("Flash FX")]
    [SerializeField] private Material hitFlash;
    [SerializeField] private float Flashduration;
    private Material originaMaterial;
    [Header("Hit FX")]
    [SerializeField] private GameObject HitFXPrefab;
    [SerializeField] private GameObject HitFXPrefab_Critcal;

    [Header("Ailments color")]
    [SerializeField] private Color[] igniteColor;
    [SerializeField] private Color[] chillColor;
    [SerializeField] private Color[] shockColor;

    [Header("Ailments ParticleFX")]
    [SerializeField] private ParticleSystem igniteFX;
    [SerializeField] private ParticleSystem chillFX;
    [SerializeField] private ParticleSystem shockFX;

    public virtual void Start()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        originaMaterial = sr.material;
        
    }
    public void CreatPopText(string _text)
    {
        float xOffset = Random.Range(0, 1);
        float yOffset = Random.Range(2, 3);
        Vector3 offset = new Vector3(xOffset, yOffset);
        GameObject popText = Instantiate(popupTextPrefab, transform.position + offset, Quaternion.identity);
        popText.GetComponent<TextMeshPro>().text = _text;
    }

    public void MakeTransparent(bool _transparent)
    {
        if (_transparent)
            sr.color = Color.clear;
        else sr.color = Color.white;
    }
    private IEnumerator FlashFx()
    {
        sr.material=hitFlash;
        Color currentColor=sr.color;//使受击颜色也还是白色
        sr.color=Color.white;//
        yield return new WaitForSeconds(Flashduration);
        sr.color=currentColor;//
        sr.material=originaMaterial;
    }
    private void RedColorBlink()
    {
        if(sr.color!=Color.white)
            sr.color=Color.white;
        else sr.color=Color.red;
    }
    private void CancelColorChange()
    {
        CancelInvoke();
        sr.color=Color.white;

        igniteFX.Stop();
        chillFX.Stop();
        shockFX.Stop();
    }

    public void IgniteFxFor(float _duration)
    {
        igniteFX.Play();
        InvokeRepeating("IgniteColorFx", 0, .3f);
        Invoke("CancelColorChange", _duration);
    }
    public void ChillFxFor(float _duration)
    {
        chillFX.Play();
        InvokeRepeating("ChillColorFx", 0, .3f);
        Invoke("CancelColorChange", _duration);
    }
    public void ShockFxFor(float _duration)
    {
        shockFX.Play();
        InvokeRepeating("ShockColorFx", 0, .3f);
        Invoke("CancelColorChange", _duration);
    }

    private void IgniteColorFx()
    {
        if (sr.color != igniteColor[0])
            sr.color=igniteColor[0];
        else
            sr.color=igniteColor[1];
    }
    private void ChillColorFx()
    {
        if (sr.color != chillColor[0])
            sr.color = chillColor[0];
        else
            sr.color = chillColor[1];
    }
    private void ShockColorFx()
    {
        if (sr.color != shockColor[0])
            sr.color = shockColor[0];
        else
            sr.color = shockColor[1];
    }
    public void CreatHitFX(Transform _targetTran,bool _critcal)
    {
        float xPosition = Random.Range(-.5f,.5f);
        float yPosition = Random.Range(-.5f,.5f);
        float zRotation = Random.Range(-90f, +90f);
        GameObject HitFX = HitFXPrefab;
        Vector3 finalRotation = new Vector3(0, 0, zRotation);
        if(_critcal)
        {
            HitFX = HitFXPrefab_Critcal;
            finalRotation.z = Random.Range(-45, 45);
            if (GetComponent<Entity>().facing_direction == -1)
                finalRotation.y = -180;
        }

        GameObject newHitFX = Instantiate(HitFX, _targetTran.position + new Vector3(xPosition, yPosition, 0), Quaternion.identity);
        newHitFX.transform.Rotate(finalRotation);

        Destroy(newHitFX, .5f);
    }


}
