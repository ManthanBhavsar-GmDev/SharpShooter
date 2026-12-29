using UnityEngine;

public class Weapon : MonoBehaviour
{
    RaycastHit hit;
    [SerializeField] GameObject hitFx;
    [SerializeField] ParticleSystem muzzleFx;
    [SerializeField] LayerMask layerMask;

    public void Shoot(WeaponSO weaponSO)
    {
        if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, Mathf.Infinity,layerMask,QueryTriggerInteraction.Ignore))
        {

            muzzleFx.Play();
            Debug.Log("Hit to " + hit.transform.name);
            Instantiate(hitFx, hit.point, Random.rotation);
            EnemyHealth em = hit.transform.gameObject.GetComponent<EnemyHealth>();
            em?.TakeDamage(weaponSO.damage);
            

        }
    }

    

}
