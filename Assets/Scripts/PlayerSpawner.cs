using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSpawner : MonoBehaviour
{
    [SerializeField] private Transform[] _spawnPoints;
    [SerializeField] private CinemachineTargetGroup _targetGroup;
    [SerializeField] private float _radius=3;

    public void OnPlayerJoined(PlayerInput input) {
        input.transform.position = GetSpawnPoint().position;   
        _targetGroup.AddMember(input.transform, 1,_radius);
        input.GetComponent<PlayerController>().OnPlayerDeath += RemovePlayerFromTargetGroup;
    }
    public void OnPlayerJoined(PlayerController playerController) {
        playerController.transform.position = GetSpawnPoint().position;   
        _targetGroup.AddMember(playerController.transform, 1,_radius);
        playerController.OnPlayerDeath += RemovePlayerFromTargetGroup;
    }
    
    public Transform GetSpawnPoint() => _spawnPoints[Random.Range(0, _spawnPoints.Length)];
    private void RemovePlayerFromTargetGroup(object sender, PlayerController player) {
        _targetGroup.RemoveMember(player.transform);
    }
    
}