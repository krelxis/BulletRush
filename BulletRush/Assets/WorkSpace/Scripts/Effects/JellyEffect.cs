using UnityEngine;
using UnityEngine.Events;
using DG.Tweening;

public class JellyEffect : TweenEffect
{
    [SerializeField] private float _changeTime;
    [SerializeField] private bool _activateOnStart;

    [Space(10)]
    [SerializeField] private Vector3 _startScale;
    [SerializeField] private Vector3 _defaultScale;
    [SerializeField] private Vector3 _increasedScale;

    [SerializeField] private float _activateDelay;
    [SerializeField] private UnityEvent _onActivateEvents;

    public override void Start()
    {
        base.Start();
        transform.localScale = _startScale;

        if (_activateOnStart == true)
            ActivateObject();
    }

    private void Update()
    {
        if (transform.localScale == _defaultScale)
            _onActivateEvents.Invoke();
    }

    public void ActivateObject()
    {
        Sequence = DOTween.Sequence();
        Sequence.Append(transform.DOScale(_increasedScale, _changeTime).SetEase(Ease.OutQuad));
        Sequence.Append(transform.DOScale(_defaultScale, _changeTime).SetEase(Ease.OutQuad));
    } 
    public void DeactivateObject()
    {
        Sequence = DOTween.Sequence();
        Sequence.Append(transform.DOScale(0, _changeTime).SetEase(Ease.OutQuad));
    }

    private void OnEnable()
    {
        if (_activateOnStart == true)
            ActivateObject();
    }

    private void OnDisable()
    {
        transform.localScale = Vector3.zero;
    }
}
