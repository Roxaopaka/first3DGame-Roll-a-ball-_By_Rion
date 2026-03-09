using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SocialPlatforms.Impl;

public class NavM : MonoBehaviour
{
    public GameObject playerLocation;
    private NavMeshAgent navMeshAgent; 
    private int speeds = 4; 
    public PlayerController code;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        print(navMeshAgent.speed);
        print(speeds);
        navMeshAgent.speed = speeds;
        print(navMeshAgent.speed);

    }

    // Update is called once per frame
    void Update()
    {
        if (playerLocation != null)
        {
            navMeshAgent.SetDestination(playerLocation.transform.position);
            
        }
        navMeshAgent.speed = (int)((code.score)/2+speeds);
        print(navMeshAgent.speed);

        if (code.score == 8)
        {
            Destroy(this.gameObject);
        }
        
    }
}
