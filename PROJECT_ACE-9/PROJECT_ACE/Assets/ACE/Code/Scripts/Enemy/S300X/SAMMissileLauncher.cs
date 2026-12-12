using UnityEngine;
using System.Collections.Generic;

namespace PROJECT_ACE_SIM{

    public class SAMMissileLauncher : MonoBehaviour {
        public SAMRadar radarSystem;
        public GameObject radarObject;
        public GameObject missileBatteryUnity;
        public List<SAM> samMissileBattery;
        private SAM selectedSAMMissile;
        private float MISSILE_BATTERY_COUNT = 4;
        public float SAM_MISSILE_LAUNCH_INTERVAL = 5f;
        private float lastLaunchTimestamp = 0f;
        private Quaternion missileOrientation;
        private Vector3 [] SAMMissilePositions = new Vector3[4];
        private Quaternion [] SAMMissileRotations = new Quaternion[4];
        public GameObject SAMMissilePrefab;
        private bool isReloading = false;
        private GameObject newSAM;

        void Start(){
            Invoke("CloneSAMSpatialData", 5f);
        }

        void CloneData(){
            CloneSAMSpatialData();
        }

        void Update()
        {
            if(radarObject !=  null){ // Check if RADAR UNIT has not been hit , lols
                if((Time.time - radarSystem.fireControlEnableTimer) > radarSystem.fireControlTimeout &&  radarSystem.isFireControlEnabled){
                    if(radarSystem.airThreats.Count > 0 && samMissileBattery.Count > 0 && (Time.time - lastLaunchTimestamp > SAM_MISSILE_LAUNCH_INTERVAL) ){
                        radarObject.tag = "S300-GROUND-RADAR:FIRE-CONTROL";
                        lastLaunchTimestamp = Time.time;
                        string lockedTarget = radarSystem.airThreats[radarSystem.airThreats.Count-1];
                        selectedSAMMissile = samMissileBattery[samMissileBattery.Count-1];
                        selectedSAMMissile.ArmMissile(lockedTarget);
                        radarSystem.airThreats.RemoveAt(radarSystem.airThreats.Count-1);
                        samMissileBattery.RemoveAt(samMissileBattery.Count-1);
                        isReloading = false;
                    }
                }

                if(samMissileBattery.Count == 0){
                    radarObject.tag = "S300-GROUND-RADAR:RADAR-LOCK";
                    if(!isReloading){
                        isReloading = true;
                        Invoke("ReloadSAMMissileBattery", 2f);
                    }
                }
            }
        }

        /* SAM Missile Respawn logic for reloading the SAM Launcher after 10 seconds */
        void CloneSAMSpatialData(){
            for(int i=0; i<samMissileBattery.Count; i++){
                SAMMissilePositions[i] = samMissileBattery[i].gameObjectRef.transform.position;
                SAMMissileRotations[i] = samMissileBattery[i].gameObjectRef.transform.rotation;
            }
        }

        void ReloadSAMMissileBattery(){
            for(int i=0; i<MISSILE_BATTERY_COUNT; i++){
                GameObject newSAM = Instantiate(SAMMissilePrefab, SAMMissilePositions[i], SAMMissileRotations[i], missileBatteryUnity.transform);
                samMissileBattery.Add(newSAM.GetComponent<SAM>());
            }
        }
        /* SAM Missile Respawn logic for reloading the SAM Launcher after 10 seconds */
    }

}