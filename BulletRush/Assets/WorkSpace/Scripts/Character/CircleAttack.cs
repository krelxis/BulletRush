using UnityEngine;
using UnityEngine.Events;

public class CircleAttack : MonoBehaviour
{
    [Header("SETTINGS")]
    [SerializeField] private float _growSpeed;
    private float _visualScale;

    [SerializeField] private float _explodeTime;
    private float _explodeSpeed;
    private float _explodeScale;

    [Header("CIRCLE ATTACK")]
    [SerializeField] private GameObject _visualAttack;
    [SerializeField] private GameObject _explodeAttack;

    [Header("MODELS")]
    [SerializeField] private PlayerController _playerMain;
    [SerializeField] private GameObject _playableModel;
    [SerializeField] private GameObject _animationModel;
    [SerializeField] private GameObject[] _guns = new GameObject[3];

    private State _state = State.Idle;

    private VariableJoystick _variableJoystick; 

    private void Start()
    {
        _variableJoystick = GameManager.Instance.Joystick;
        _state = State.Grow; 
    }

    private void Update()
    {
        if(_state == State.Idle)
        {
            if (_variableJoystick.Moved == true)
                _state = State.Grow;
        }

        if(_state == State.Grow)
        {
            if (_variableJoystick.Moved == true) { Grow(); }
            else { StopGrow(); }
        }

        if(_state == State.Explode)
        {
            if (_explodeAttack.transform.localScale.x < _visualScale) { Explode(); }
            else { StopExplode(); }
        }
    }

    private void Grow()
    {
        _visualAttack.gameObject.SetActive(true);

        if (_visualScale > 3) { return; }

        _visualScale += (Time.deltaTime * _growSpeed);
        _visualAttack.transform.localScale = new Vector3(_visualScale, _visualScale, _visualScale);
    }

    private void StopGrow()
    {
        _state = State.Explode;
        _visualAttack.gameObject.SetActive(false);
        _visualAttack.transform.localScale = new Vector3(0, 0, 0);

        _explodeSpeed = _visualScale / _explodeTime;
    }

    private void Explode()
    {
        _explodeAttack.gameObject.SetActive(true);

        _explodeScale += (Time.deltaTime * _explodeSpeed);
        _explodeAttack.transform.localScale = new Vector3(_explodeScale, _explodeScale, _explodeScale);

        _playableModel.gameObject.SetActive(false);
        _animationModel.gameObject.SetActive(true);

        for (int i = 0; i < _guns.Length; i++)
            _guns[i].gameObject.SetActive(false);

        _guns[_playerMain.GunId].gameObject.SetActive(true);
    }

    private void StopExplode()
    {
        _visualAttack.gameObject.SetActive(false);
        _explodeAttack.gameObject.SetActive(false);

        _explodeScale = 0;
        _visualScale = 0;

        _state = State.Idle;
        _explodeAttack.transform.localScale = new Vector3(0, 0, 0);

        _playableModel.gameObject.SetActive(true);
        _animationModel.gameObject.SetActive(false);
    }

    enum State
    {
        Idle, 
        Grow, 
        Explode
    }
}
