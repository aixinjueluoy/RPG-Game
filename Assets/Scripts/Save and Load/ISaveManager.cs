using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ISaveManager
{
    void LoadGame(GameDate _gameDate);
    void SaveGame(ref GameDate _gameDate);

}
