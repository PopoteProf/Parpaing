using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public event EventHandler<PlayerController> OnPlayerDeath;
    public event EventHandler<float> OnPlayerHealthChange;
    
    [SerializeField] private int _playerId;
    [SerializeField] private int _health=3;
    [SerializeField] private int _maxHealth=3;
    [Header("Movement")]
    [SerializeField]private float _acceleration;
    [SerializeField]private float _maxSpeed;
    [SerializeField]private AnimationCurve _accelerationCurve;
    [SerializeField] private float _directionChangeBoost;
    [SerializeField]private AnimationCurve _directionCurve;
    [SerializeField] private float _rotationSpeed = 20;
    [Header("Fire")]
    [SerializeField]private Transform _firePoint;
    [SerializeField] private int _projectileDamage = 1;
    [Tooltip("Prefab du projectile du joueur")]
    [SerializeField] private Projectile _prfProjectile;
    [SerializeField] private float _prjectileSpeed=10;
    [SerializeField] private float _projectileImpactForce = 3; 
    [SerializeField] private float _FireRecoilForce = 1; 
    [Header("Death")]
    [SerializeField] private CinemachineImpulseSource _deathImpulse;
    [SerializeField] private GameObject _prfPFDeathEffect;
    [Space(10)]
    [SerializeField] private SpriteRenderer[] _spritsToColor;
    public int PlayerId => _playerId;
    
    
    private Rigidbody2D _rb;
    private Vector2 _inputMovement;
    //private InputAction _moveInputAction;
    //private InputAction _attackInputAction;
    private void Awake() {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        
        if(GetComponent<PlayerInput>()!=null) {
            SetPlayerId(GetComponent<PlayerInput>().playerIndex);
        }
    }

    public void SetPlayerId(int playerId) {
        print("SetPlayerId: " + playerId);
        _playerId = playerId;
    }

    public void SetColor(Color color) {
        foreach (var sprite in _spritsToColor) {
            sprite.color = color;
        }
    }
    public void OnMove(InputValue input) {
        _inputMovement = input.Get<Vector2>();
    }

    public void OnAttack(InputValue input) {
        if( input.isPressed) Attack();
    }

    private void Attack() {
        Projectile projectile = Instantiate(_prfProjectile, _firePoint.position, _firePoint.rotation);
        projectile.SetUpProjectile(new AttackData(_playerId, _projectileDamage, _projectileImpactForce), (Vector2)transform.up*_prjectileSpeed);
        _rb.AddForce(-(Vector2)transform.up*_FireRecoilForce, ForceMode2D.Impulse);
    }

    // Update is called once per frame
    void Update() {
        ManageMovement();
        transform.up =Vector3.RotateTowards(_rb.transform.up,_inputMovement,_rotationSpeed*Time.deltaTime,0.0f);
    }

    private void ManageMovement() {
        Vector2 currentSpeed = _rb.linearVelocity;
        
        float speedMod = _accelerationCurve.Evaluate(currentSpeed.magnitude/_maxSpeed);
        
        float dirDot = Vector2.Dot(currentSpeed.normalized, _inputMovement.normalized);
        float directionBoost   = _directionCurve.Evaluate(dirDot)*_directionChangeBoost;

        float forceToAdd = ((_acceleration * speedMod) + directionBoost) * Time.deltaTime;
        _rb.AddForce(_inputMovement*forceToAdd);
    }

    public void TakeDamage(AttackData attackData, RaycastHit2D hitInfo) {
        _health-=attackData.Damage;
        OnPlayerHealthChange?.Invoke(this, (float)_health/_maxHealth);
        _rb.AddForceAtPosition(-hitInfo.normal * attackData.ImpactForce, hitInfo.point, ForceMode2D.Impulse);
        if (_health <= 0) Die(attackData);
    }

    private void Die(AttackData attackData) {

        if (GameManager.Instance != null) {
            KillLog log = new KillLog(attackData.AttackerId, _playerId, GameManager.Instance.GameTime);
            print(" Log add with killId =>"+log.KillerId+ " VictimeId=> "+ log.VictimeId+ " Time=> "+ log.KillTime);
            StaticData.AddKillLog(log);
        }
        OnPlayerDeath?.Invoke(this, this);
        if (_deathImpulse != null) {_deathImpulse.GenerateImpulse();}
        if( _prfPFDeathEffect != null) { Instantiate( _prfPFDeathEffect, transform.position, Quaternion.identity); }
        Destroy(gameObject);
    }
}