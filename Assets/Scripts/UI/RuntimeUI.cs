using UnityEngine;
using UnityEngine.UIElements;

public class RuntimeUI : MonoBehaviour
{
    [SerializeField] LobbyTest Lobby;
    [SerializeField] VisualTreeAsset lobbyRowTemplate;



    public static RuntimeUI Instance;
    private Button m_GoToCreateLobbyBtn;
    private Button m_GoToLobbiesListBtn;
    private Button m_CreateLobbyBtn;
    private System.Collections.Generic.List<Button> m_closeButtons = new();

    VisualElement root;

    //Containers
    VisualElement m_CreateJoinLobbyContainer;
    VisualElement m_LobbiesListContainer;
    VisualElement m_CreateLobbyContainer;


    TextField m_LobbyNameInput;
    DropdownField m_LobbyAmountOfPlayersInput;
    DropdownField m_LobbyGameMode;
    Toggle m_PrivateLobbyToggle;
    Toggle m_PublicLobbyToggle;


    //Lobbies List UI
    ScrollView m_LobbiesList;
    private void OnEnable()
    {
        Debug.Assert(Lobby != null, "Lobby component needs to be referenced in UI GameObject");

        //Set the singleton instance
        Instance = this;

        UIDocument uiDocument = GetComponent<UIDocument>();


        // Assign containers
        root = uiDocument.rootVisualElement.Q("MainBackground");
        m_CreateJoinLobbyContainer = root.Q("CreateJoinLobbyButtonContainer");
        m_CreateLobbyContainer = root.Q("CreateLobbyWindow");
        m_LobbiesListContainer = root.Q<VisualElement>("LobbiesListWindow");


        // Assing CTOs
        m_GoToCreateLobbyBtn = m_CreateJoinLobbyContainer.Q<Button>("CreateLobbyBtn");
        m_GoToLobbiesListBtn = root.Q<Button>("JoinLobbyBtn");
        m_CreateLobbyBtn = root.Q<Button>("CreateLobby");


        // Close Buttons List
        m_closeButtons = root.Query<Button>().ToList().FindAll(btn => btn.name.StartsWith("Close"));
        foreach (Button btn in m_closeButtons)
        {
            btn.clicked += () =>
            {
                string windowName = btn.name.Replace("Close", "").Replace("Btn", "") + "Window";
                VisualElement window = root.Q<VisualElement>(windowName);

                if (window != null)
                {
                    window.style.display = DisplayStyle.None;
                    m_CreateJoinLobbyContainer.style.display = DisplayStyle.Flex;
                    Debug.Log("Closed window: " + windowName);
                }
                else
                {
                    Debug.LogWarning("No window found for: " + windowName);
                }
            };
        }

        // Assign Input fields
        m_LobbyNameInput = root.Q<TextField>("LobbyNameInput");
        m_LobbyAmountOfPlayersInput = root.Q<DropdownField>("AmountPlayersInput");
        m_PrivateLobbyToggle = root.Q<Toggle>("PrivateToggle");
        m_PublicLobbyToggle = root.Q<Toggle>("PublicToggle");
        m_LobbyGameMode = root.Q<DropdownField>("GameModeInput");

        //Register Button Callbacks
        //m_CreateLobbyBtn.RegisterCallback<ClickEvent>(ShowCreateLobbyPanel);
        m_GoToCreateLobbyBtn.clicked += ShowCreateLobbyPanel;
        m_GoToLobbiesListBtn.clicked += ShowJoinLobbyPanel;
        m_CreateLobbyBtn.clicked += OnCreateLobby;

        // Register Input Events
        // Perhaps I could use the final input.value for registering input instead.
        m_LobbyNameInput.RegisterValueChangedCallback(evt =>
        {
            string newText = evt.newValue;
            Debug.Log("Lobby Name: " + newText);
        });

        // Lobby List UI
        m_LobbiesList = root.Q<ScrollView>("LobbyListContainer");

        var lobbies = new[]
        {
            new JoinLobbyData { LobbyName = "SuperSketchyMapMake..", Mode = "FFA", Players = "2/4", Map = "Golden Garden" },
            new JoinLobbyData { LobbyName = "Kurazay Kazzis", Mode = "FFA", Players = "1/4", Map = "Forest Faerie Fire Festival" },
            new JoinLobbyData { LobbyName = "NO NOOBS ALLOWED!!", Mode = "2v2", Players = "3/4", Map = "Ethereal Pub" }
        };

        // Clear any old items
        m_LobbiesList.Clear();

        foreach (var lobby in lobbies)
        {
            AddLobbyRow(lobby);
        }

    }

   public void AddLobbyRow(JoinLobbyData lobby)
    {
        var row = lobbyRowTemplate.Instantiate();
        row.Q<Label>("LobbyNameText").text = lobby.LobbyName;
        row.Q<Label>("ModeText").text = lobby.Mode;
        row.Q<Label>("PlayersText").text = lobby.Players;
        row.Q<Label>("MapText").text = lobby.Map;

        var joinButton = row.Q<Button>("JoinBtn");
        joinButton.clicked += () => OnJoinLobbyClicked(lobby);

        m_LobbiesList.Add(row);
    }

    private void OnDisable()
    {
        // Unregister callbacks
        //m_CreateLobbyBtn.UnregisterCallback<ClickEvent>(ShowCreateLobbyPanel);
        m_GoToCreateLobbyBtn.clicked -= ShowCreateLobbyPanel;

    }
    void OnJoinLobbyClicked(JoinLobbyData lobby)
    {
        Debug.Log($"Joining lobby: {lobby.LobbyName}");
        // Your join logic here
    }

    private void OnCreateLobby()
    {
        int amountOfPlayers = 0;
        int.TryParse(m_LobbyAmountOfPlayersInput.value, out amountOfPlayers);

        CreateLobbyInfo lobbyInfo = new CreateLobbyInfo(
            m_LobbyNameInput.value,
            amountOfPlayers,
            m_LobbyGameMode.value,
            "Default", // Map selected not implemented yet
            m_PrivateLobbyToggle.value
            );



        Debug.Log("Lobby name: " + m_LobbyNameInput.value);
        Debug.Log("Lobby amount of players: " + m_LobbyAmountOfPlayersInput.value);
        Debug.Log("Lobby Game Mode: " + m_LobbyGameMode.value);
        Debug.Log("Lobby Map: Default");
        if (m_PrivateLobbyToggle.value == true)
        {
            Debug.Log("Lobby is: Private");
        }
        else
        {
            Debug.Log("Lobby is: Public");
        }

        Lobby.CreateLobby(lobbyInfo);

    }

    private void ShowJoinLobbyPanel()
    {
        m_CreateJoinLobbyContainer.style.display = DisplayStyle.None;
        m_LobbiesListContainer.style.display = DisplayStyle.Flex;
    }

    private void ShowCreateLobbyPanel()
    {
        m_CreateJoinLobbyContainer.style.display = DisplayStyle.None;
        m_CreateLobbyContainer.style.display = DisplayStyle.Flex;
    }
}
