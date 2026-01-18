using UnityEngine;
using UnityEngine.Events;

public class Squad : MonoBehaviour
{
    [SerializeField] private Enemy[] _enemies = new Enemy[3];
    [SerializeField] private UnityEvent _onDieSquad;
    private void Update()
    {
        for (int i = 0; i < _enemies.Length; i++)
        {
            if (_enemies[i].Agred == true)
                Agred();
        }

        for (int i = 0; i < _enemies.Length; i++)
        {
            if (_enemies[i].gameObject.active == true)
                return;

            if (_enemies[i].gameObject.active == false && i == _enemies.Length - 1)
                _onDieSquad.Invoke();
        }
    }

    private void Agred()
    {
        for(int i = 0; i < _enemies.Length; i++)
        {
            _enemies[i].Agred = true;
        }
    }
}
