using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Netcode;

public class MainMenu : MonoBehaviour
{
    [Header("Scene")]
    public string gameSceneName = "SampleScene";

    [Header("Panels")]
    public GameObject mainPanel;
    public GameObject hostPanel;
    public GameObject clientPanel;

    [Header("Host UI")]
    public TMP_Text joinCodeText;            // shows "Join Code: ABC123"
    public TMP_Text playersText;             // optional: shows player count
    public GameObject startGameButton;       // Start Game button object

    [Header("Client UI")]
    public TMP_InputField joinCodeInput;     // client paste code here
    public TMP_Text clientStatusText;        // optional: "Joining..." / "Waiting..."

    void Start()
    {
        ShowMain();
        UpdatePlayersText();
    }

    void OnEnable()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnected;
        }
    }

    void OnDisable()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnected;
        }
    }

    void OnClientConnected(ulong clientId) => UpdatePlayersText();
    void OnClientDisconnected(ulong clientId) => UpdatePlayersText();

    void UpdatePlayersText()
    {
        if (playersText == null) return;

        if (NetworkManager.Singleton == null)
        {
            playersText.text = "Players: 0";
            return;
        }

        // If not running as host/server yet, ConnectedClientsList may be empty
        int count = NetworkManager.Singleton.IsListening
            ? NetworkManager.Singleton.ConnectedClientsList.Count
            : 0;

        playersText.text = $"Players: {count}";
    }

    // ---------------- UI NAV ----------------

    public void ShowMain()
    {
        if (mainPanel) mainPanel.SetActive(true);
        if (hostPanel) hostPanel.SetActive(false);
        if (clientPanel) clientPanel.SetActive(false);

        if (startGameButton) startGameButton.SetActive(false);
    }

    void ShowHostPanel()
    {
        if (mainPanel) mainPanel.SetActive(false);
        if (hostPanel) hostPanel.SetActive(true);
        if (clientPanel) clientPanel.SetActive(false);

        if (startGameButton) startGameButton.SetActive(false);
    }

    void ShowClientPanel()
    {
        if (mainPanel) mainPanel.SetActive(false);
        if (hostPanel) hostPanel.SetActive(false);
        if (clientPanel) clientPanel.SetActive(true);
    }

    // ---------------- HOST FLOW ----------------

    public async void Host()
    {
        ShowHostPanel();

        if (joinCodeText) joinCodeText.text = "Creating code...";
        if (clientStatusText) clientStatusText.text = "";

        string code = await RelayManager.Instance.StartHostWithRelay(5);

        if (joinCodeText) joinCodeText.text = "Join Code: " + code;
        if (startGameButton) startGameButton.SetActive(true);

        UpdatePlayersText();
    }

    public void StartGame()
    {
        // Only host can start
        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsHost) return;

        // Requires NetworkManager -> NetworkConfig -> Enable Scene Management ✅
        NetworkManager.Singleton.SceneManager.LoadScene(gameSceneName, LoadSceneMode.Single);
    }

    // ---------------- CLIENT FLOW ----------------

    public void Client()
    {
        ShowClientPanel();

        if (clientStatusText) clientStatusText.text = "";
        if (joinCodeText) joinCodeText.text = "";
    }

    public async void Join()
    {
        string code = joinCodeInput != null ? joinCodeInput.text.Trim() : "";

        if (string.IsNullOrEmpty(code))
        {
            if (clientStatusText) clientStatusText.text = "Enter a code first.";
            return;
        }

        if (clientStatusText) clientStatusText.text = "Joining...";

        await RelayManager.Instance.StartClientWithRelay(code);

        if (clientStatusText) clientStatusText.text = "Joined! Waiting for host...";
    }

    // ---------------- BACK / DISCONNECT ----------------

    public void Back()
    {
        // Disconnect safely
        if (NetworkManager.Singleton != null)
        {
            if (NetworkManager.Singleton.IsHost ||
                NetworkManager.Singleton.IsClient ||
                NetworkManager.Singleton.IsServer)
            {
                NetworkManager.Singleton.Shutdown();
            }
        }

        // Clear UI fields
        if (joinCodeInput != null) joinCodeInput.text = "";
        if (joinCodeText != null) joinCodeText.text = "";
        if (clientStatusText != null) clientStatusText.text = "";

        ShowMain();
        UpdatePlayersText();
    }
}