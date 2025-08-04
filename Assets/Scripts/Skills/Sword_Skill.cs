using UnityEngine;
using UnityEngine.UI;

public enum SwordType
{
    Regular,//常规
    Bounce,//弹射
    Pierce,//穿透
    Spin//自旋
}
public class Sword_Skill : Skill
{
    public SwordType swordType=SwordType.Regular;
    private float defaultGravity;
    [Header("Sword info")]
    [SerializeField] private UI_SkillTreeSlot unlockSwordButton;
    public bool unlockedSword { get; private set; }
    [SerializeField] private GameObject swordPrefab;
    [SerializeField] private Vector2 launchForce;//发射速度
    [SerializeField] private float swordGravity;
    [SerializeField] private float freezeDuration;
    [SerializeField] private float returnSpeed;

    [Header("Bounce info")]
    [SerializeField] private UI_SkillTreeSlot unlockBounceSwordButton;
    [SerializeField] private int bounceAmount;//弹射次数
    [SerializeField] private float bounceGravity;
    [SerializeField] private float bounceSpeed;

    [Header("Pierce info")]
    [SerializeField] private UI_SkillTreeSlot unlockPierceSwordButton;
    [SerializeField] private int pierceAmount;
    [SerializeField] private float pierceGravity;

    [Header("Spin info")]
    [SerializeField] private UI_SkillTreeSlot unlockSpinSwordButton;
    [SerializeField] private float spinGravity;
    [SerializeField] private float maxTravelDistance =20;
    [SerializeField] private float spinDuration =2;
    [SerializeField] private float hitCoolDown=.35f;//造成伤害的间隔

    [Header("Passive skills")]
    [SerializeField] private UI_SkillTreeSlot unlockTimeStopButton;
    public bool unlockedTimeStop;
    [SerializeField] private UI_SkillTreeSlot unlockVulnerableButton;
    public bool unlockedVulnerable;

    private Vector2 finalvelocity;//带鼠标方向的速度

    [Header("Aim dots")]
    [SerializeField] private int numberOfDots;
    [SerializeField] private float spaceBetweendots;//点与点之间的间隔，可以当时间t使用
    [SerializeField] private GameObject dotPrefab;
    [SerializeField] private Transform dotsParent;//这里指的是玩家的位置

    private GameObject[] dots;

    protected override void Start()
    {
        base.Start();
        GenerateDots();
        defaultGravity = swordGravity;

        unlockSwordButton.GetComponent<Button>().onClick.AddListener(() => UnlockSword());
        unlockTimeStopButton.GetComponent<Button>().onClick.AddListener(() => UnlockTimeStop());
        unlockVulnerableButton.GetComponent<Button>().onClick.AddListener(() => UnlockVulnerable());
        unlockBounceSwordButton.GetComponent<Button>().onClick.AddListener(() => UnlockBounceSword());
        unlockPierceSwordButton.GetComponent<Button>().onClick.AddListener(() => UnlockPierceSword());
        unlockSpinSwordButton.GetComponent<Button>().onClick.AddListener(() => UnlockSpinSword());
    }
    protected override void UnlockSkills()
    {
        UnlockSword();
        UnlockBounceSword();
        UnlockPierceSword();
        UnlockSpinSword();
        UnlockTimeStop();
        UnlockVulnerable();
    }
    private void SetupGravity()
    {
        swordGravity = defaultGravity;
        if (swordType == SwordType.Bounce)
            swordGravity = bounceGravity;
        else if (swordType == SwordType.Pierce)
            swordGravity = pierceGravity;
        else if (swordType == SwordType.Spin)
            swordGravity = spinGravity;
    }

    protected override void Update()
    {
        if (Input.GetKeyUp(KeyCode.Mouse1))
            finalvelocity = new Vector2(launchForce.x * AimDirection().normalized.x, launchForce.y * AimDirection().normalized.y);//速度*归一化的方向（单位向量）

        if (Input.GetKey(KeyCode.Mouse1))
        {
            for (int i = 0; i < dots.Length; i++)
            {
                dots[i].transform.position = DotsPosition(i * spaceBetweendots);
            }
        }
    }
    public void CreatSword()
    {
        GameObject newSword = Instantiate(swordPrefab, player.transform.position, transform.rotation);
        Sword_Skill_Controller sword_Skill_Controller = newSword.GetComponent<Sword_Skill_Controller>();

        if (swordType == SwordType.Bounce)
            sword_Skill_Controller.SetupBounce(true, bounceAmount,bounceSpeed);
        else if (swordType == SwordType.Pierce)
            sword_Skill_Controller.SetupPierce(pierceAmount);
        else if (swordType == SwordType.Spin)
            sword_Skill_Controller.SetupSpin(true, maxTravelDistance, spinDuration, hitCoolDown);


        sword_Skill_Controller.SetupSword(finalvelocity, swordGravity, player,returnSpeed,freezeDuration);

        player.assignNewSword(newSword);
        DotsActive(false);//出剑的时候关闭瞄准点
    }
    #region Unlock Sword
    private void UnlockSword()
    {
        if(unlockSwordButton.unlock)
        {
            unlockedSword = true;
            swordType = SwordType.Regular;
        }
    }
    private void UnlockTimeStop()
    {
        if (unlockTimeStopButton.unlock)
            unlockedTimeStop = true;
    }
    private void UnlockVulnerable()
    {
        if (unlockVulnerableButton.unlock)
            unlockedVulnerable = true;
    }
    private void UnlockBounceSword()
    {
        if (unlockBounceSwordButton.unlock)
            swordType = SwordType.Bounce;
    }
    private void UnlockPierceSword()
    {
        if (unlockPierceSwordButton.unlock)
            swordType = SwordType.Pierce;
    }
    private void UnlockSpinSword()
    {
        if (unlockSpinSwordButton.unlock)
            swordType = SwordType.Spin;
    }

    #endregion
    #region Aim region
    private Vector2 AimDirection()//鼠标方向
    {
        Vector2 playerPosition = player.transform.position;
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 targetDir = mousePosition - playerPosition;
        return targetDir;

    }
    public void DotsActive(bool _active)
    {
        for (int i = 0; i < dots.Length; i++)
        {
            dots[i].SetActive(_active);
        }
    }

    private void GenerateDots()//将预制点Instantiate(实例化)并添加到数组里
    {
        dots = new GameObject[numberOfDots];
        for (int i = 0; i < numberOfDots; i++)
        {
            dots[i] = Instantiate(dotPrefab, player.transform.position, Quaternion.identity, dotsParent);
            dots[i].SetActive(false);
        }
    }
    private Vector2 DotsPosition(float t)
    {
        SetupGravity();
        Vector2 position = (Vector2)player.transform.position + new Vector2(
            launchForce.x * AimDirection().normalized.x,
            launchForce.y * AimDirection().normalized.y) * t + .5f * (Physics2D.gravity * swordGravity) * (t * t);//x和y方向的距离=vt+1/2*a*t*t（抛物线公式）
        //Physics2D.gravity是一个vector2类型,这个算是三个vector2类型相加
        return position;
    }
    #endregion
}
