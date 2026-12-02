using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class UILobbyManager : MonoBehaviour
{
    public static UILobbyManager instance;
    public event EventHandler OnLobbyClose;
    
    [SerializeField] private UILobbyPlayerPanel _prfUILobbyPlayerPanel;
    [SerializeField] private PlayerInputManager _playerInputManager;
    [SerializeField] private Transform _panelLobby;
    [SerializeField] private Transform[] _playerSlots;
    
    [SerializeField] private List<UILobbyPlayerPanel> _playerPanels = new List<UILobbyPlayerPanel>();
    [Space(10)] 
    [SerializeField] private TMP_Text _txtAnnoncer;
    [SerializeField] private int _delayBeforeStart;
    [SerializeField] private bool _AllPlayerReady;
    [SerializeField] private string _battleSceneName;

    private float _startTimer;
    private void Awake() {
        if (instance == null) UILobbyManager.instance =this;
    }

    public void OpenLobby() {
        StaticData.ClearPlayesNulls();
        GivePanelToExistingPlayers();
        _playerInputManager.gameObject.SetActive(true);
        _playerInputManager.EnableJoining();
        _panelLobby.gameObject.SetActive(true);
    }

    private void GivePanelToExistingPlayers() {
        foreach (var player in StaticData.Player) {
            player.Value.SetupLobbyPlayerPanel();
        }
    }
    private void CloseLobby()
    {
        OnLobbyClose?.Invoke(this, null);
        _playerInputManager.gameObject.SetActive(false);
        _panelLobby.gameObject.SetActive(false);
    }

    public UILobbyPlayerPanel AddPlayer(ParpaingPlayer player) {
        Transform playerSlot = GetFreeSlot();
        UILobbyPlayerPanel panel =Instantiate(_prfUILobbyPlayerPanel,playerSlot);
        panel.SetupPanel(player);
        panel.OnLobbyPlayerPanelDestroy += PanelOnOnLobbyPlayerPanelDestroy;
        panel.OnPlayerChangeReady += PanelOnOnPlayerChangeReady;
        _playerPanels.Add(panel);
        return panel;
    }

    private void PanelOnOnPlayerChangeReady(object sender, bool e) {
        if (_AllPlayerReady&&!AreAllPlayerReady()) {
            _AllPlayerReady = false;
            _txtAnnoncer.text = "WAITING FOR PLAYERS TO READY";
        }

        if (_playerPanels.Count>=2&&!_AllPlayerReady && AreAllPlayerReady()) {
            _AllPlayerReady = true;
            _startTimer = _delayBeforeStart;
        }
    }

    private bool AreAllPlayerReady() {
        foreach (var panel in _playerPanels) {
            if (!panel.IsReady) return false;
        }
        return true;
    }

    private void PanelOnOnLobbyPlayerPanelDestroy(object sender, UILobbyPlayerPanel panel) {
        _playerPanels.Remove(panel);
        if( _playerPanels.Count<=0)CloseLobby();
    }

    private Transform GetFreeSlot() {
        for (int i = 0; i < _playerSlots.Length; i++) {
            if( _playerSlots[i].childCount == 0)return _playerSlots[i];
        }
        return null;
    }

    private void Update() {
        if (_AllPlayerReady) {
            _startTimer -= Time.deltaTime;
            int t = Mathf.CeilToInt(_startTimer);
            _txtAnnoncer.text = "GAME START IN : " + t;

            if (_startTimer <= 0) {
                SceneManager.LoadScene(_battleSceneName);
                print("StartGame!");
            }
        }
    }

    
    
}