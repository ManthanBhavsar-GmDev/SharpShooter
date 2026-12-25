using UnityEngine;

public class Weapon : MonoBehaviour
{
    RaycastHit hit;
    [SerializeField] WeaponSO weaponSO;
    [SerializeField] ParticleSystem muzzleFx;
    [SerializeField] GameObject hitFx;
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            
            muzzleFx.Play();
            
            if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, Mathf.Infinity))
            {
                Instantiate(hitFx, hit.point, Random.rotation);
                EnemyHealth em=hit.transform.gameObject.GetComponent<EnemyHealth>();
                if (em)
                {
                    em.TakeDamage(weaponSO.damage);
                }
                
            }
        }

    }

}
