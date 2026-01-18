using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Enemy : MonoBehaviour
{
    [SerializeField] private float _rotateSpeed;
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _agredDist;

    [Space(10)]
    [SerializeField] private float _coinChance;
    [SerializeField] private GameObject _coin;

    [HideInInspector] public bool Agred;

    private Transform _target;
    private Rigidbody _rb;

    private State _state = State.Idle;
    private Vector3 _direction;

    private void Start()
    {
        GameManager.Instance.AddEnemy(this);
        _rb = GetComponent<Rigidbody>();
        _target = GameObject.Find("Player").transform;
    }

    private void Update()
    {
        float dist = Vector3.Distance(transform.position, _target.transform.position);
        if(dist <= _agredDist || Agred == true)
        {
            _state = State.Attack;
            Agred = true;
        }

        SetDirection();

        if(_state == State.Attack)
        {
            Rotate();
            SetVelocity();
        }
    }

    private void FixedUpdate()
    {
        if (_state == State.Attack)
            SetVelocity();
    }

    public void Dead()
    {
        GameManager.Instance.KillEnemy(this);

        float coinRandom = Random.Range(0, 100);
        if (coinRandom > _coinChance) { return; }

        _coin.transform.parent = GameManager.Instance.ShitContainer.transform;
        _coin.gameObject.SetActive(true);
    }

    private void SetDirection()
    {
        _direction = (_target.position - transform.position).normalized;
    }

    private void SetVelocity()
    {
        _rb.velocity = _direction * _moveSpeed * Time.fixedDeltaTime;
    }

    private void Rotate()
    {
        Vector3 direction = _direction.normalized;
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
        transform.rotation = Quaternion.Lerp(transform.rotation, lookRotation, Time.deltaTime * _rotateSpeed);
    }

    private enum State
    {
        Idle, 
        Attack
    }
}
