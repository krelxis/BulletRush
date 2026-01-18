using UnityEngine;
using UnityEngine.Events;

public class Gun : MonoBehaviour
{
    [SerializeField] private GameObject _mainObject;

    [Header("Defaul settings")]
    [SerializeField] private float _attackSpeed;
    private float _attackSpeedTimer;

    [SerializeField] private int _damage;
    [SerializeField] private Bullet _bullet;
    [SerializeField] private Transform _shootPos;
    [SerializeField] private UnityEvent _shootEvents;

    [SerializeField] private int _poolCountMax;
    private PoolMono<Bullet> _pool;

    [Header("Settings")]
    [SerializeField] private float _attackDistSmth;
    [SerializeField] private float _attackDistance;
    [SerializeField] private float _rotateSpeed;

    private State _state = State.Idle;

    public Transform Target;
    [HideInInspector] public Transform NearbyTarget;
    [HideInInspector] public bool Attack;
    private Vector3 _direction;

    private void Start()
    {
        this._pool = new PoolMono<Bullet>(this._bullet, this._poolCountMax, null);
        this._pool.AutoExpand = true;
    }

    private void FixedUpdate()
    {
        SetTarget();

        SetState();

        Shooting();

        SetDirection();

        Rotate();
    }

    private void SetState()
    {
        float dist = Vector3.Distance(_shootPos.transform.position, Target.transform.position);

        if (dist < _attackDistance && Target.gameObject.active == true) { Attack = true; _state = State.Attack; }
        else { Attack = false; _state = State.Idle; }
    }

    private void SetTarget()
    {
        if ((Target == null || Target.gameObject.active == false) && GameManager.Instance.HasEnemy() == true)
            Target = GameManager.Instance.GetNearbyEnemy(transform.position).transform;

        if (Target != null && Target.gameObject.active == true)
        {
            float distToNearby = Vector3.Distance(transform.position, GameManager.Instance.GetNearbyEnemy(transform.position).transform.position);
            float distToTarget = Vector3.Distance(transform.position, Target.transform.position);

            if (distToNearby < distToTarget - _attackDistSmth)
                Target = GameManager.Instance.GetNearbyEnemy(transform.position).transform;
        }
    }

    private void SetDirection()
    {
        if (_state == State.Idle)
            _direction = _mainObject.transform.forward;

        if (_state == State.Attack)
            _direction = (Target.transform.position - transform.position).normalized;
    }

    private void Rotate()
    {
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(_direction.x, 0, _direction.z));
        transform.rotation = Quaternion.Lerp(transform.rotation, lookRotation, Time.deltaTime * _rotateSpeed);
    }

    private void Shoot()
    {
        Bullet bullet = this._pool.GetFreeElement();
        bullet.transform.position = _shootPos.transform.position;
        bullet.transform.rotation = _shootPos.transform.rotation;

        bullet.Damage = _damage;

        _shootEvents.Invoke();
    }

    private void Shooting()
    {
        if (Attack == false)
            return;

        _attackSpeedTimer += Time.deltaTime; ;

        if (_attackSpeedTimer < _attackSpeed)
            return;

        Shoot();
        _attackSpeedTimer = 0;
    }

    private float AngleBetweenTarget(Transform target)
    {
        Vector3 targetPos = target.position;
        targetPos.y = transform.position.y;

        Vector3 targetDir = targetPos - transform.position;
        Vector3 forward = transform.forward;

        float angle = Vector3.SignedAngle(targetDir, forward, Vector3.up);
        return angle;
    }

    private enum State
    {
        Idle,
        Attack
    }
}
