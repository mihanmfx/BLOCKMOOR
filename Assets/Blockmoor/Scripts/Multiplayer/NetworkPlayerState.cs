using Unity.Netcode;
using UnityEngine;

namespace Blockmoor {
    public class NetworkPlayerState : NetworkBehaviour {
        public NetworkVariable<int> Health = new(100);
        public NetworkVariable<int> Coins = new(0);
        public NetworkVariable<int> KingdomId = new(0);
        public override void OnNetworkSpawn(){
            if(IsOwner) Debug.Log("Local Sheru player spawned over LAN.");
        }
        [ServerRpc] public void AddCoinsServerRpc(int amount){Coins.Value=Mathf.Clamp(Coins.Value+amount,0,999999);}
        [ServerRpc] public void DamageServerRpc(int amount){Health.Value=Mathf.Max(0,Health.Value-amount);}
    }
}
