using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public VariableJoystick Joystick;

    public List<Enemy> Enemies = new List<Enemy>();

    [SerializeField] private Text _enemyMax;
    private float _enemyCount;

    [SerializeField] private Text _enemyKilled;
    private float _enemyKilledCount;

    [SerializeField] private Text _coins;
    private int _coinsCount;

    [SerializeField] private Slider _killSlider;
    [SerializeField] private Text _killsText;

    [Space(10)]
    public GameObject ShitContainer;

    [SerializeField] private UnityEvent _onStartPlayEvents;
    [SerializeField] private UnityEvent _onWinEvents;
    [SerializeField] private UnityEvent _onLoseEvents;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    public void StartPlay()
    {
        _onStartPlayEvents.Invoke();
    }

    public void Lose()
    {
        _onLoseEvents.Invoke();
    }

    public void Win()
    {
        _onWinEvents.Invoke();
    }

    public bool HasEnemy()
    {
        if (Enemies.Count <= 0)
            return false;
        else
            return true;
    }

    public void AddEnemy(Enemy enemy) 
    { 
        Enemies.Add(enemy);
        _enemyCount++;

        _enemyMax.text = _enemyCount.ToString();

        _killSlider.maxValue = _enemyCount;
    } 

    public void KillEnemy(Enemy enemy)
    {
        Enemies.Remove(enemy);

        _enemyKilledCount++;
        _enemyKilled.text = _enemyKilledCount.ToString();

        _killSlider.value = _enemyKilledCount;

        int precent = Mathf.CeilToInt((100 / _enemyCount) * _enemyKilledCount);
        _killsText.text = precent.ToString() + "%";
    }

    public void AddCoin()
    {
        _coinsCount++;
        _coins.text = _coinsCount.ToString();
    }

    public Enemy GetNearbyEnemy(Vector3 pos)
    {
        Enemy nearbyEnemy = Enemies[0];

        for(int i = 1; i < Enemies.Count; i++)
        {
            if (Enemies[i].gameObject.active == false)
                continue;

            float dist = Vector3.Distance(pos, Enemies[i].transform.position); 
            float lastDist = Vector3.Distance(pos, nearbyEnemy.transform.position);

            if (dist < lastDist)
                nearbyEnemy = Enemies[i];
        }

        return nearbyEnemy;
    }
}
