using UnityEngine;
using UnityEngine.AI;

namespace Blockmoor {
    [RequireComponent(typeof(NavMeshAgent))]
    public class EnemyAI : MonoBehaviour {
        public float health=40, damage=8, attackRange=2, detectRange=14, attackDelay=1.2f;
        Transform target; NavMeshAgent agent; float nextAttack;
        void Start(){agent=GetComponent<NavMeshAgent>();var p=GameObject.FindGameObjectWithTag("Player");if(p)target=p.transform;}
        void Update(){
            if(!target)return;float d=Vector3.Distance(transform.position,target.position);
            if(d<detectRange){agent.SetDestination(target.position);if(d<attackRange&&Time.time>nextAttack){nextAttack=Time.time+attackDelay;var hp=target.GetComponent<Health>();if(hp)hp.TakeDamage(damage);}}
        }
        public void TakeDamage(float amount){health-=amount;if(health<=0)Destroy(gameObject);}
    }
}
