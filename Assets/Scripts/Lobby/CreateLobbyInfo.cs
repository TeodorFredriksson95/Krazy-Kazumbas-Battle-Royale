using UnityEngine;

public class CreateLobbyInfo
{
    public string LobbyName { get; private set; }
    public int AmountOfPlayers { get; private set; }
    public string GameMode { get; private set; }
    public string SelectedMap { get; private set; }
    public bool IsPrivate { get; private set; }
    public string Password { get; private set; }
    string _gameJoinCode;
    public string GameJoinCode
    {
        get
        {
           return _gameJoinCode;
        }
        set
        {
            if (_gameJoinCode != value)
            {
                _gameJoinCode = value;
            }
        }
    }

    public CreateLobbyInfo(
     string lobbyName,
     int amountOfPlayers,
     string gameMode,
     string selectedMap,
     bool isPrivate,
     string password = null,
     string gameJoinCode = null)
    {
        LobbyName = lobbyName;
        AmountOfPlayers = Mathf.Clamp(amountOfPlayers, 1, 4);
        GameMode = gameMode;
        SelectedMap = selectedMap;
        IsPrivate = isPrivate;
        Password = password;
    }
}