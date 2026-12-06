using UnityEngine;
using UnityEngine.AI;

namespace Blockmoor {
    public class BossHealth : MonoBehaviour {
        public float maxHealth=600, attackDamage=25, attackRange=3, attackCooldown=2.5f;
        public float Health {get;private set;}
        Transform target; float nextAttack; NavMeshAgent agent;
        void Start(){Health=maxHealth;agent=GetComponent<NavMeshAgent>();var p=GameObject.FindGameObjectWithTag("Player");if(p)target=p.transform;}
        void Update(){
            if(!target)return;
            float d=Vector3.Distance(transform.position,target.position);
            if(agent && d<28)agent.SetDestination(target.position);
            if(d<attackRange&&Time.time>nextAttack){nextAttack=Time.time+attackCooldown;var hp=target.GetComponent<Health>();if(hp)hp.TakeDamage(attackDamage);}
        }
        public void TakeDamage(float amount){Health=Mathf.Max(0,Health-amount);if(Health<=0)Destroy(gameObject);}
    }
}
