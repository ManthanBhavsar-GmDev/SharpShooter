using UnityEngine;

public class Bots : MonoBehaviour
{
    [SerializeField] GameObject target;
    EnemyHealth em;
    UnityEngine.AI.NavMeshAgent agent;
    const string PLAYER_TAG = "Player";
    void Awake()
    {
        agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        em = GetComponent<EnemyHealth>();
    }

    
    
    void Update()
    {
        agent.SetDestination(target.transform.position);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag(PLAYER_TAG))
        {
            em.SelfDestroy();
        }
    }
}
