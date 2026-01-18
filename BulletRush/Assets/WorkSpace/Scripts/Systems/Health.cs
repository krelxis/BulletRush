using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    [SerializeField] private float _maxHealth;
    private float _health;

    [Space(10)]
    [SerializeField] private bool _needChangeColor;
    [SerializeField] private float _changeColorSpeed;
    [SerializeField] private Gradient _gradient;
    private Color _newColor;

    [Space(10)]
    [SerializeField] private UnityEvent _onGetDamageEvents;
    [SerializeField] private UnityEvent _onDeadEvents;

    private MeshRenderer _meshRenderer;
    private void Start()
    {
        _health = _maxHealth;

        if (_needChangeColor == false) { return; }
        _meshRenderer = GetComponent<MeshRenderer>();
        _newColor = _meshRenderer.material.color;
    }

    private void Update()
    {
        if (_needChangeColor == false) { return; }

        if (_meshRenderer.material.color == _newColor) { return; }

        _meshRenderer.material.color = Color.Lerp(_meshRenderer.material.color, _newColor, _changeColorSpeed * Time.deltaTime);
    }
    public void ApplyDamage(int damage)
    {
        _health -= damage;
        _onGetDamageEvents.Invoke();

        if(_needChangeColor == true)
        {
            ChangeColor();
        }

        if(_health <= 0)
        {
            _onDeadEvents.Invoke();
        }
    } 

    public void SpawnDeathObject(GameObject deathObject)
    {
        deathObject.gameObject.SetActive(true);
        deathObject.transform.parent = GameManager.Instance.ShitContainer.transform; 
    } 

    private void ChangeColor()
    {
        float colorId = (1 / _maxHealth) * _health;
        _newColor = _gradient.Evaluate(colorId);
    }
}
