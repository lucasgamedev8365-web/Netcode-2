
using System;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using UnityEngine.UI;

public class HelloWorldManager : MonoBehaviour
{
    // UI elements: text fields in the upper-peft corner of the screen, buttons and input fields (IP, port and user nickname)
    // TODO: You must use the Inspector to connect these properties to the actual UI items in the Canvas object
    [SerializeField] private Text status, message;
    [SerializeField] private Button buttonHost, buttonPlayClient, buttonServer, buttonShutdown;
    [SerializeField] private InputField IPAddress, port, playerName;

    private void Start()
    {
        // the initial status text
        status.text = "NOT CONNECTED";

        // initialise the UI - show input fields and Play buttons, hide the Leave (Shutdown) button
        UpdateUI(false);

        // initialise the IP Address, port and player nickname by loading them from the PlayerPrefs (stored from the past sessions)
        // if connection details not available in the PlayerPrefs, extract them from the Network Manager
        IPAddress.text = PlayerPrefs.GetString("IPaddress");
        if (IPAddress.text == "") IPAddress.text = ((UnityTransport)NetworkManager.Singleton.NetworkConfig.NetworkTransport).ConnectionData.Address;
        port.text = PlayerPrefs.GetString("port");
        if (port.text == "") port.text = ((UnityTransport)NetworkManager.Singleton.NetworkConfig.NetworkTransport).ConnectionData.Port.ToString();
        playerName.text = PlayerPrefs.GetString("PlayerName");

        // Add button listeners
        buttonHost.onClick.AddListener(StartHost);
        buttonPlayClient.onClick.AddListener(StartClient);
        buttonServer.onClick.AddListener(StartServer);
        buttonShutdown.onClick.AddListener(Shutdown);

        // Add network state handlers
        NetworkManager.Singleton.OnServerStarted += HandleSeverStarted;
        NetworkManager.Singleton.OnClientConnectedCallback += HandleClientConnected;
        // NetworkManager.Singleton.OnClientDisconnectCallback += HandleClientDisconnected;
    }

    // This function reads the content of UI input fields and sets the connection data
    // returns false if the port number cannot be interpreted as integer; true otherwise
    bool connectionDataSet()
    {
        // read the IP address
        string ipv4Address = IPAddress.text;
        
        // read the port number
        Int16 p;
        if (!Int16.TryParse(port.text, out p)) return false;
        ushort _port = (ushort)p;

        // setup connection using the IP address and port number accessed from the UI
        ((UnityTransport)NetworkManager.Singleton.NetworkConfig.NetworkTransport).SetConnectionData(ipv4Address, _port);
        return true;
    }

    // Updates UI by setting visibility to different items - depending on whether or not we have a connection
    private void UpdateUI(bool isConnected)
    {
        buttonHost.gameObject.SetActive(!isConnected);
        buttonPlayClient.gameObject.SetActive(!isConnected);
        buttonServer.gameObject.SetActive(!isConnected);
        IPAddress.gameObject.SetActive(!isConnected);
        port.gameObject.SetActive(!isConnected);
        playerName.gameObject.SetActive(!isConnected);
        buttonShutdown.gameObject.SetActive(isConnected);
    }

    /////////////////////////////////////////
    /// Button Listeners

    public void StartHost()
    {
        // Set connection data (using UI input fields) and start the host if succeeded
        if (connectionDataSet())
            NetworkManager.Singleton.StartHost();
    }

    public void StartClient()
    {
        // Set connection data (using UI input fields) and start the client if succeeded
        if (connectionDataSet())
            NetworkManager.Singleton.StartClient();
    }

    public void StartServer()
    {
        // Set connection data (using UI input fields) and start the server if succeeded
        if (connectionDataSet())
            NetworkManager.Singleton.StartServer();
    }

    public void Shutdown()
    {
        // Shutdown the Network Manager
        NetworkManager.Singleton.Shutdown();

        // update the UI - change the status text, show input fields and Play buttons, hide the Leave (Shutdown) button
        status.text = "NOT CONNECTED";
        UpdateUI(false);
    }

    /////////////////////////////////////////
    /// Network State Handlers

    // Called by Netcode when Sever Connection started
    private void HandleSeverStarted()
    {
        // display status - either server or host
        status.text = NetworkManager.Singleton.IsHost ? "Connected as Host" : "Connected as Server";

        // update the UI - hide input fields and Play buttons, show the Leave (Shutdown) button
        UpdateUI(true);

        // update PlayerPrefs - these data will now be available for the future game session
        PlayerPrefs.SetString("IPaddress", IPAddress.text);
        PlayerPrefs.SetString("port", port.text);
        PlayerPrefs.SetString("PlayerName", playerName.text);
    }

    // Called by Netcode when Client Connection started
    private void HandleClientConnected(ulong clientId)
    {
        // display status - either client or host
        status.text = NetworkManager.Singleton.IsHost ? "Connected as Host" : "Connected as Client";

        // update the UI - hide input fields and Play buttons, show the Leave (Shutdown) button
        UpdateUI(true);

        // update PlayerPrefs - these data will now be available for the future game session
        PlayerPrefs.SetString("IPaddress", IPAddress.text);
        PlayerPrefs.SetString("port", port.text);
        PlayerPrefs.SetString("PlayerName", playerName.text);

        // The next line is commented out
        // but you can un-comment it is you add relevant functionality to the PlayerController script
        // This line will send the player name from the UI input field to the Player object.
        //NetworkManager.Singleton.LocalClient.PlayerObject.GetComponent<PlayerController>().SetNickname(playerName.text);
    }

    // empty - can be deleted
    void Update()
    {
    }
}
