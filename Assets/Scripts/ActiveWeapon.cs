using UnityEngine;

public class ActiveWeapon : MonoBehaviour
{
    Weapon weapon;
    float initTime;
    [SerializeField] WeaponSO weaponSO;

   
    void Start()
    {
        initTime = 0;
        weapon = FindFirstObjectByType<Weapon>();
    }
    
    void Update()
    {
        initTime += Time.deltaTime;
        if (Input.GetKey(KeyCode.Mouse0))
        {
            if (initTime >= weaponSO.rateOfFire)
            {
                weapon.Shoot(weaponSO);
                initTime = 0;
            }
            

        }
    }

    public void WeaponSwitch(WeaponSO weaponSO)
    {
        Debug.Log("Weapon Changed! "+ weaponSO.name);

        if(weapon)
        {
            Destroy(weapon.gameObject);
        }
        Weapon newWeapon = Instantiate(weaponSO.weaponPrefab, transform).GetComponent<Weapon>();
        weapon = newWeapon;
        this.weaponSO = weaponSO;
    }
}
