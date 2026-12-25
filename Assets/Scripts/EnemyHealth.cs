using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] int health = 3;
    [SerializeField] GameObject explosionFX;
    [SerializeField] Vector3 explosionOffset;
    void Update()
    {
        if(health <= 0)
        {
            Instantiate(explosionFX,transform.position + explosionOffset,Quaternion.identity);
            Destroy(gameObject);
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
    }
}
