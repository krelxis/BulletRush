using UnityEngine;

public class GunPickable : MonoBehaviour
{
    [SerializeField] private int _gunId;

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

        PlayerController player = other.gameObject.GetComponent<PlayerController>();
        player.ChangeWeapon(_gunId);

        gameObject.SetActive(false);
    }
}
