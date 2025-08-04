using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI : MonoBehaviour,ISaveManager
{
    [Header("End Screen")]
    [SerializeField] private UI_FadeScreen fadeScreen;
    [SerializeField] private TextMeshProUGUI deadText;
    [SerializeField] private Button restartButton;

    [SerializeField] public UI_ItemToolTip uiItemToolTip;
    [SerializeField] public UI_StatToolTip uIStatToolTip;
    [SerializeField] public UI_SkillToolTip uiSkillToolTip;
    [SerializeField] public UI_CraftWindow craftWindow;

    [Header("Menus")]
    [SerializeField] private GameObject characterMenu;
    [SerializeField] private GameObject skilltreeMenu;
    [SerializeField] private GameObject craftMenu;
    [SerializeField] private GameObject optionsMenu;
    [SerializeField] private GameObject inGameUI;

    [SerializeField] private UI_VolumeSlider[] volumeSettings;
    private void Awake()
    {
        SwitchTo(skilltreeMenu);//We need this to assign events on skillTreeSlot before on skillScript
    }
    void Start()
    {
        fadeScreen.gameObject.SetActive(true);
        SwitchToWith(inGameUI);//菜单界面
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            SwitchToWith(characterMenu);
        }
    }
    public void SwitchTo(GameObject _menu)
    {
        for(int i=0;i<transform.childCount;i++)
        {
            bool darkScreen = transform.GetChild(i).GetComponent<UI_FadeScreen>();
            if(!darkScreen)
                transform.GetChild(i).gameObject.SetActive(false);
        }
        if(_menu!=null)
        {
            AudioManager.instance.PlaySFX(7);
            _menu.SetActive(true);
            //Debug.Log(_menu.name);
        }
        if(GameManager.instance!=null)
        {
            if (_menu != inGameUI)
                GameManager.instance.PauseGame(true);
            else
                GameManager.instance.PauseGame(false);
        }
    }
    private void SwitchToWith(GameObject _menu)
    {
        if(_menu!=null&&_menu.activeSelf)//第二次按下esc键会退出菜单背包界面
        {
            _menu.SetActive(false);
            OpenInGameUI();
            return;
        }
        SwitchTo(_menu);
    }

    private void OpenInGameUI()
    {
        for(int i=0;i<transform.childCount;i++)
        {
            if (transform.GetChild(i).gameObject.activeSelf&&transform.GetChild(i).GetComponent<UI_InGame>()!=null)
                return;
        }
        SwitchTo(inGameUI);
    }
    public void SwitchOnEndScreen()
    {
        fadeScreen.FadeOut();
        StartCoroutine(EndScreenCortonure(1f));
    }
    private IEnumerator EndScreenCortonure(float _duration)
    {
        yield return new WaitForSeconds(_duration);
        deadText.gameObject.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        restartButton.gameObject.SetActive(true);

    }
    public void RestartButton() => GameManager.instance.RestartScence();

    public void LoadGame(GameDate _gameDate)
    {
        foreach(UI_VolumeSlider slider in volumeSettings)
        {
            foreach(KeyValuePair<string,float> pair in _gameDate.volumeSettings)
            {
                if (slider.parameter == pair.Key)
                    slider.LoadSlider(pair.Value);
            }
        }
    }

    public void SaveGame(ref GameDate _gameDate)
    {
        _gameDate.volumeSettings.Clear();
        foreach(UI_VolumeSlider volumeSlider in volumeSettings)
        {
            _gameDate.volumeSettings.Add(volumeSlider.parameter, volumeSlider.slider.value);
        }
    }
}
