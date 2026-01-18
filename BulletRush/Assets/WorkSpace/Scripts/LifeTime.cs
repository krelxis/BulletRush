using UnityEngine;

public class LifeTime : MonoBehaviour
{
    [SerializeField] private float _lifeTimeInSecondsMax;
    private float _lifeTimeInSeconds;

    private void Update()
    {
        _lifeTimeInSeconds += Time.deltaTime;

        if (_lifeTimeInSeconds >= _lifeTimeInSecondsMax)
            gameObject.SetActive(false);
    }
}
