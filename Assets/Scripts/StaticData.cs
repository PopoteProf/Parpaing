using System.Collections.Generic;

public static class StaticData
{
    public static Dictionary<int, ParpaingPlayer> Player => _players;
    private static Dictionary<int, ParpaingPlayer> _players = new  Dictionary<int, ParpaingPlayer>();
    
    
    public const float RESPAWNTIME = 3;
    public const float BATTLETIME = 30;
    
    
    public static List<KillLog> KillLogs => _killLogs;
    
    
    private static List<KillLog> _killLogs = new List<KillLog>();
    
    public static void AddPlayer(ParpaingPlayer player) => _players.Add(player.PlayerId,player);
    public static void RemovePlayer(ParpaingPlayer player)=> _players.Remove(player.PlayerId);

    public static void ClearPlayers() {
        foreach (var player in _players) {
            if (player.Value != null)player.Value.DestroyPlayerWithOutNotify();
        }
        _players.Clear();
    }

    public static void ClearPlayesNulls() {
        List<int> removeList = new List<int>();
        foreach (var player in _players) {
            if( player.Value != null) removeList.Add(player.Key);
        }
        foreach (var player in removeList) {
            _players.Remove(player);
        }
    }
    
    
    public static void AddKillLog(KillLog kl) =>  _killLogs.Add(kl);
    public static void ClearKillLogs() => _killLogs.Clear();

    public static void ChangeGameStat(ParpaingPlayer.GameStat stat) {
        foreach (var player in _players) {
            player.Value.ChangeGameStat(stat);
        }
    }
}