using UnityEngine;

namespace Blockmoor {
    [RequireComponent(typeof(Rigidbody))]
    public class BMWM4VehicleController : MonoBehaviour {
        public float acceleration=22f, maxSpeed=42f, steering=85f, brakeForce=30f;
        public Transform driverSeat;
        Rigidbody rb; bool driving;
        void Awake(){rb=GetComponent<Rigidbody>();rb.mass=1650;rb.drag=.08f;rb.angularDrag=1.8f;}
        void Update(){
            if(Input.GetKeyDown(KeyCode.E)) driving=!driving;
            if(!driving)return;
            float steer=Input.GetAxis("Horizontal"), throttle=Input.GetAxis("Vertical");
            if(rb.velocity.magnitude<maxSpeed) rb.AddForce(transform.forward*throttle*acceleration,ForceMode.Acceleration);
            transform.Rotate(0,steer*steering*Time.deltaTime*Mathf.Clamp01(rb.velocity.magnitude/5f),0);
            if(Input.GetKey(KeyCode.Space)) rb.AddForce(-rb.velocity.normalized*brakeForce,ForceMode.Acceleration);
        }
        public void EnterVehicle(Transform player){driving=true;if(driverSeat)player.position=driverSeat.position;}
        public void ExitVehicle(){driving=false;}
    }
}
