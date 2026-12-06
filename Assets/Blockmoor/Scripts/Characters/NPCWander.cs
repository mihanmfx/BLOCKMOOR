using UnityEngine;
using UnityEngine.AI;

namespace Blockmoor
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class NPCWander : MonoBehaviour
    {
        public float wanderRadius = 18f;
        public float waitTime = 2f;
        NavMeshAgent agent;
        float waitTimer;

        void Awake() { agent = GetComponent<NavMeshAgent>(); }

        void Start() { PickDestination(); }

        void Update()
        {
            if (agent.pathPending || agent.remainingDistance > agent.stoppingDistance)
                return;

            waitTimer += Time.deltaTime;
            if (waitTimer >= waitTime)
            {
                waitTimer = 0f;
                PickDestination();
            }
        }

        void PickDestination()
        {
            Vector3 random = transform.position +
                Random.insideUnitSphere * wanderRadius;
            if (NavMesh.SamplePosition(random, out NavMeshHit hit,
                wanderRadius, NavMesh.AllAreas))
                agent.SetDestination(hit.position);
        }
    }
}
