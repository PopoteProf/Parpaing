using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour {
    public static GameManager Instance;


    [SerializeField] private PlayerController _prfPlayerController;
    [SerializeField] private PlayerSpawner _playerSpawner;
    [SerializeField] private UIPlayerHealth[] _playerHealth;
    [Space(10)] 
    [SerializeField] private TMP_Text _txtGameTimer;
    [SerializeField] private string _scoreSceneName;
    
    public int GameTime => Mathf.CeilToInt(StaticData.BATTLETIME - _gameTimer);

    private float _gameTimer=0;
    private void Awake() {
        Instance = this;
    }

    private void Start() {
        StaticData.ClearKillLogs();
        int count = 0;
        foreach (var player in StaticData.Player)
        {
            Transform spawnPos = _playerSpawner.GetSpawnPoint();
            PlayerController playercontroller =Instantiate(_prfPlayerController, spawnPos.position, spawnPos.rotation);
            player.Value.SetupBattlePlayer(playercontroller,  _playerHealth[count]);
            count++;
        }
        //for (int i = 0; i < StaticData.Player.Count; i++) {
        //    Transform spawnPos = _playerSpawner.GetSpawnPoint();
        //    PlayerController playercontroller =Instantiate(_prfPlayerController, spawnPos.position, spawnPos.rotation);
        //    StaticData.Player[i].SetupBattlePlayer(playercontroller,  _playerHealth[i]);
        //}
    }

    public PlayerController RespawnPlayer() {
        Transform spawnPos = _playerSpawner.GetSpawnPoint();
        return Instantiate(_prfPlayerController, spawnPos.position, spawnPos.rotation);
    }

    private void Update() {
        _gameTimer += Time.deltaTime;
        int t = Mathf.CeilToInt(StaticData.BATTLETIME - _gameTimer);
        _txtGameTimer.text = t.ToString();
        if (_gameTimer >= StaticData.BATTLETIME) {
            EndGame();
        }
    }

    private void EndGame() {
        SceneManager.LoadScene(_scoreSceneName);
        StaticData.ChangeGameStat(ParpaingPlayer.GameStat.ScoreTable);
    }
}