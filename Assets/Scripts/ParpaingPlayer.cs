using System;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;


[RequireComponent(typeof(PlayerInput))]
public class ParpaingPlayer : MonoBehaviour {
    [SerializeField] private GameStat _gameStat;
    [SerializeField] private UILobbyPlayerPanel _uiLobbyPlayerPanel;
    [SerializeField] private PlayerController _playerController;
    [SerializeField] private UIPlayerHealth _uiPlayerHealth;
    [Space(15)] 
    [SerializeField] private int _playerIndex;
    [SerializeField] private string _playerName;
    [SerializeField] private Color _playerColor;
    [SerializeField] private bool _isReady;
    
    
    public enum GameStat {
        Lobby, Battle, Respawn, ScoreTable
    }
    
    private float _respawnTimer;
    private PlayerInput _playerInput;
    
    
    public int PlayerId => _playerInput.playerIndex;
    public string PlayerName =>_playerName;
    public Color PlayerColor => _playerColor;
    private void Awake() {
        _playerInput = GetComponent<PlayerInput>();
    }

    void Start() {
        DontDestroyOnLoad(gameObject);
        StaticData.AddPlayer(this);
        _playerIndex = PlayerId;
        if (UILobbyManager.instance!=null) {
            SetupLobbyPlayerPanel();
        }
    }

    public void ChangeGameStat(GameStat newStat) => _gameStat = newStat;
    private void UiLobbyPlayerPanelOnOnPlayerChangeReady(object sender, bool e)=> _isReady = e;
    private void UiLobbyPlayerPanelOnOnPlayerChangeColor(object sender, Color e)=> _playerColor = e;
    private void UiLobbyPlayerPanelOnOnPlayerChangeName(object sender, string e)=> _playerName = e;


    public void SetupLobbyPlayerPanel() {
        _uiLobbyPlayerPanel =UILobbyManager.instance.AddPlayer(this);
        _uiLobbyPlayerPanel.OnPlayerChangeName += UiLobbyPlayerPanelOnOnPlayerChangeName;
        _uiLobbyPlayerPanel.OnPlayerChangeColor += UiLobbyPlayerPanelOnOnPlayerChangeColor;
        _uiLobbyPlayerPanel.OnPlayerChangeReady += UiLobbyPlayerPanelOnOnPlayerChangeReady;
        _uiLobbyPlayerPanel.SelectRandomSetting();
        _gameStat = GameStat.Lobby;
    }
    public void SetupMultiplayerPanel(InputSystemUIInputModule inputSystem) {
        _playerInput.uiInputModule = inputSystem;
    }
    public void SetupBattlePlayer(PlayerController playerController, UIPlayerHealth uiPlayerHealth) {
        _playerController = playerController;
        _uiPlayerHealth = uiPlayerHealth;
        SetUpPlayerController();
    }

    private void PlayerControllerOnOnPlayerDeath(object sender, PlayerController e) {
        _playerController.OnPlayerDeath-= PlayerControllerOnOnPlayerDeath;
        _gameStat = GameStat.Respawn;
        _respawnTimer = 0;
    }
    

    public void OnReturn(InputValue input) {
        if (_uiLobbyPlayerPanel == null) return;
        if( !_isReady) {
            _uiLobbyPlayerPanel.DestroyPanel();
            DestroyPlayer();
        }
        if( _isReady)_uiLobbyPlayerPanel.UnReady();
    }
    
    public void OnMove(InputValue input) {
        if (_playerController!=null) _playerController.OnMove(input);
    }

    public void OnAttack(InputValue input) {
        if (_playerController!=null) _playerController.OnAttack(input);
    }
    
    public void DestroyPlayer() {
        StaticData.RemovePlayer(this);
        Destroy(gameObject);
    }
    public void DestroyPlayerWithOutNotify() {
        Destroy(gameObject);
    }

    private void Update() {
        if (_gameStat == GameStat.Respawn) {
            _respawnTimer+=  Time.deltaTime;
            int t = Mathf.CeilToInt(StaticData.RESPAWNTIME - _respawnTimer);
            _uiPlayerHealth.ManagerRespawnTimer(t);
            if (_respawnTimer >= StaticData.RESPAWNTIME) {
                RespawnPlayer();
            }
        }
    }

    private void RespawnPlayer() {
        _playerController =GameManager.Instance.RespawnPlayer();
        SetUpPlayerController();
    }

    private void SetUpPlayerController() {
        _playerController.SetPlayerId(_playerIndex);
        _playerController.SetColor(_playerColor);
        _uiPlayerHealth.SetupPanel(_playerColor, _playerName, _playerController);
        _playerController.OnPlayerDeath+= PlayerControllerOnOnPlayerDeath;
        _uiPlayerHealth.SetupPanel(_playerColor, _playerName, _playerController);
        _playerController.OnPlayerDeath+= PlayerControllerOnOnPlayerDeath;
        _gameStat =GameStat.Battle;
    }
}