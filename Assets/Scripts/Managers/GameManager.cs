using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour,ISaveManager
{
    public static GameManager instance;
    [SerializeField] private CheckerPoint[] checkPoints;
    private string closestCheckPointID;

    [SerializeField] private GameObject lostCurrencyPrefab;
    public float lostCurrencyAmount;
    private float lostCurrencyX;
    private float lostCurrencyY;
    private void Awake()
    {
        if (instance != null)
            Destroy(instance.gameObject);
        else
            instance = this;
    }

    private void Start()
    {
        checkPoints = FindObjectsOfType<CheckerPoint>();
    }
    public void RestartScence()
    {
        SaveManager.instance.SaveGame();
        Scene scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.name);
    }

    public void LoadGame(GameDate _gameDate)
    {
        LoadLostCurrency(_gameDate);
        LoatCheckPoints(_gameDate);
        closestCheckPointID = _gameDate.closestCheckpointID;
        PlacePlayerAtCheckPoint();
    }


    public void SaveGame(ref GameDate _gameDate)
    {
        SaveLostCurrency(_gameDate);

        _gameDate.checkPoints.Clear();
        _gameDate.closestCheckpointID = FindCloseseCheckPoint().checkpointID;
        foreach (CheckerPoint checkpoint in checkPoints)
        {
            _gameDate.checkPoints.Add(checkpoint.checkpointID, checkpoint.isActive);
        }
    }
    private void LoatCheckPoints(GameDate _gameDate)
    {
        foreach (KeyValuePair<string, bool> pair in _gameDate.checkPoints)
        {
            for (int i = 0; i < checkPoints.Length; i++)
            {
                if (checkPoints[i].checkpointID == pair.Key && pair.Value)
                {
                    checkPoints[i].ActivateCheckPoint();
                }
            }
        }
    }

    private void LoadLostCurrency(GameDate _gameDate)
    {
        lostCurrencyAmount = _gameDate.lostCurrencyAmount;
        lostCurrencyX = _gameDate.lostCurrencyX;
        lostCurrencyY = _gameDate.lostCurrencyY;
        if(lostCurrencyAmount>0)
        {
            Debug.Log("Prefab");
            GameObject lostCurrency = Instantiate(lostCurrencyPrefab, new Vector3(lostCurrencyX, lostCurrencyY), Quaternion.identity);
            lostCurrency.GetComponent<LostCurrencyController>().currency = (int)lostCurrencyAmount;
        }
        lostCurrencyAmount = 0;
    }

    private void SaveLostCurrency(GameDate _gameDate)
    {
        _gameDate.lostCurrencyAmount = lostCurrencyAmount;
        _gameDate.lostCurrencyX = PlayerManager.instance.player.transform.position.x;
        _gameDate.lostCurrencyY = PlayerManager.instance.player.transform.position.y;
    }

    private void PlacePlayerAtCheckPoint()
    {
        foreach (CheckerPoint checkpoint in checkPoints)
        {
            if (checkpoint.checkpointID == closestCheckPointID && checkpoint.isActive)
            {
                PlayerManager.instance.player.transform.position = new Vector2(checkpoint.transform.position.x, checkpoint.transform.position.y + 2);

            }
        }
    }
    private CheckerPoint FindCloseseCheckPoint()
    {
        float closedistance = Mathf.Infinity;
        CheckerPoint closestPoint = null;
        foreach (CheckerPoint checkpoint in checkPoints)
        {
            if(Vector2.Distance(checkpoint.transform.position,PlayerManager.instance.player.transform.position)<closedistance)
            {
                closedistance = Vector2.Distance(checkpoint.transform.position, PlayerManager.instance.player.transform.position);
                closestPoint = checkpoint;
            }
        }
        return closestPoint;
    }
    public void PauseGame(bool _pause)
    {
        if (_pause)
            Time.timeScale = 0;
        else
            Time.timeScale = 1;
    }
}
