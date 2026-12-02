using Unity.Cinemachine;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Projectile : MonoBehaviour
{
    [Tooltip("Prefabs qui sera instancié à la destruction du projectile.")]
    [SerializeField] private GameObject _prfProjectile;
    [Tooltip("Prefabs qui sera instancié à l'impact d'un joueur" +
             ".")]
    [SerializeField] private GameObject _prfPlayerImpact;
    [Tooltip("Layer Mask que le projectile peut touches")]
    [SerializeField]private LayerMask _collisionLayerMask;
    [SerializeField] private CinemachineImpulseSource _impulseSource;
    private Vector2 _lastPos;
    private AttackData _attackData;

    
    public void SetUpProjectile(AttackData attackData, Vector2 force) {
        _lastPos = transform.position;
        _attackData = attackData;
        Rigidbody2D rb2d = GetComponent<Rigidbody2D>();
        rb2d.AddForce(force, ForceMode2D.Impulse);
    }
    
    private void Update() {
        Vector2 vRay = (Vector2)transform.position - _lastPos;
        RaycastHit2D[] hits =Physics2D.RaycastAll(_lastPos, vRay.normalized,  vRay.magnitude, _collisionLayerMask);
        foreach (var hit in hits) {
            PlayerController playerCollide = hit.collider.GetComponent<PlayerController>();
            if (playerCollide != null) {
                if (playerCollide.PlayerId != _attackData.AttackerId) {
                    print(" taget ID ="+ playerCollide.PlayerId
                    +" attacker Id =" + _attackData.AttackerId);
                    PlayerImpact(playerCollide, hit);
                    return;
                }
                else {
                    continue;
                }
            }
            
            DestroyProjectile();
        }
        _lastPos = transform.position;
    }

    private void PlayerImpact(PlayerController playerController, RaycastHit2D hit) {
        playerController.TakeDamage(_attackData, hit);
        if (_prfPlayerImpact != null) {
            GameObject impact = Instantiate(_prfPlayerImpact, transform.position, Quaternion.identity);
            impact.transform.up = -hit.normal;
        }
        DestroyProjectile();
    }

    private void DestroyProjectile() {
        if (_prfProjectile != null) {
            Instantiate(_prfProjectile, transform.position, Quaternion.identity);
        }
        if (_impulseSource != null) {_impulseSource.GenerateImpulse();}
        Destroy(gameObject);
        
    }
}