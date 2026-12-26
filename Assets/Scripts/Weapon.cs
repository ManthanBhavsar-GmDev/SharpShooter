using UnityEngine;

public class Weapon : MonoBehaviour
{
    RaycastHit hit;
    [SerializeField] GameObject hitFx;
    [SerializeField] ParticleSystem muzzleFx;

    public void Shoot(WeaponSO weaponSO)
    {
        if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, Mathf.Infinity))
        {
            muzzleFx.Play();
            Instantiate(hitFx, hit.point, Random.rotation);
            EnemyHealth em = hit.transform.gameObject.GetComponent<EnemyHealth>();
            em?.TakeDamage(weaponSO.damage);
            

        }
    }

    

}
