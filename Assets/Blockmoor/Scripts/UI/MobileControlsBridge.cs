using UnityEngine;
namespace Blockmoor {
    public class MobileControlsBridge : MonoBehaviour {
        public ThirdPersonController player;
        public void Move(float x,float y){if(player)player.MobileMove(new Vector2(x,y));}
        public void Jump(){if(player)SendMessage("MobileJump",SendMessageOptions.DontRequireReceiver);}
    }
}
