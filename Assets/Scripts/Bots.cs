using UnityEngine;

public class Bots : MonoBehaviour
{
    [SerializeField] GameObject target;
    UnityEngine.AI.NavMeshAgent agent;
    void Awake()
    {
        agent = GetComponent<UnityEngine.AI.NavMeshAgent>();

    }

    
    
    void Update()
    {
        agent.SetDestination(target.transform.position);
    }
}
