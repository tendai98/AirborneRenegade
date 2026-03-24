using UnityEngine;
using System.Collections.Generic;

namespace PROJECT_ACE_SIM{

    public class Radar : MonoBehaviour {

        public AudioSource targetLockTone;
        public List<string> airThreats;
        public List<string> groundThreats;
        public List<string> radarThreats;
        public Transform radarPivot;
        public HOTAS hotasInterface;

        public float X_AXIS_RADAR_SCAN = 20f;
        public float Y_AXIS_RADAR_SCAN = 24f;
        public float ANGLE_INCREMENT = 2f;
        public bool isRadarLocked = false;
        private bool isTonePlaying = false;
        public string radarMode;

        private const string AG_STRIKE_MODE = "01";
        private const string AA_STRIKE_MODE = "10";
        private const string NAV_STRIKE_MODE =  "00";
        
        private float y = 0f;
        private float x = 0f;
        private float startTimestamp = 0f;
        private float scanDuration = 0.001f;

        void Start () {
            airThreats = new List<string>();
            groundThreats = new List<string>();
            radarThreats = new List<string>();
            startTimestamp = Time.time;
            x = -X_AXIS_RADAR_SCAN;
            y = -Y_AXIS_RADAR_SCAN;
        }
        
        void Update () {
            RunRadar();
        }


    /* Methods that operate the radar */

        void RunRadar(){
            if(!isRadarLocked){
                XScan();
                YScan();
                PositionRadarBeam();
            }
            ControlRadar();
            ClearGhostLocks();
        }

        void XScan(){
            x = (x >= X_AXIS_RADAR_SCAN) ? -X_AXIS_RADAR_SCAN : x;
        }

        void YScan(){
            y += GetTimedIncrement();
            if((y >= Y_AXIS_RADAR_SCAN)){
                y = -Y_AXIS_RADAR_SCAN;
                x += ANGLE_INCREMENT;
            }
        }

        void PositionRadarBeam(){
            transform.localEulerAngles = new Vector3(x,y,0);
        }


        float GetTimedIncrement(){
            if((Time.time - startTimestamp) >= scanDuration){
                startTimestamp = Time.time;
                return ANGLE_INCREMENT;
            }else{
                return 0f;
            }
        }

        void ControlRadar(){

            // Radar Pivot
            // Allocate on Button to control pivot point
            /*if(Input.GetKeyDown(KeyCode.W)){
                radarPivot.transform.localEulerAngles = new Vector3(-20, 0, 0);
            }else if(Input.GetKeyDown(KeyCode.A)){
                radarPivot.transform.localEulerAngles = new Vector3(0, -20, 0);
            }else if(Input.GetKeyDown(KeyCode.D)){
                radarPivot.transform.localEulerAngles = new Vector3(0, 20, 0);
            }else if(Input.GetKeyDown(KeyCode.S)){
                radarPivot.transform.localEulerAngles = new Vector3(20, 0, 0);
            }else if(Input.GetKeyDown(KeyCode.C)){
                radarPivot.transform.localEulerAngles = new Vector3(0, 0, 0);
            }*/

            // Control radar beam scan volume
            // Allocate one buttton and a counter system to select Scan Modes
            if(Input.GetKeyDown(KeyCode.W)){    // Full Scan
                X_AXIS_RADAR_SCAN = 20f;
                Y_AXIS_RADAR_SCAN = 24f;
            }else if(Input.GetKeyDown(KeyCode.A)){  // 3/4 Scan
                X_AXIS_RADAR_SCAN = 15f;
                Y_AXIS_RADAR_SCAN = 18f;
            }else if(Input.GetKeyDown(KeyCode.D)){  // 1/2 Scan
                X_AXIS_RADAR_SCAN = 10f;
                Y_AXIS_RADAR_SCAN = 12f;
            }else if(Input.GetKeyDown(KeyCode.S)){  // 1/4 Scan
                X_AXIS_RADAR_SCAN = 5f;
                Y_AXIS_RADAR_SCAN = 6f;
            }else if(Input.GetKeyDown(KeyCode.C)){ // 1/2 Vertical Scan
                X_AXIS_RADAR_SCAN = 10f;
                Y_AXIS_RADAR_SCAN = 0f;
            }
            else if(Input.GetKeyDown(KeyCode.X)){  // 3/4 Horizontal Scan
                X_AXIS_RADAR_SCAN = 0f;
                Y_AXIS_RADAR_SCAN = 18f;
            }

        }

        void ClearGhostLocks(){
            switch(radarMode){
                case AA_STRIKE_MODE:
                    if(airThreats.Count == 0){
                        isRadarLocked = false;
                    }
                    break;

                case AG_STRIKE_MODE:
                    if(groundThreats.Count == 0){
                        isRadarLocked = false;
                    }
                    break;

                case NAV_STRIKE_MODE:
                    if(radarThreats.Count == 0){
                        isRadarLocked = false;
                    }
                    break;
            }
        }

        void OnTriggerEnter(Collider detection)
        {
            try{
                // signals include track[0] = object_id and track[1] = type of object

                string [] track = detection.tag.Split('-');
                if(track.Length == 2){
                    switch(track[1]){
                        case "AIR":
                            if(!isTonePlaying){
                                targetLockTone.Play();
                            }

                            if(radarMode == AA_STRIKE_MODE){
                                isRadarLocked = true;
                            }
                            airThreats.Add(detection.tag);
                            break;

                        case "GROUND":
                            if(!isTonePlaying){
                                targetLockTone.Play();
                            }

                            if(radarMode == AG_STRIKE_MODE){
                                isRadarLocked = true;
                            }
                            groundThreats.Add(detection.tag);
                            break;

                        case "RADAR":
                            if(!isTonePlaying){
                                targetLockTone.Play();
                            }

                            if(radarMode == NAV_STRIKE_MODE){
                                isRadarLocked = true;
                            }
                            radarThreats.Add(detection.tag);
                            break;
                    }
                }
            }catch{}
        }

        void OnTriggerStay(Collider detection){}

        void OnTriggerExit(Collider detection)
        {

            try{
                string [] track = detection.tag.Split('-');
                if(track.Length == 2){
                    switch(track[1]){
                        case "AIR":
                            if(airThreats.Contains(detection.tag)){
                                airThreats.Remove(detection.tag);
                            }
                            if(radarMode == AA_STRIKE_MODE){
                                isRadarLocked = false;
                            }
                            isTonePlaying = false;
                            targetLockTone.Stop();
                            break;

                        case "GROUND":
                            if(groundThreats.Contains(detection.tag)){
                                groundThreats.Remove(detection.tag);
                            }
                            if(radarMode == AG_STRIKE_MODE){
                                isRadarLocked = false;
                            }
                            isTonePlaying = false;
                            targetLockTone.Stop();
                            break;

                        case "RADAR":
                            if(radarThreats.Contains(detection.tag)){
                                radarThreats.Remove(detection.tag);
                            }
                            if(radarMode == NAV_STRIKE_MODE){
                                isRadarLocked = false;
                            }
                            isTonePlaying = false;
                            targetLockTone.Stop();
                            break;
                    }
                }
            }catch{}
        }
    }

}