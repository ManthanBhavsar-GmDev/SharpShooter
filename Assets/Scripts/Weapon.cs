using UnityEngine;

public class Weapon : MonoBehaviour
{
    RaycastHit hit;
    
    /// <summary>
    /// Update is called every frame, if the MonoBehaviour is enabled.
    /// </summary>
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, Mathf.Infinity))
            {
                Debug.Log(hit.transform.gameObject.name);
                EnemyHealth em=hit.transform.gameObject.GetComponent<EnemyHealth>();
                if (em)
                {
                    em.TakeDamage(1);
                }
            }
        }

    }

}
