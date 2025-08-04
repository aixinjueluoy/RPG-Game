using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Blackhole_Skill_Controller : MonoBehaviour
{
    [SerializeField] private GameObject hotKeyPrefab;
    [SerializeField] private List<KeyCode> keyCodeList;
    public bool playerCanExitBlackhole = false;

    private float maxSize;
    private float growSpeed;
    private float shrinkSpeed;
    private bool canGrow=true;
    private bool canShrink;
    private float blackTimer;
    private bool canCreatHotKey = true;
    private bool cloneAttackRelease;//R¼üËÉ¿ª
    private int amountOfAttack=4;
    private float cloneAttackCooldown=.3f;
    private float cloneAttackTimer;
    private List<GameObject> createdHotKey=new List<GameObject>();

    private List<Transform> targets=new List<Transform>();//enemiesTransform

    private bool playerCanDisapear=true;

    public void SetupBlackhole(float _maxSize,float _growSpeed,float _shrinkSpeed,int _amountOfAttack,float _cloneAttackCooldown,float _blackholeDuration)
    {
        maxSize = _maxSize;
        growSpeed = _growSpeed;
        shrinkSpeed = _shrinkSpeed;
        amountOfAttack = _amountOfAttack;
        cloneAttackCooldown = _cloneAttackCooldown;
        blackTimer = _blackholeDuration;

        if (SkillManager.instance.clone.crystalInsteadOfClone)
            playerCanDisapear = false;
    }

    private void Update()
    {
        cloneAttackTimer -= Time.deltaTime;
        blackTimer -= Time.deltaTime;
        if(blackTimer<=0)
        {
            blackTimer = Mathf.Infinity;
            if (targets.Count > 0)
                ReleaseCloneAttack();
            else
                BlackholeFinished();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            ReleaseCloneAttack();
        }
        CloneAttackLogic();

        if (canGrow && !canShrink)
        {
            transform.localScale = Vector2.Lerp(transform.localScale, new Vector2(maxSize, maxSize), growSpeed * Time.deltaTime);
        }
        if (canShrink)
        {
            transform.localScale = Vector2.Lerp(transform.localScale, new Vector2(-1, -1), shrinkSpeed * Time.deltaTime);
            if (transform.localScale.x < 0)
                Destroy(gameObject);
        }
    }

    private void ReleaseCloneAttack()
    {
        if (targets.Count <= 0)
            return;

        if(playerCanDisapear)
        {
            playerCanDisapear = false;
            PlayerManager.instance.player.fx.MakeTransparent(true);
        }
        canCreatHotKey = false;
        DestoryHotKey();
        cloneAttackRelease = true;
    }

    private void CloneAttackLogic()
    {
        if (cloneAttackTimer <= 0 && cloneAttackRelease&&amountOfAttack>0)
        {
            cloneAttackTimer = cloneAttackCooldown;

            int randomIndex = Random.Range(0, targets.Count);

            float xOffset = Random.Range(0, 100) > 50 ? 2 : -2;
            if(SkillManager.instance.clone.crystalInsteadOfClone)
            {
                SkillManager.instance.crystal.CreatCrystal();
                SkillManager.instance.crystal.CurrentCrystalChooseRandomEnemy();
            }
            else
            {
                SkillManager.instance.clone.creatClone(targets[randomIndex], new Vector3(xOffset, 0));
            }
            amountOfAttack--;

            if (amountOfAttack <= 0)
            {
                Invoke("BlackholeFinished", .6f);
            }
        }
    }

    private void BlackholeFinished()
    {
        DestoryHotKey();
        playerCanExitBlackhole = true;
        canShrink = true;
        cloneAttackRelease = false;
    }

    private void DestoryHotKey()
    {
        if (createdHotKey.Count <= 0)
            return;
        for (int i = 0; i < createdHotKey.Count; i++)
        {
            Destroy(createdHotKey[i]);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.GetComponent<Enemy>()!=null)
        {
            collision.GetComponent<Enemy>().FreezeTime(true);
            CreatHotKey(collision);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.GetComponent<Enemy>()!=null)
            collision.GetComponent<Enemy>().FreezeTime(false);
    }
    private void CreatHotKey(Collider2D collision)
    {
        if(keyCodeList.Count<=0)
        {
            Debug.LogWarning("not enough hotkey in keylist");
            return;
        }
        if(!canCreatHotKey)
            return;

        GameObject newHotKey = Instantiate(hotKeyPrefab, collision.transform.position + new Vector3(0, 2), Quaternion.identity);
        createdHotKey.Add(newHotKey);
        KeyCode chosenKey = keyCodeList[Random.Range(0, keyCodeList.Count)];
        keyCodeList.Remove(chosenKey);

        Blackhole_HotKey_Controller hotKey_controller = newHotKey.GetComponent<Blackhole_HotKey_Controller>();
        hotKey_controller.SetupHotKey(chosenKey, collision.transform, this);
    }

    public void AddEnemyToList(Transform _enemyTransform)=>targets.Add(_enemyTransform);
}
