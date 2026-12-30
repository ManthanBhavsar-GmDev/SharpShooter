using UnityEngine;
using UnityEngine.SceneManagement;
public class Bots : MonoBehaviour
{
    [SerializeField] GameObject target;
    EnemyHealth em;
    PlayerHealth ph;
    UnityEngine.AI.NavMeshAgent agent;
    const string PLAYER_TAG = "Player";
    void Awake()
    {
        agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        em = GetComponent<EnemyHealth>();
    }
    void Start()
    {
        ph = FindFirstObjectByType<PlayerHealth>();
    }
    void Update()
    {
        agent.SetDestination(target.transform.position);
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag(PLAYER_TAG))
        {
            ph.TakeDamage(4);
            em.SelfDestroy();
        }
        
    }
    
}
