using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _rotateSpeed;

    [SerializeField] private Gun _leftGun;
    [SerializeField] private Gun _rightGun;
    [SerializeField] private GunContainer[] _guns = new GunContainer[3];
    [HideInInspector] public int GunId;

    [Space(10)]
    [SerializeField] private GameObject _deathObject;

    [SerializeField] private UnityEvent _onWinEvents;

    private float _verticalDirection;
    private float _horizontalDirection;
    private bool _playing;

    private VariableJoystick _variableJoystick;
    private Rigidbody _rb;

    private State _state = State.Idle;
    private Vector3 _direction;

    private void Start()
    {
        _variableJoystick = GameManager.Instance.Joystick;
        _rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (_playing == false) { return; }

        SetDirection();

        if (_verticalDirection != 0 || _horizontalDirection != 0)
        {
            _state = State.Move;
        }
        else
        {
            _state = State.Idle;
        }
    }

    private void FixedUpdate()
    {
        if (_playing == false) { return; }

        if (_state == State.Idle) { } 
        if (_state == State.Move) { SetVelocity(); Rotate(); }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponent<Enemy>() == true)
        {
            GameManager.Instance.Lose();
            Lose();
        }
    }

    public void Win()
    {
        _onWinEvents.Invoke();
        _playing = false;
    }
    public void Lose()
    {
        _deathObject.gameObject.SetActive(true);
        _deathObject.transform.parent = null;

        gameObject.SetActive(false);
    }
    public void StartGame()
    {
        _playing = true;
    }

    public void ChangeWeapon(int weaponId)
    {
        for (int i = 0; i < _guns.Length; i++)
            _guns[i].gameObject.SetActive(false);

        _guns[weaponId].gameObject.SetActive(true);
        GunId = weaponId;

        _leftGun = _guns[weaponId].GetLeftGun();
        _rightGun = _guns[weaponId].GetRightGun();
    }

    private void SetDirection()
    {
        _verticalDirection = _variableJoystick.Vertical;
        _horizontalDirection = _variableJoystick.Horizontal;

        if (IsAttack() == false)
        {
            _direction = Vector3.forward * _verticalDirection + Vector3.right * _horizontalDirection;
            return;
        }
        
        if(IsSoloTarget() == true)
        {
            Transform target = null;

            if (_rightGun.Attack == true) { target = _rightGun.Target; }
            if (_leftGun.Attack == true) { target = _leftGun.Target; }

            _direction = (target.position - transform.position).normalized;
            return;
        }

        Transform target1 = _rightGun.Target;
        Transform target2 = _leftGun.Target;

        float dirX = (_rightGun.Target.transform.position.x + _leftGun.Target.transform.position.x) / 2;
        float dirZ = (_rightGun.Target.transform.position.z + _leftGun.Target.transform.position.z) / 2;

        _direction = (new Vector3(dirX, 0, dirZ) - transform.position).normalized;
    }

    private void SetVelocity()
    { 
        Vector3 dir = Vector3.forward * _verticalDirection + Vector3.right * _horizontalDirection;
        _rb.velocity = dir * _moveSpeed * Time.fixedDeltaTime;
    } 

    private void Rotate()
    {
        Vector3 direction = _direction.normalized;
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
        transform.rotation = Quaternion.Lerp(transform.rotation, lookRotation, Time.deltaTime * _rotateSpeed);
    }

    private bool IsAttack()
    {
        if (_rightGun.Attack == false && _leftGun.Attack == false)
            return false;
        else
            return true;
    }
     
    private bool IsSoloTarget()
    {
        if (_rightGun.Attack == true && _leftGun.Attack == true)
        {
            if (_rightGun.Target == _leftGun.Target)
                return true;
            else
                return false;
        }
        else
            return true;
    }

    private enum State
    {
        Idle,
        Move, 
        Attack
    }
}
