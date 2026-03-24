using UnityEngine;

namespace PROJECT_ACE_SIM{

    public class WeaponsControlSystem : MonoBehaviour
    {
        public HOTAS hotasInterface;
        public StoresManagementSystem storesManagementSystem;
        public bool isMasterArmEnabled = false;
        private string airMode;
        private const string AG_STRIKE_MODE = "01";
        private const string AA_STRIKE_MODE = "10";
        private const string NAV_STRIKE_MODE =  "00";
        private AGMissile selectedAGMMissile;
        private AAMissile selectedAAMMissile;
        private HARMissile selectedHARMMissile;
        public GameObject cameraGameObject;
        public GameObject targetingHUD;
        public GameObject rwr;
        public Radar radar;
        private bool cameraTacticalPositionSet = false;
        private bool isWeaponsSystemArmed = false;


        void Update()
        {


            try{
                airMode = AG_STRIKE_MODE; //hotasInterface.sideStickControlParameters[6]+hotasInterface.sideStickControlParameters[7];
                radar.radarMode = airMode;
                
                switch (airMode)
                {
                    case AG_STRIKE_MODE: //AGM Mode
                        if(!cameraTacticalPositionSet){
                            cameraTacticalPositionSet = true;
                            //cameraGameObject.transform.localPosition = new Vector3(0.03f, 3.25f, 6.5f);
                            targetingHUD.SetActive(true);
                        }
                        break;

                    case AA_STRIKE_MODE: // AAM Mode
                        if(!cameraTacticalPositionSet){
                            cameraTacticalPositionSet = true;
                            //cameraGameObject.transform.localPosition = new Vector3(0.03f, 3.25f, 6.5f);
                            targetingHUD.SetActive(true);
                        }
                        break;

                    case NAV_STRIKE_MODE: // NAV Mode
                        if(cameraTacticalPositionSet){
                            targetingHUD.SetActive(false);
                            //cameraTacticalPositionSet = false;
                            cameraGameObject.transform.localPosition = new Vector3(0f, 4f, -10f);
                        }
                        break;
                }

                if(/*hotasInterface.sideStickControlParameters[12].Equals("0")*/ Input.GetKeyDown("z") && !isWeaponsSystemArmed){
                    isWeaponsSystemArmed = true;
                    if(storesManagementSystem.isMasterArmEnabled && isWeaponsSystemArmed){

                        switch (airMode)
                        {
                            case AG_STRIKE_MODE: //AGM Mode
                                if(storesManagementSystem.AGMS_STORES.Count > 0){
                                    if(radar.groundThreats.Count != 0){
                                        string lockedTarget = radar.groundThreats[radar.groundThreats.Count-1];
                                        selectedAGMMissile = storesManagementSystem.AGMS_STORES[storesManagementSystem.AGMS_STORE_COUNT-1];
                                        selectedAGMMissile.FireMissile(lockedTarget);
                                        radar.groundThreats.RemoveAt(radar.groundThreats.Count-1);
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
                                break;

                            case NAV_STRIKE_MODE:
                                if(cameraTacticalPositionSet){
                                    cameraTacticalPositionSet = false;
                                    cameraGameObject.transform.localPosition = new Vector3(0f, 4f, -10f);
                                }
                                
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
                }else if(/*hotasInterface.sideStickControlParameters[12].Equals("1")*/ Input.GetKeyUp("z") && isWeaponsSystemArmed){
                    isWeaponsSystemArmed = false;
                }
            }catch{}

        }

    }

}