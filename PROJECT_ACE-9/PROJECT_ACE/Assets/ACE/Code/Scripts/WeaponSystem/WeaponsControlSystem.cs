using UnityEngine;

namespace PROJECT_ACE_SIM{

    public class WeaponsControlSystem : MonoBehaviour
    {
        public HOTAS hotasInterface;
        public StoresManagementSystem storesManagementSystem;
        public string airMode;
    
        private const string AG_STRIKE_MODE = "01";
        private const string AA_STRIKE_MODE = "10";
        private const string NAV_STRIKE_MODE =  "00";
        public const string RADAR_SOI_MODE = "RADAR";
        public const string EOS_SOI_MODE = "EOS";
        
        private AGMissile selectedAGMMissile;
        private AAMissile selectedAAMMissile;
        private HARMissile selectedHARMMissile;

        public SOI soiManager;
        private Radar radar;
        private LaserDesignator eoSensor;

        public bool isWeaponsSystemArmed = false; //Enabled for test
 
        void Start(){
            radar = soiManager.radar;
            eoSensor = soiManager.targetingPod;
        }

        void Update()
        {

            try{
                airMode = hotasInterface.sideStickControlParameters[6]+hotasInterface.sideStickControlParameters[7];
                //airMode = AG_STRIKE_MODE;
                radar.radarMode = airMode;
            

                if(hotasInterface.sideStickControlParameters[12].Equals("0") && !isWeaponsSystemArmed){
                    isWeaponsSystemArmed = true;
                //if(Input.GetKeyDown("m")){
                    if(storesManagementSystem.isMasterArmEnabled && isWeaponsSystemArmed){

                        switch (airMode)
                        {
                            case AG_STRIKE_MODE: //AGM Mode
                                if(storesManagementSystem.AGMS_STORES.Count > 0){
                                    
                                    if(soiManager.currentSOI == RADAR_SOI_MODE && radar.groundThreats.Count != 0){
                                        string lockedTarget = radar.groundThreats[radar.groundThreats.Count-1];
                                        selectedAGMMissile = storesManagementSystem.AGMS_STORES[storesManagementSystem.AGMS_STORE_COUNT-1];
                                        selectedAGMMissile.FireMissile(lockedTarget);
                                        radar.groundThreats.RemoveAt(radar.groundThreats.Count-1);
                                        storesManagementSystem.AGMS_STORES.RemoveAt(storesManagementSystem.AGMS_STORE_COUNT-1);
                                    
                                    }

                                    if(soiManager.currentSOI == EOS_SOI_MODE && eoSensor.currentTarget != null){
                                        selectedAGMMissile = storesManagementSystem.AGMS_STORES[storesManagementSystem.AGMS_STORE_COUNT-1];
                                        selectedAGMMissile.FireMissile(eoSensor.currentTarget);
                                        storesManagementSystem.AGMS_STORES.RemoveAt(storesManagementSystem.AGMS_STORE_COUNT-1);
                                    }
                                }
                               break;

                            case AA_STRIKE_MODE: // AAM Mode
                                if(storesManagementSystem.AAMS_STORES.Count > 0){
                                    if(radar.airThreats.Count != 0){
                                        string lockedTarget = radar.airThreats[radar.airThreats.Count-1];
                                        selectedAAMMissile = storesManagementSystem.AAMS_STORES[storesManagementSystem.AAMS_STORE_COUNT-1];
                                        selectedAAMMissile.FireMissile(lockedTarget);
                                        radar.airThreats.RemoveAt(radar.airThreats.Count-1);
                                        storesManagementSystem.AAMS_STORES.RemoveAt(storesManagementSystem.AAMS_STORE_COUNT-1);
                                    }
                                }
                                soiManager.currentSOI = RADAR_SOI_MODE;
                                break;

                            case NAV_STRIKE_MODE:

                                if(storesManagementSystem.HARM_STORES.Count > 0){
                                    if(radar.radarThreats.Count != 0){
                                        string lockedTarget = radar.radarThreats[radar.radarThreats.Count-1];
                                        selectedHARMMissile = storesManagementSystem.HARM_STORES[storesManagementSystem.HARM_STORE_COUNT-1];
                                        selectedHARMMissile.FireMissile(lockedTarget);
                                        radar.radarThreats.RemoveAt(radar.radarThreats.Count-1);
                                        storesManagementSystem.HARM_STORES.RemoveAt(storesManagementSystem.HARM_STORE_COUNT-1);
                                    }
                                }
                                break;
                        }
                    }
                }else if(hotasInterface.sideStickControlParameters[12].Equals("1")  && isWeaponsSystemArmed){
                    // Toggle Missile Release System
                    isWeaponsSystemArmed = false;
                }
            }catch{}

        }

    }

}