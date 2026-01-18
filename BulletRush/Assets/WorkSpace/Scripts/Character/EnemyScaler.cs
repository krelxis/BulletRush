using UnityEngine;
public class EnemyScaler : MonoBehaviour
{
    [SerializeField] private float _scaleMultiplaer;
    private float _scaleChanger;
    private Vector3 _newScale;

    [SerializeField] private float _decreaseSpeed;

    private void Start()
    {
        _scaleChanger = transform.localScale.x;
        _newScale = transform.localScale;
    }
    private void Update()
    {
        if(transform.localScale.x == _scaleChanger) { return; }

        transform.localScale = Vector3.Lerp(transform.localScale, _newScale, _decreaseSpeed * Time.deltaTime);
    }
    public void ChangeScale()
    {
        _scaleChanger = transform.localScale.x - _scaleMultiplaer;
        _newScale = new Vector3(_scaleChanger, _scaleChanger, _scaleChanger);
    }

}
