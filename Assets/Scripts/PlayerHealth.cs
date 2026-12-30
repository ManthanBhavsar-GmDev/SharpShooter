using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] int health = 10;
    void Update()
    {
        if(health <= 0)
        {
            SelfDestroy();
            Exit();
        }
    }

    public void TakeDamage(int damage)
    {
        Debug.Log("Health: " + health);
        health -= damage;
    }

    public void SelfDestroy()
    {
        Destroy(gameObject);
    }

    void Exit()
    {
        Debug.Log("Exit");
        SceneManager.LoadScene("GameOver");  
    }
}
