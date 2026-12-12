using UnityEngine;

namespace PROJECT_ACE_SIM{

    public class TerrainWarningSystem : MonoBehaviour
    {
        public bool enableWarning = false;
        public string currentMode = "";
        public Transform airplaneTransform;
        public HOTAS hotasInterface;
        public bool warningSystemIsEnabled = false;
        private float MIN_ALTITUDE = 200f;
        private float CRITICAL_ALTITUDE = 150f;

        void Update(){
            HandleTWSAndAltitudeWarningSystem();
        }

        private void OnTriggerStay(Collider collider) {
            currentMode = collider.tag.Equals("ground") ? "GROUND-MODE" : "AIR-MODE";
        }

        /* Send information to HUD */
        private void HandleTWSAndAltitudeWarningSystem(){
            if(warningSystemIsEnabled){
                if(MIN_ALTITUDE > airplaneTransform.position.y && airplaneTransform.position.y > CRITICAL_ALTITUDE){
                    enableWarning = true;
                }else if(CRITICAL_ALTITUDE > airplaneTransform.position.y){
                    enableWarning = true;
                }else{
                    enableWarning = false; 
                }

            }

            if(!warningSystemIsEnabled && airplaneTransform.position.y > MIN_ALTITUDE){
                warningSystemIsEnabled = true;
            }
        
        }
    }
}