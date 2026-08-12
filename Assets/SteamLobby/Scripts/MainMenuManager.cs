using Steamworks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    public static MainMenuManager instance;

    [SerializeField]
    private GameObject menuScreen, lobbyScreen, restartScreen;

    [SerializeField]
    private TMP_InputField lobbyInput;

    [SerializeField]
    private TextMeshProUGUI lobbyTitle, lobbyIDText, restartText;

    [SerializeField]
    private Button startGameButton;

    private const ulong MAGIC_NUMBER = 109775239494829675;

    private void Awake() => instance = this;

    private void Start()
    {
        if (BootstrapNetworkManager.CheckNetwork())
        {
            OpenRestart();
            return;
        }

        OpenMainMenu();
    }

    public void CreateLobby()
    {
        BootstrapManager.CreateLobby();
    }

    public void OpenMainMenu()
    {
        CloseAllScreens();
        SetStartButton(false);
        menuScreen.SetActive(true);
    }

    public void OpenLobby()
    {
        CloseAllScreens();
        lobbyScreen.SetActive(true);
    }

    public void OpenRestart()
    {
        CloseAllScreens();
        restartScreen.SetActive(true);
        StartCoroutine(RestartGame());
    }

    private void CloseAllScreens()
    {
        menuScreen.SetActive(false);
        lobbyScreen.SetActive(false);   
    }
    public void JoinLobby()
    {
        if (UInt64.TryParse(lobbyInput.text, out _) == false)
        {
            Debug.Log("Invalid string input for lobby ID");
            return;
        }

        CSteamID steamID = new CSteamID(Convert.ToUInt64(lobbyInput.text) + MAGIC_NUMBER);
        BootstrapManager.JoinByID(steamID);
    }
    public void LeaveLobby()
    {
        BootstrapManager.LeaveLobby();
        OpenMainMenu();
    }

    public static void LobbyEntered(string lobbyName, bool isHost)
    {
        instance.lobbyTitle.text = lobbyName;

        ulong lobbyID = BootstrapManager.CurrentLobbyID - MAGIC_NUMBER ;

        instance.lobbyIDText.text = lobbyID.ToString();
        instance.OpenLobby();
    }

    public void SetStartButton(bool isHost)
    {
        instance.startGameButton.gameObject.SetActive(isHost);
    }

    public void StartGame()
    {
        string[] scenesToClose = new string[] { "MainMenuScene" };
        BootstrapNetworkManager.ChangeNetworkScene("MainHub", scenesToClose);
    }

    IEnumerator RestartGame()
    {
        yield return new WaitForSeconds(0.5f);
        restartText.text += ".";
        yield return new WaitForSeconds(0.5f);
        restartText.text += ".";
        yield return new WaitForSeconds(0.5f);
        restartText.text += ".";
        yield return new WaitForSeconds(0.5f);
        StartGame();
    }
}

