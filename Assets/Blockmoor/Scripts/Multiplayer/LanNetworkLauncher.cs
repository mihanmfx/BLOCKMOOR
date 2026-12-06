using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;

namespace Blockmoor {
    // Host one device on the LAN; other devices connect to its private IPv4 address.
    public class LanNetworkLauncher : MonoBehaviour {
        public ushort port=7777;
        public void StartHost(){
            var nm=NetworkManager.Singleton;
            if(!nm){Debug.LogError("Add NetworkManager and UnityTransport to the scene.");return;}
            var transport=nm.GetComponent<UnityTransport>();
            transport.SetConnectionData("0.0.0.0",port);
            nm.StartHost();
        }
        public void StartClient(string hostLanIp){
            var nm=NetworkManager.Singleton;
            if(!nm){Debug.LogError("Add NetworkManager and UnityTransport to the scene.");return;}
            var transport=nm.GetComponent<UnityTransport>();
            transport.SetConnectionData(hostLanIp,port);
            nm.StartClient();
        }
        public void Shutdown(){if(NetworkManager.Singleton)NetworkManager.Singleton.Shutdown();}
    }
}
