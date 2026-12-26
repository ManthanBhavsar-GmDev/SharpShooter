using UnityEngine;

public class WeaponPickup : MonoBehaviour
{
    [SerializeField] WeaponSO weaponSO;
    ActiveWeapon activeWeapon;
    const string PLAYER_TAG = "Player";
    void Start()
    {
        activeWeapon = FindFirstObjectByType<ActiveWeapon>();
    }
    void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag(PLAYER_TAG))
        {
            activeWeapon.WeaponSwitch(weaponSO);
            Destroy(gameObject);
        }
    }
}
