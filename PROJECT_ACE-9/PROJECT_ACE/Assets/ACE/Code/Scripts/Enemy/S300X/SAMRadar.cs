using UnityEngine;
using System.Collections.Generic;

namespace PROJECT_ACE_SIM {

    public class SAMRadar : MonoBehaviour
    {
        public List<string> airThreats;
        public Transform RadarArrayUnitPivot;
        public float radarArrayUnityRotationSpeed = 1.5f;
        public float fireControlTimeout = 0f;
        public float fireControlEnableTimer = 0f;
        public bool isFireControlEnabled = false;
        public bool isRadarLocked = false;
 
        void Start()
        {
            gameObject.tag = "S300-GROUND-RADAR:SEARCH-MODE";
            airThreats = new List<string>();
            RadarArrayUnitPivot.transform.localEulerAngles = new Vector3(0f, Random.Range(0f, 180f), 0f);
        }

        void Update()
        {
            if(!isRadarLocked){
                RadarArrayUnitPivot.transform.Rotate(0,radarArrayUnityRotationSpeed,0);    
            }    

            if(airThreats.Count == 0 && isRadarLocked){
                isFireControlEnabled = false;
                isRadarLocked = false;
            }

        }


        void OnTriggerEnter(Collider detection)
        {
            try{
                // signals include track[0] = object_id and track[1] = type of object
                string [] track = detection.tag.Split('-');
                if(track.Length == 2){
                    switch(track[1]){
                        case "RENEGADE":
                            isRadarLocked = true;
                            gameObject.tag = "S300-GROUND-RADAR:RADAR-LOCK";
                            airThreats.Add(detection.tag);
                            if(!isFireControlEnabled){
                                isFireControlEnabled = true;
                                fireControlTimeout = Random.Range(4f, 8f);
                                fireControlEnableTimer = Time.time;
                            }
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
                        case "RENEGADE":
                            if(airThreats.Contains(detection.tag)){
                                isRadarLocked = false;
                                airThreats.Remove(detection.tag);
                                gameObject.tag = "S300-GROUND-RADAR:SEARCH-MODE";
                            }
                        break;
                    }
                }
            }catch{}
        }

    }

}