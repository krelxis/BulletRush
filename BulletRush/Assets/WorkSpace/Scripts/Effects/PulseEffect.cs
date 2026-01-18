using UnityEngine;
using UnityEngine.Events;
using DG.Tweening;

public class PulseEffect : TweenEffect
{
    [SerializeField] private bool _pulseOnStart;
    [SerializeField] private float _pulseSpeed;

    [SerializeField] private Vector3 _topScale;
    [SerializeField] private Vector3 _bottomScale;

    private bool _cycle;

    public State _state = State.Idle;
    public PulseState _pulseState = PulseState.GoTop;

    public override void Start()
    {
        base.Start();

        if (_pulseOnStart == true)
            StartPulse();
    }

    private void Update()
    {
        if(_state == State.Idle)
        {

        }

        if (_state == State.Pulse)
            CycleController();

        if(_state == State.Dead)
        {

        }
    }

    public void StartPulse()
    {
        Pulse();
        _pulseState = PulseState.GoTop;
        _state = State.Pulse;
    } 

    public void StopPulse()
    {
        _state = State.Idle;
    }

    private void Pulse()
    {
        Sequence = DOTween.Sequence();
        Sequence.Append(transform.DOScale(_topScale, _pulseSpeed).SetEase(Ease.OutQuad));
        Sequence.Append(transform.DOScale(_bottomScale, _pulseSpeed).SetEase(Ease.InQuad)); 
    }

    private void CycleController()
    {
        if(transform.localScale == _bottomScale )
            Pulse();
    }

    public enum State
    {
        Idle, 
        Pulse, 
        Dead
    } 

    public enum PulseState
    {
        GoTop, 
        GoBottom
    }
}
