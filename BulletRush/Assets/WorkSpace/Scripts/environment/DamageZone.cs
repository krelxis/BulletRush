using UnityEngine;

public class DamageZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.GetComponent<Enemy>() == false) { return; }

        other.gameObject.GetComponent<Health>().ApplyDamage(1);
    }
}
