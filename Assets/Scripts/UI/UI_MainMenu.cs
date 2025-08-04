using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UI_MainMenu : MonoBehaviour
{
    [SerializeField] private string mainScene = "MainScene";
    [SerializeField] private Button continueButton;
    [SerializeField] private UI_FadeScreen fadeScreen;

    private void Start()
    {
        Invoke("BanButton",.1f);
    }

    private void BanButton()
    {
        if (SaveManager.instance.HaveSaveFile() == false)
        {
            continueButton.enabled = false;
        }
    }

    public void ContinueGame()
    {
        StartCoroutine(LoadSceneWithFadeEffect(1f));
    }
    public void NewGame()
    {
        SaveManager.instance.DeleteSaveFile();
        StartCoroutine(LoadSceneWithFadeEffect(1f));

    }
    public void ExitGame()
    {
        Application.Quit();
    }

    private IEnumerator LoadSceneWithFadeEffect(float _duration)
    {
        fadeScreen.FadeOut();

        yield return new WaitForSeconds(_duration);

        SceneManager.LoadScene(mainScene);
    }
}
