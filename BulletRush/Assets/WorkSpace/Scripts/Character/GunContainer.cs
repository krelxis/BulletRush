using UnityEngine;

public class GunContainer : MonoBehaviour
{
    [SerializeField] private Gun _leftGun;
    [SerializeField] private Gun _rightGun;

    public Gun GetLeftGun()
    {
        return _leftGun;
    }

    public Gun GetRightGun()
    {
        return _rightGun;
    }
}
