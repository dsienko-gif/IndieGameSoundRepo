using System;
using System.Reflection.Metadata;
using UnityEngine;

public class InvaderLBehavior : MonoBehaviour
{
   
    private AudioSource _source;
    [SerializeField] private float _invaderSpeed = 1.0f;
    [SerializeField] private AudioClip _hit;
    [SerializeField] private AudioClip _damage;
    [SerializeField] private float _hp;
  
    
    private void Start()
    {
        _source = GetComponent<AudioSource>();
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Projectile"))
        {
            _source.PlayOneShot(_hit);
            _hp -= 1f;
        }
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
            GameBehavior.Instance.Health -= 2;
        }
    }
    private void DestroyInvader()
    {
        Destroy(gameObject);
        GameBehavior.Instance.Score ++;
    }

    private void Update()
    {
        transform.Translate(_invaderSpeed * Time.deltaTime * Vector3.down);
        if (_hp <= 0)
        {
            Death();
        }
    }

    private void Death()
    {
        _source.PlayOneShot(_hit);
        Invoke(nameof(DestroyInvader), _hit.length);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("DeleteEnemy"))
        {
            GameBehavior.Instance.Health -= 2;
            _source.PlayOneShot(_damage);
            Invoke(nameof(DestroyInvader), _damage.length);
        }
    }
}
