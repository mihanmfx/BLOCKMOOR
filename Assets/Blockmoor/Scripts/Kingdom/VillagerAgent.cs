using UnityEngine;
using UnityEngine.AI;

namespace Blockmoor {
    [RequireComponent(typeof(NavMeshAgent))]
    public class VillagerAgent : MonoBehaviour {
        public Transform[] dailyStops;
        public float waitAtStop=4f;
        NavMeshAgent agent; int index; float wait;
        void Start(){agent=GetComponent<NavMeshAgent>();ChooseStop();}
        void Update(){
            if(!agent.pathPending && agent.remainingDistance<.5f){
                wait+=Time.deltaTime;
                if(wait>=waitAtStop){wait=0;ChooseStop();}
            }
        }
        void ChooseStop(){if(dailyStops==null||dailyStops.Length==0)return;index=(index+1)%dailyStops.Length;agent.SetDestination(dailyStops[index].position);}
    }
}
