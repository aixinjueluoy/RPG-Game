using Cinemachine;
using UnityEngine;

public class PlayerFX : EntityFX
{
    [Header("AfterImageFX")]
    [SerializeField] private GameObject afterImagePrefab;
    [SerializeField] private float colorloseRate;
    [SerializeField] private float afterImageCooldown;
    [SerializeField] private float afterImageTimer;
    [Header("Screen Shake")]
    private CinemachineImpulseSource cinemachine;
    [SerializeField] private float shakemultiplier;
    [SerializeField] public Vector3 catchswordImpactShake;
    [SerializeField] public Vector3 takehighDamageShake;
    [Space]
    [SerializeField] private ParticleSystem dustParticle;
    public override void Start()
    {
        base.Start();
        cinemachine = GetComponent<CinemachineImpulseSource>();
    }

    // Update is called once per frame
    void Update()
    {
        afterImageTimer -= Time.deltaTime;
    }
    public void CreatAfterImage()
    {
        if (afterImageTimer < 0)
        {
            afterImageTimer = afterImageCooldown;
            GameObject afterImage = Instantiate(afterImagePrefab, transform.position, transform.rotation);
            afterImage.GetComponent<AfterImageFX>().SetupAfterImage(sr.sprite, colorloseRate);
        }
    }
    public void ScreenShake(Vector3 _shakePower)
    {
        cinemachine.m_DefaultVelocity = new Vector3(_shakePower.x * PlayerManager.instance.player.facing_direction, _shakePower.y) * shakemultiplier;
        cinemachine.GenerateImpulse();
    }
    public void CreatDustFX()
    {
        if (dustParticle != null)
        {
            dustParticle.Play();
            if (dustParticle.isPlaying)
                Debug.Log("isplaying");
        }
    }
}
