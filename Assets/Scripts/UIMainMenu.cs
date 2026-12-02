using System;
using UnityEngine;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public class UIMainMenu : MonoBehaviour
{
    
    [SerializeField] private Button _bpPlay;
    [SerializeField] private Button _bpQuite;

    [Space(10)] 
    [SerializeField] private UILobbyManager _lobbyManager;
    [SerializeField] private InputSystemUIInputModule _inputSystemUIInputModule;
    
    
    private void Awake() {
        
        _bpPlay.onClick.AddListener(UIPlay);
        _bpQuite.onClick.AddListener(UIQuite);
        _lobbyManager.OnLobbyClose += LobbyManagerOnOnLobbyClose;
    }

    private void LobbyManagerOnOnLobbyClose(object sender, EventArgs e) {
        Invoke("ReactiveInputSystem",0.1f);
    }

    private void UIPlay() {
        _lobbyManager.OpenLobby();
        _inputSystemUIInputModule.gameObject.SetActive(false);
    }

    private void ReactiveInputSystem() {
        _inputSystemUIInputModule.gameObject.SetActive(true);
    }
    
    private void UIQuite()
    {
        Application.Quit();
    } 
}