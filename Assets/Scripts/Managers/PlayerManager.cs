using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour,ISaveManager
{
    public static PlayerManager instance;
    public Player player;
    public int currency;
    private void Awake()
    {
        if (instance != null)
            Destroy(instance.gameObject);
        else
            instance= this;
    }

    public bool HaveEnoughMoney(int _price)
    {
        if(currency<_price)
        {
            Debug.Log("have not enough money");
            return false;
        }
        currency -= _price;
        return true;
    }
    public int GetCurrency()
    {
        return currency;
    }

    public void LoadGame(GameDate _gameDate)
    {
        this.currency = _gameDate.currency;
    }

    public void SaveGame(ref GameDate _gameDate)
    {
        _gameDate.currency = this.currency;
    }
}
