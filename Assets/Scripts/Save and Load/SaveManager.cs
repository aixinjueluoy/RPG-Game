using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.IO;

public class SaveManager : MonoBehaviour
{
    public static SaveManager instance;

    [SerializeField] private string fileName;
    [SerializeField] private bool encryptDate;
    public GameDate gameDate;
    private List<ISaveManager> iSaveManagers=new List<ISaveManager>();
    private FileDateHandler fileDateHandler;

    [ContextMenu("Delete the Save file")]
    public void DeleteSaveFile()
    {
        fileDateHandler = new FileDateHandler(Application.persistentDataPath, fileName, encryptDate);
        fileDateHandler.Delete();
    }
    private void Awake()
    {
        if (instance != null)
            Destroy(gameObject);
        else
            instance = this;
    }
    void Start()
    {
        fileDateHandler = new FileDateHandler(Application.persistentDataPath,fileName, encryptDate);

        iSaveManagers = FindAllISaveManagers();
        //for(int i=0;i<iSaveManagers.Count;i++)
        //{
        //    Debug.Log(iSaveManagers[i]);
        //}
        LoadGame();
    }

    public void NewGame()
    {
        gameDate = new GameDate();
    }
    public void LoadGame()
    {
        gameDate = fileDateHandler.Load();
        if (this.gameDate == null)
        {
            Debug.Log("Not Found Save Date");
            NewGame();
            return;
        }
        foreach(ISaveManager savemanager in iSaveManagers)
        {
            savemanager.LoadGame(gameDate);
        }

    }
    public void SaveGame()
    {
        Debug.Log("Save the Game");
        foreach(ISaveManager savemanager in iSaveManagers)
        {
            savemanager.SaveGame(ref gameDate);
        }
        fileDateHandler.Save(gameDate);
    }
    private void OnApplicationQuit()
    {
        SaveGame();
    }
    private List<ISaveManager> FindAllISaveManagers()
    {
        IEnumerable<ISaveManager> saveMaganers = FindObjectsOfType<Behaviour>().OfType<ISaveManager>();
        return new List<ISaveManager>(saveMaganers);
    }
    public bool HaveSaveFile()
    {
        if (fileDateHandler.Load() != null)
            return true;
        return false;
    }
}
