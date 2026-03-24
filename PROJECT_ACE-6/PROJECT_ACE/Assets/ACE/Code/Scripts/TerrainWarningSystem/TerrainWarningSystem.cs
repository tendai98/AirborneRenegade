using UnityEngine;

namespace PROJECT_ACE_SIM{

    public class TerrainWarningSystem : MonoBehaviour
    {
        public AudioSource pullUpAlert;
        public AudioSource altitudeAlert;
        public Transform airplaneTransform;
        public HOTAS hotasInterface;
        public bool warningSystemIsEnabled = false;
        private float MIN_ALTITUDE = 200f;
        private float CRITICAL_ALTITUDE = 150f;

        void Start(){
            pullUpAlert = GetComponent<AudioSource>();
        }

        void Update(){
            enableAltitudeWarning();
        }

        private void enableAltitudeWarning(){
            if(warningSystemIsEnabled){
                if(MIN_ALTITUDE > airplaneTransform.position.y && airplaneTransform.position.y > CRITICAL_ALTITUDE){
                    if(!altitudeAlert.isPlaying){
                        altitudeAlert.Play();
                        pullUpAlert.Stop();
                    }
                }else if(CRITICAL_ALTITUDE > airplaneTransform.position.y){
                    if(!pullUpAlert.isPlaying){
                        pullUpAlert.Play();
                        altitudeAlert.Stop();
                    }
                }else{
                    pullUpAlert.Stop();
                    altitudeAlert.Stop();
                }
            }

            if(!warningSystemIsEnabled && airplaneTransform.position.y > MIN_ALTITUDE){
                warningSystemIsEnabled = true;
            }
        
        }
    }
}