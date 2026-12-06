using UnityEngine;
namespace Blockmoor {
    public class Health : MonoBehaviour {
        public float maxHealth=100;
        public float Current {get;private set;}
        void Awake(){Current=maxHealth;}
        public void TakeDamage(float amount){Current=Mathf.Max(0,Current-amount);if(Current<=0)Debug.Log("Player defeated — respawn flow should be added.");}
        public void Heal(float amount){Current=Mathf.Min(maxHealth,Current+amount);}
    }
}
