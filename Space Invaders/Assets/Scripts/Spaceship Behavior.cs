using UnityEngine;
using System.Collections;
public class SpaceshipBehavior : MonoBehaviour
{
    private float _direction = 0.0f;
    [SerializeField] private float _speed = 5.0f;
    [SerializeField] private KeyCode rightDirection = KeyCode.RightArrow;
    [SerializeField] private KeyCode leftDirection = KeyCode.LeftArrow;
    [SerializeField] private AudioClip _shoot;
    [SerializeField] private AudioClip _damage;
    [SerializeField] private float _cooldowncounter = 1.0f;
    private bool _coolingDown = false;
   
    private Rigidbody2D _rb;
    private AudioSource _source;
    [Header("Projectile")]
    [SerializeField] private GameObject _projectilePrefab;
    [SerializeField] private Transform _projectileSpawnPoint;
    [SerializeField] private Transform _projectileParent;
    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _source = GetComponent<AudioSource>();
    }
   
    private void FixedUpdate()
    {
        _rb.linearVelocityX = _direction * _speed;
    }

    private void Fire()
    {
        {
            Instantiate(_projectilePrefab, 
                _projectileSpawnPoint.position, 
                _projectileSpawnPoint.rotation,
                _projectileParent);
            _source.PlayOneShot(_shoot);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            _source.PlayOneShot(_damage);
        }
    }
    void Update()
    {
        if (!_coolingDown)
        {
            Fire();
            _coolingDown = true;
            _cooldowncounter = 0.5f;
        } 
        else
        {
            _cooldowncounter -= Time.deltaTime;
            if (_cooldowncounter <= 0) {
                _coolingDown = false;
            }
        _direction = 0.0f;
        if (GameBehavior.Instance.State == Utilities.GameState.Play)
        {
            if (Input.GetKey(rightDirection))
            {
                _direction += 1.0f;
            }

            if (Input.GetKey(leftDirection))
            {
                _direction -= 1.0f;
            }
            if (GameBehavior.Instance.CanShoot == true)
            {
                if (Input.GetKey(KeyCode.Space))
                    Instantiate(_projectilePrefab, 
                        _projectileSpawnPoint.position, 
                        _projectileSpawnPoint.rotation,
                        _projectileParent);
            }
        }
     
    }
        
}
}