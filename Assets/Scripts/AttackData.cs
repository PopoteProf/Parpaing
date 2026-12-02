public struct AttackData
{
    public int AttackerId;
    public int Damage;
    public float ImpactForce;

    public AttackData(int attackerId, int damage, float impactForce)
    {
        AttackerId = attackerId;
        Damage = damage;
        ImpactForce = impactForce;
    }
}