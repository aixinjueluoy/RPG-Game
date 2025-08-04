using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_InGame : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private Slider healthSlider;
    private SkillManager skills;
    [SerializeField] private Image dashCooldownImage;
    [SerializeField] private Image blackholeCooldownImage;
    [SerializeField] private Image crystalCooldownImage;
    [SerializeField] private Image ParryCooldownImage;
    [SerializeField] private Image FlaskCooldownImage;
    [SerializeField] private Image swordCooldownImage;

    [Header("Soul info")]
    [SerializeField] private TextMeshProUGUI SoulText;
    public float amountOfSoul;
    [SerializeField] private float increaseRate;
    void Start()
    {
        if (playerStats != null)
            playerStats.OnHealthChanged += UpdateHealthBar;

        skills = SkillManager.instance;
        amountOfSoul = PlayerManager.instance.GetCurrency();
    }

    void Update()
    {
        UpdateSoulUI();

        if (Input.GetKeyDown(KeyCode.LeftShift) && skills.dash.dashUnlocked)
            SetCooldownImage(dashCooldownImage);
        if (Input.GetKeyDown(KeyCode.F) && skills.crystal.unlockedCrystal)
            SetCooldownImage(crystalCooldownImage);
        if (Input.GetKeyDown(KeyCode.R) && skills.blackhole.unlockedBlackhole)
            SetCooldownImage(blackholeCooldownImage);
        if (Input.GetKeyUp(KeyCode.Mouse1) && skills.sword.unlockedSword)
            SetCooldownImage(swordCooldownImage);
        if (Input.GetKeyDown(KeyCode.Q) && skills.parry.parryUnlocked)
            SetCooldownImage(ParryCooldownImage);
        if (Input.GetKeyDown(KeyCode.Alpha1) && Inventory.instance.GetEquipment(EquipmentType.Flask) != null)
            SetCooldownImage(FlaskCooldownImage);


        UpdateCooldownImage(dashCooldownImage, skills.dash.cooldown);
        UpdateCooldownImage(crystalCooldownImage, skills.crystal.cooldown);
        UpdateCooldownImage(blackholeCooldownImage, skills.blackhole.cooldown);
        UpdateCooldownImage(swordCooldownImage, skills.sword.cooldown);
        UpdateCooldownImage(ParryCooldownImage, skills.parry.cooldown);
        UpdateCooldownImage(FlaskCooldownImage, GetFlaskCooldown());
    }

    private void UpdateSoulUI()
    {
        if (amountOfSoul < PlayerManager.instance.GetCurrency())
            amountOfSoul += Time.deltaTime * increaseRate;
        else
            amountOfSoul = PlayerManager.instance.GetCurrency();

        SoulText.text = ((int)amountOfSoul).ToString("#,#");
    }

    private void UpdateHealthBar()
    {
        healthSlider.maxValue = playerStats.GetMaxHealthValue();
        healthSlider.value = playerStats.currentHealth;
    }
    private void SetCooldownImage(Image _image)
    {
        if (_image.fillAmount <= 0)
            _image.fillAmount = 1;
    }
    private void UpdateCooldownImage(Image _image,float _skillCooldown)
    {
        if(_image.fillAmount>0)
        {
            if(_skillCooldown>0)
                _image.fillAmount -=1 / _skillCooldown * Time.deltaTime;
        }
    }
    private float GetFlaskCooldown()
    {
        if (Inventory.instance.GetEquipment(EquipmentType.Flask))
            return Inventory.instance.GetEquipment(EquipmentType.Flask).Cooldown;
        return 0;
    }
}
