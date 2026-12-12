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
        private string radarStatus = "CLEAR";
        public string radarScanMode = "3-4-H-SCAN";
        public string radarPivotPosition = "CENTER";

        
        private const string VTS_20_POS = "VTS-20";
        private const string HZS_20_POS = "HZS-20";
        private const string HZS20_POS = "HZS20";
        private const string VTS20_POS = "VTS20";
        private const string CENTER_POS = "CENTER";

        private const string FULL_SCAN_MODE ="FULL-SCAN";
        private const string _3_4_MODE ="3-4-SCAN";
        private const string _1_2_MODE ="1-2-SCAN";
        private const string _1_4_V_MODE ="1-4-V-SCAN";
        private const string _1_2_V_MODE ="1-2-V-SCAN";
        private const string _3_4_H_MODE ="3-4-H-SCAN";
        

        public float X_AXIS_RADAR_SCAN = 0f;
        public float Y_AXIS_RADAR_SCAN = 18f;
        public float ANGLE_INCREMENT = 2f;
        public bool isRadarLocked = false;
        private bool isTonePlaying = false;
        private bool isRadarSOI = true;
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
            CheckSOIState();
        }


    /* Methods that operate the radar */

        private void CheckSOIState(){
            if(!isRadarSOI){
                targetLockTone.Stop();
            }
        }

        public void SetRadarSOI(bool soiState){
            if(!soiState){
                isRadarLocked = false;
            }
            isRadarSOI = soiState;
        }
        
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
            if(Input.GetKeyDown(KeyCode.Y)){
                radarPivot.transform.localEulerAngles = new Vector3(-20, 0, 0);
                radarPivotPosition = VTS_20_POS;
            }else if(Input.GetKeyDown(KeyCode.U)){
                radarPivot.transform.localEulerAngles = new Vector3(0, -20, 0);
                radarPivotPosition = HZS_20_POS;
            }else if(Input.GetKeyDown(KeyCode.I)){
                radarPivot.transform.localEulerAngles = new Vector3(0, 20, 0);
                radarPivotPosition = HZS20_POS;
            }else if(Input.GetKeyDown(KeyCode.O)){
                radarPivot.transform.localEulerAngles = new Vector3(20, 0, 0);
                radarPivotPosition = VTS20_POS;
            }else if(Input.GetKeyDown(KeyCode.P)){
                radarPivot.transform.localEulerAngles = new Vector3(0, 0, 0);
                radarPivotPosition = CENTER_POS;
            }

            // Control radar beam scan volume
            // Allocate one buttton and a counter system to select Scan Modes
            if(Input.GetKeyDown(KeyCode.G)){    // Full Scan
                X_AXIS_RADAR_SCAN = 20f;
                Y_AXIS_RADAR_SCAN = 24f;
                radarScanMode = FULL_SCAN_MODE;
            }else if(Input.GetKeyDown(KeyCode.H)){  // 3/4 Scan
                X_AXIS_RADAR_SCAN = 15f;
                Y_AXIS_RADAR_SCAN = 18f;
                radarScanMode = _3_4_MODE;
            }else if(Input.GetKeyDown(KeyCode.J)){  // 1/2 Scan
                X_AXIS_RADAR_SCAN = 10f;
                Y_AXIS_RADAR_SCAN = 12f;
                radarScanMode = _1_2_MODE;
            }else if(Input.GetKeyDown(KeyCode.K)){  // 1/4 Scan
                X_AXIS_RADAR_SCAN = 5f;
                Y_AXIS_RADAR_SCAN = 6f;
                radarScanMode = _1_4_V_MODE;
            }else if(Input.GetKeyDown(KeyCode.L)){ // 1/2 Vertical Scan
                X_AXIS_RADAR_SCAN = 10f;
                Y_AXIS_RADAR_SCAN = 0f;
                radarScanMode = _1_2_V_MODE;
            }
            else if(Input.GetKeyDown(KeyCode.F)){  // 3/4 Horizontal Scan
                X_AXIS_RADAR_SCAN = 0f;
                Y_AXIS_RADAR_SCAN = 18f;
                radarScanMode = _3_4_H_MODE;
            }
        }

        void ClearGhostLocks(){
            switch(radarMode){
                case AA_STRIKE_MODE:
                    if(airThreats.Count == 0){
                        isRadarLocked = false;
                        radarStatus = "CLEAR";
                    }
                    break;

                case AG_STRIKE_MODE:
                    if(groundThreats.Count == 0){
                        isRadarLocked = false;
                        radarStatus = "CLEAR";   
                    }
                    break;

                case NAV_STRIKE_MODE:
                    if(radarThreats.Count == 0){
                        isRadarLocked = false;
                        radarStatus = "CLEAR";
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
                            if(!isTonePlaying && radarMode == AA_STRIKE_MODE && isRadarSOI){
                                targetLockTone.Play();
                            }

                            // Control radar Locking using SOI 
                            if(radarMode == AA_STRIKE_MODE && isRadarSOI){
                                isRadarLocked = true;
                            }
                            airThreats.Add(detection.tag);
                            radarStatus = "LOCK";
                            break;

                        case "GROUND":
                            if(!isTonePlaying && radarMode == AG_STRIKE_MODE && isRadarSOI){
                                targetLockTone.Play();
                            }

                            if(radarMode == AG_STRIKE_MODE && isRadarSOI){
                                isRadarLocked = true;
                            }
                            groundThreats.Add(detection.tag);
                            radarStatus = "LOCK";
                            break;

                        case "RADAR":
                            if(!isTonePlaying && radarMode == NAV_STRIKE_MODE && isRadarSOI){
                                targetLockTone.Play();
                            }

                            if(radarMode == NAV_STRIKE_MODE && isRadarSOI){
                                isRadarLocked = true;
                            }
                            radarStatus = "LOCK";
                            radarThreats.Add(detection.tag);
                            break;
                    }
                }
            }catch{}
        }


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
                            if(radarMode == AA_STRIKE_MODE && isRadarSOI){
                                isRadarLocked = false;
                            }
                            isTonePlaying = false;
                            targetLockTone.Stop();
                            radarStatus = "CLEAR";
                            break;

                        case "GROUND":
                            if(groundThreats.Contains(detection.tag)){
                                groundThreats.Remove(detection.tag);
                            }
                            if(radarMode == AG_STRIKE_MODE && isRadarSOI){
                                isRadarLocked = false;
                            }
                            isTonePlaying = false;
                            targetLockTone.Stop();
                            radarStatus = "CLEAR";
                            break;

                        case "RADAR":
                            if(radarThreats.Contains(detection.tag)){
                                radarThreats.Remove(detection.tag);
                            }
                            if(radarMode == NAV_STRIKE_MODE && isRadarSOI){
                                isRadarLocked = false;
                            }
                            isTonePlaying = false;
                            targetLockTone.Stop();
                            radarStatus = "CLEAR";
                            break;
                    }
                }
            }catch{}
        }

        public string GetRadarScanMode(){
            return radarScanMode;
        }

        public string GetRadarPivotPosition(){
            return radarPivotPosition;
        }

        public string GetRadarStatus(){
            return radarStatus;
        }
    }

}