using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private float _secondsForTurn;
    private float count;

    private void FixedUpdate()
    {
        count += (Time.deltaTime / _secondsForTurn) * 360;
        transform.rotation = Quaternion.Euler(0, transform.rotation.y + count, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.GetComponent<PlayerController>() == false) { return; }

        Dead();
    } 

    private void Dead()
    {
        GameManager.Instance.AddCoin();
        gameObject.SetActive(false);
    }
}
