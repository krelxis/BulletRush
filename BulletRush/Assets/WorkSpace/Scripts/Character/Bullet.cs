using UnityEngine;

[RequireComponent(typeof(Rigidbody))] 
[RequireComponent(typeof(Health))]

public class Bullet : MonoBehaviour
{
    [SerializeField] private float _lifeTime;
    private float _lifeTimeTimer;

    [SerializeField] private float _moveSpeed;

    [HideInInspector] public int Damage;

    private Rigidbody _rb;
    private Health _health;

    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _health = GetComponent<Health>();
    }

    private void Update()
    {
        _lifeTimeTimer += Time.deltaTime;

        if (_lifeTimeTimer < _lifeTime)
            return;

        gameObject.SetActive(false);
    }

    private void FixedUpdate()
    {
        _rb.velocity = transform.forward * _moveSpeed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.GetComponent<Health>())
            return;

        other.gameObject.GetComponent<Health>().ApplyDamage(Damage);
        _health.ApplyDamage(1);
    }

    private void OnDisable()
    {
        _lifeTimeTimer = 0;
    }
}
