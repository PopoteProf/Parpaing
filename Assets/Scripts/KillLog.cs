public struct KillLog
{
    public int KillerId;
    public int VictimeId;
    public int KillTime;

    public KillLog(int killerId, int victimeId, int killTime)
    {
        KillerId = killerId;
        VictimeId = victimeId;
        KillTime = killTime;
    }
}