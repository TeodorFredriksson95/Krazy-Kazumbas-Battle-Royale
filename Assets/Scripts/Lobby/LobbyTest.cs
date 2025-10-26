using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
using IngameDebugConsole;
using UnityEngine;


public class LobbyTest : MonoBehaviour
{

    private int m_iPlayersInLobby;

    private float m_heartBeat = 15f;
    private string m_PlayerName;


    private Lobby m_HostLobby;
    private Lobby m_JoinedLobby;

    float lobbyUpdateTimer;

    ConcurrentQueue<string> createdLobbyIds = new ConcurrentQueue<string>();

    private async void Start()
    {
        // Add custom type to command types
        //DebugLogConsole.AddCustomParameterType(typeof(Lobby), ParseLobby);


        //DebugLogConsole.AddCommand<bool, string>("createlobby", "Creates a lobby", CreateLobby);
        DebugLogConsole.AddCommand<string>("joinlobbywithcode", "Joins a lobby by using a code", JoinLobbyWithCode);
        DebugLogConsole.AddCommand("quickjoin", "Quick Join the first available lobby based on filters and options", QuickJoin);
        DebugLogConsole.AddCommand("leavelobby", "Leave the current lobby", LeaveLobby);
        DebugLogConsole.AddCommand<int>("kickplayer", "Kick the selected player based on player id", KickPlayer);
        DebugLogConsole.AddCommand<int>("migratehost", "Change the host of the lobby to the selected player", MigrateHost);
        DebugLogConsole.AddCommand("deletelobby", "Delete the lobby. Current members will leave the lobby instance", DeleteLobby);
        DebugLogConsole.AddCommand("listlobbies", "Lists all publicly available lobbies", ListLobbies);
        DebugLogConsole.AddCommand<string>("updatelobbygm", "Updates the Game Mode for the current lobby", UpdateLobbyGameMode);
        DebugLogConsole.AddCommand<string>("updatelobbymap", "Updates the Map for the current lobby", UpdateLobbyMap);
        DebugLogConsole.AddCommand<string>("updatethisplayername", "Updates the name of the player who owns the command", UpdatePlayerName);
        DebugLogConsole.AddCommand("loglobbyinfo", "Logs the current lobby info - players, map, game mode", LogLobbyInfoCommand);


        // Example of custom command
        //DebugLogConsole.AddCommand<Lobby>("printlobbymembers", "Print the info of all lobby members", PrintLobbyPlayers);

        m_PlayerName = "Teolish" + Random.Range(10, 99);

        await UnityServices.InitializeAsync();
        Debug.Log("Services Initialized");
        AuthenticationService.Instance.SignedIn += () =>
        {
            Debug.Log("Signed in player " + AuthenticationService.Instance.PlayerId);
        };

        AuthenticationService.Instance.ClearSessionToken(); // Clear the cached token. Otherwise builds get the same ID, which causes all kinds of errors.
        await AuthenticationService.Instance.SignInAnonymouslyAsync(); // Can also authenticate using Steam accounts, Xbox, etc.

        Debug.Log("PlayerName: " + m_PlayerName);
    }

    // Parse Lobby as a custom type in order to use the type in a custom type command.
    //private static bool ParseLobby(string input, out object output)
    //{
    //    // Split the input
    //    // This will turn ('John Doe' 18) into 2 strings: "John Doe" (without quotes) and "18" (without quotes)
    //    List<string> inputSplit = new List<string>(2);
    //    DebugLogConsole.FetchArgumentsFromCommand(input, inputSplit);

    //    // We need 2 parameters: Name and Age
    //    if (inputSplit.Count != 2)
    //    {
    //        output = null;
    //        return false;
    //    }

    //    // Try parsing the age
    //    object age;
    //    if (!DebugLogConsole.ParseInt(inputSplit[1], out age))
    //    {
    //        output = null;
    //        return false;
    //    }

    //    // Create the resulting object and assign it to output
    //    output = new Lobby();

    //    // Successfully parsed!
    //    return true;
    //}


    private void Update()
    {
        HandleLobbyPollForUpdates();
    }


    public async void CreateLobby(CreateLobbyInfo lobbyInfo)
    {
        try
        {
            CreateLobbyOptions options = new CreateLobbyOptions
            {
                IsPrivate = lobbyInfo.IsPrivate,
                Player = GetPlayer(),
                Data = new Dictionary<string, DataObject>
                {
                    {"GameMode", new DataObject(DataObject.VisibilityOptions.Public, lobbyInfo.GameMode) },
                    {"Map", new DataObject(DataObject.VisibilityOptions.Public, lobbyInfo.SelectedMap) }
                }
            };


            m_HostLobby = await LobbyService.Instance.CreateLobbyAsync(lobbyInfo.LobbyName, lobbyInfo.AmountOfPlayers, options);
            m_JoinedLobby = m_HostLobby;

            RuntimeUI.Instance.AddLobbyRow(new JoinLobbyData
            {
                LobbyName = lobbyInfo.LobbyName,
                Map = options.Data["Map"].Value,
                Mode = options.Data["GameMode"].Value,
                Players = "1/" + lobbyInfo.AmountOfPlayers
            });

            PrintLobbyPlayers(m_HostLobby);

            StartCoroutine(HeartBeatLobbyCoroutine());


            Debug.Log("Created Lobby! " + m_HostLobby.Name + " ." + " Max players allowed: " + m_HostLobby.MaxPlayers + ". Lobby is: " + (lobbyInfo.IsPrivate ? "Private" : "Public") + ". LobbyCode: " + m_HostLobby.LobbyCode);
            Debug.Log("Create lobby is private: " + options.IsPrivate);
        }
        catch (LobbyServiceException e)
        {
            Debug.Log(e);
            DiskLogger.Log("Created Lobby: " + m_HostLobby.Name);
            DiskLogger.LogWarning("QuickJoin returned 404");
            DiskLogger.LogError("Player list incomplete", e.StackTrace);
        }
    }

    IEnumerator HeartBeatLobbyCoroutine()
    {
        if (m_HostLobby != null)
        {
            var delay = new WaitForSeconds(m_heartBeat);
            while (true)
            {
                LobbyService.Instance.SendHeartbeatPingAsync(m_HostLobby.Id);
                yield return delay;
            }
        }
    }


    public async void ListLobbies()
    {
        try
        {
            QueryLobbiesOptions queryOptions = new QueryLobbiesOptions
            {
                Count = 25,
                Filters = new List<QueryFilter>
                {
                    new QueryFilter(QueryFilter.FieldOptions.AvailableSlots, "0", QueryFilter.OpOptions.GT)
                },
                Order = new List<QueryOrder>
                {
                    new QueryOrder(false, QueryOrder.FieldOptions.Created)
                }
            };

            QueryResponse response = await LobbyService.Instance.QueryLobbiesAsync(queryOptions);

            Debug.Log("Lobbies found: " + response.Results.Count);

            foreach (var item in response.Results)
            {
                Debug.Log("Lobby name: " + item.Name + ". Max Players: " + item.MaxPlayers + ". GameMode: " + item.Data["GameMode"].Value);
            }
        }
        catch (LobbyServiceException e)
        {
            Debug.Log(e);
        }
    }

    public async void JoinLobbyWithCode(string code)
    {
        try
        {
            JoinLobbyByCodeOptions joinLobbyByCodeOptions = new JoinLobbyByCodeOptions
            {
                Player = GetPlayer()
            };

            Lobby joinedLobby = await LobbyService.Instance.JoinLobbyByCodeAsync(code, joinLobbyByCodeOptions);

            m_JoinedLobby = joinedLobby;


            PrintLobbyPlayers(joinedLobby);

            Debug.Log("Joined lobby with code: " + code);
        }
        catch (LobbyServiceException e)
        {
            Debug.Log(e);
            DiskLogger.LogWarning("QuickJoin returned 404");
            DiskLogger.LogError("Player list incomplete", e.StackTrace);
        }
    }

    public async void QuickJoin()
    {
        try
        {
            QuickJoinLobbyOptions options = new QuickJoinLobbyOptions
            {
                Player = GetPlayer()
            };

            Lobby joinedLobby = await LobbyService.Instance.QuickJoinLobbyAsync(options);

            m_JoinedLobby = joinedLobby;

            Debug.Log("Joined lobby via Quick Join");
            PrintLobbyPlayers(joinedLobby);
        }
        catch (LobbyServiceException e)
        {
            if (e.Reason == LobbyExceptionReason.LobbyNotFound)
            {
                Debug.LogWarning("No public lobbies available to Quick Join.");
            }
            else
            {
                Debug.LogException(e);
                DiskLogger.LogWarning("QuickJoin returned 404");
                DiskLogger.LogError("Player list incomplete", e.StackTrace);
            }
        }
    }

    private async void HandleLobbyPollForUpdates()
    {
        if (m_JoinedLobby != null)
        {
            lobbyUpdateTimer -= Time.deltaTime;
            if (lobbyUpdateTimer < 0f)
            {
                float lobbyUpdateTimerMax = 2f;
                lobbyUpdateTimer = lobbyUpdateTimerMax;

                try
                {
                    Lobby updatedLobby = await LobbyService.Instance.GetLobbyAsync(m_JoinedLobby.Id);

                    if (updatedLobby != null)
                    {
                        m_JoinedLobby = updatedLobby;


                        if (m_iPlayersInLobby < m_JoinedLobby.Players.Count)
                        {
                            m_iPlayersInLobby = m_JoinedLobby.Players.Count;
                            Debug.Log($"Lobby updated: {m_JoinedLobby.Players.Count} players");
                        }

                    }
                }
                catch (LobbyServiceException e)
                {
                    Debug.Log(e);
                }

            }
        }
    }


    public void PrintJoinedPlayers()
    {
        PrintLobbyPlayers(m_JoinedLobby);
    }

    private void LogLobbyInfoCommand()
    {
        if (m_JoinedLobby != null)
        {
            PrintLobbyPlayers(m_JoinedLobby);
        }
        else
        {
            Debug.Log("Not currently in a lobby");
        }
    }


    private void PrintLobbyPlayers(Lobby lobby)
    {
        Debug.Log("Players in Lobby: " + lobby.Name + ". Game Mode: " + lobby.Data["GameMode"].Value + ". Map: " + lobby.Data["Map"].Value);
        foreach (Player player in lobby.Players)
        {
            Debug.Log("Player ID: " + player.Id + ". Player name: " + player.Data["PlayerName"].Value);
        }
    }

    private Player GetPlayer()
    {
        return new Player
        {
            Data = new Dictionary<string, PlayerDataObject>
            {
                {"PlayerName", new PlayerDataObject(PlayerDataObject.VisibilityOptions.Member, m_PlayerName) }
            }
        };
    }
    public async void UpdateLobbyGameMode(string gameMode)
    {
        try
        {

            m_HostLobby = await LobbyService.Instance.UpdateLobbyAsync(m_HostLobby.Id, new UpdateLobbyOptions
            {
                Data = new Dictionary<string, DataObject>
            {
                {"GameMode", new DataObject(DataObject.VisibilityOptions.Public, gameMode) }
            }
            });

            m_JoinedLobby = m_HostLobby;

            PrintLobbyPlayers(m_HostLobby);

        }
        catch (LobbyServiceException e)
        {
            Debug.Log(e);
        }
    }

    private async void UpdateLobbyMap(string map)
    {
        try
        {
            m_HostLobby = await LobbyService.Instance.UpdateLobbyAsync(m_HostLobby.Id, new UpdateLobbyOptions
            {
                Data = new Dictionary<string, DataObject>
                {
                    {"Map", new DataObject(DataObject.VisibilityOptions.Public, map) }
                }
            });

            m_JoinedLobby = m_HostLobby;

            PrintLobbyPlayers(m_HostLobby);

        }catch (LobbyServiceException e)
        {
            Debug.Log(e);
        }
    }

    public async void UpdatePlayerName(string newPlayerName)
    {
        try
        {
            m_PlayerName = newPlayerName;
            await LobbyService.Instance.UpdatePlayerAsync(m_JoinedLobby.Id, AuthenticationService.Instance.PlayerId, new UpdatePlayerOptions
            {
                Data = new Dictionary<string, PlayerDataObject>
            {
                {"PlayerName", new PlayerDataObject(PlayerDataObject.VisibilityOptions.Member, m_PlayerName) }
            }
            });
        }
        catch (LobbyServiceException e)
        {
            Debug.Log(e);
        }
    }

    public async void LeaveLobby()
    {
        try
        {
            await LobbyService.Instance.RemovePlayerAsync(m_JoinedLobby.Id, AuthenticationService.Instance.PlayerId);
        }
        catch (LobbyServiceException e)
        {
            Debug.Log(e);
        }
    }

    public async void KickPlayer(int id)
    {
        try
        {
            await LobbyService.Instance.RemovePlayerAsync(m_JoinedLobby.Id, m_JoinedLobby.Players[id].Id);
        }
        catch (LobbyServiceException e)
        {
            Debug.Log(e);
        }
    }

    public async void MigrateHost(int id)
    {
        try
        {

            m_HostLobby = await LobbyService.Instance.UpdateLobbyAsync(m_HostLobby.Id, new UpdateLobbyOptions
            {
                HostId = m_JoinedLobby.Players[id].Id
            });

            m_JoinedLobby = m_HostLobby;

            PrintLobbyPlayers(m_HostLobby);

        }
        catch (LobbyServiceException e)
        {
            Debug.Log(e);
        }
    }

    public async void DeleteLobby()
    {
        try
        {
            await LobbyService.Instance.DeleteLobbyAsync(m_JoinedLobby.Id);

            m_JoinedLobby = null;
            m_HostLobby = null;
        }
        catch (LobbyServiceException e)
        {
            Debug.Log(e);
        }
    }

    private void OnApplicationQuit()
    {
        while (createdLobbyIds.TryDequeue(out var lobbyID))
        {
            LobbyService.Instance.DeleteLobbyAsync(lobbyID); // Feels like i should probably Enqueue lobbies to createdLobbyIds when a lobby is created?
        }

    }

}
