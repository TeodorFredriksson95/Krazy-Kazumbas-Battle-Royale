using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class DebugController : MonoBehaviour
{
    [SerializeField] LobbyTest lobbyManager;
    InputAction m_ToggleDebug;
    InputAction m_EnterText;

    string input;
    bool showConsole;
    bool showHelpCommands;

    public DebugCommand QUICKJOIN;
    public static DebugCommand HELP;
    public static DebugCommand PRINTJOINEDMEMBERS;
    public static DebugCommand LEAVELOBBY;
    public static DebugCommand<string> UPDATEGAMEMODE;
    public static DebugCommand<string> UPDATEPLAYERNAME;
    public static DebugCommand UPDATEMEMBERSINLOBBYLIST;
    public static DebugCommand<string, string> CREATELOBBY;
    public static DebugCommand LISTLOBBIES;
    public static DebugCommand<string> JOINLOBBYWITHCODE;
    public static DebugCommand<int> COMMANDWITHPARAMETER; 
    public static DebugCommand<int> MIGRATEHOST; 
    public static DebugCommand<int> KICKPLAYER; 
    public System.Collections.Generic.List<object> commandList;

    Vector2 scroll; // Used for the help dialog box

    private void OnEnable()
    {
        m_ToggleDebug = new InputAction(binding: "<Keyboard>/numpadEnter");
        m_EnterText = new InputAction(binding: "<Keyboard>/enter");

        m_ToggleDebug.performed += ctx => ToggleDebug();
        m_EnterText.performed += ctx => OnReturn();

        m_ToggleDebug.Enable();
        m_EnterText.Enable();
    }

    private void Update()
    {

    }

    private void OnDisable()
    {
        m_ToggleDebug.Disable();
        m_EnterText.Disable();
    }

    private void Awake()
    {

        //CREATELOBBY = new DebugCommand<string, string>("createlobby", "Creates a new public or private lobby", "createlobby <private_or_public> <lobbyname>", (isPrivateString, name) =>
        //{
        //    bool isPrivate = false;
        //    if (isPrivateString.ToLower() == "private") isPrivate = true;
        //    else if (isPrivateString.ToLower() == "public") isPrivate = false;
        //    else isPrivate = false;
        //        lobbyManager.CreateLobby(isPrivate, name);
        //});


        //Example usage of DebugCommand with a generic type
        //Let's say we want to give our player some gold. We would do the following:

        COMMANDWITHPARAMETER = new DebugCommand<int>("generategold", "This is an example of a parameterized Debug Command", "generategold <amountOfGold>", (amountOfGold) =>
        {
            // Do something with the amountOfGold param here.
        });

        LISTLOBBIES = new DebugCommand("listlobbies", "Lists available lobbies", "listlobbies", () =>
        {
            lobbyManager.ListLobbies();
        });

        JOINLOBBYWITHCODE = new DebugCommand<string>("joinlobby", "Joins the first lobby by submitting the lobby code", "joinlobby <lobbyCode>", (code) =>
        {
            lobbyManager.JoinLobbyWithCode(code);
        });

        QUICKJOIN = new DebugCommand("quickjoin", "Joins the first available lobby", "quickjoin", () =>
        {
            lobbyManager.QuickJoin();
        });

        UPDATEGAMEMODE = new DebugCommand<string>("updategamemode", "Updates the Game mode for the hosted lobby", "updategamemode <newGameMode>", (gameMode) =>
        {
            lobbyManager.UpdateLobbyGameMode(gameMode);
        });

        PRINTJOINEDMEMBERS = new DebugCommand("printmembers", "Prints the joined members", "printmembers", () =>
        {
            lobbyManager.PrintJoinedPlayers();
        });

        UPDATEPLAYERNAME = new DebugCommand<string>("updateplayername", "Updates the players name", "updateplayername", (playerName) =>
        {
            lobbyManager.UpdatePlayerName(playerName);
        });

        LEAVELOBBY = new DebugCommand("leavelobby", "Player leaves the current lobby", "leavelobby", () =>
        {
            lobbyManager.LeaveLobby();
        });

        KICKPLAYER = new DebugCommand<int>("kickplayer", "Kicks the selected player", "kickplayer <id>", (id) =>
        {
            lobbyManager.KickPlayer(id);
        });

        MIGRATEHOST = new DebugCommand<int>("migratehost", "Transfers lobby leadership to selected player", "migratehost <id>", (id) =>
        {
            lobbyManager.MigrateHost(id);
        });

        HELP = new DebugCommand("help", "Shows a list of commands", "help", () =>
        {
            showHelpCommands = true;
        });

        commandList = new System.Collections.Generic.List<object>
        {
            CREATELOBBY,
            COMMANDWITHPARAMETER,
            LISTLOBBIES,
            JOINLOBBYWITHCODE,
            QUICKJOIN,
            UPDATEGAMEMODE,
            PRINTJOINEDMEMBERS,
            UPDATEPLAYERNAME,
            LEAVELOBBY,
            MIGRATEHOST,
            HELP
        };

    }

    void ToggleDebug()
    {
        Debug.Log("Toggle Debug was pressed");
        showConsole = !showConsole;
    }

    private void OnGUI()
    {
        if (!showConsole) return;

        float y = 0;

        if (showHelpCommands)
        {
            GUI.Box(new Rect(0, y, Screen.width, 100), "");
            Rect viewport = new Rect(0, 0, Screen.width - 30, 20 * commandList.Count);
            scroll = GUI.BeginScrollView(new Rect(0, y, Screen.width, 90), scroll, viewport);

            for (int i = 0; i < commandList.Count; i++)
            {
                DebugCommandBase command = commandList[i] as DebugCommandBase;
                string label = $"{command.commandFormat} - {command.commandDescription}";

                Rect labelRect = new Rect(5, 20 * i, viewport.width - 100, 20);

                GUI.Label(labelRect, label);
            }

            GUI.EndScrollView();

            y += 100;
        }

        GUI.Box(new Rect(0, y, Screen.width, 30), "");
        GUI.backgroundColor = new Color(0, 0, 0, 0);
        input = GUI.TextField(new Rect(10f, y + 5f, Screen.width - 20f, 20f), input);
    }

    public void OnReturn()
    {
        if (showConsole)
        {
            HandleInput();
            input = "";
        }
    }

    private void HandleInput()
    {
        string[] properties = input.Split(' ');

        for (int i = 0; i < commandList.Count; i++)
        {
            DebugCommandBase commandBase = commandList[i] as DebugCommandBase;

            if (input.Contains(commandBase.commandID))
            {
                if (commandList[i] as DebugCommand != null)
                {
                    (commandList[i] as DebugCommand).Invoke();
                }
                else if (commandList[i] as DebugCommand<int> != null)
                {
                    (commandList[i] as DebugCommand<int>).Invoke(int.Parse(properties[1]));
                }
                else if (commandList[i] as DebugCommand<string> != null)
                {
                    var command = commandList[i] as DebugCommand<string>;

                    if (properties.Length > 1 && !string.IsNullOrWhiteSpace(properties[1]))
                    {
                        command.Invoke(properties[1]);
                    }
                    else
                    {
                        command.Invoke("default");
                    }
                }
            }
        }
    }
}
