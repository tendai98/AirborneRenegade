using UnityEngine;
using UnityEngine.SceneManagement;

namespace PROJECT_ACE_SIM{

    public class WeaponsControlSystem : MonoBehaviour
    {
        public HOTAS hotasInterface;
        public StoresManagementSystem storesManagementSystem;
        public bool isMasterArmEnabled = false;
        private string airMode;
        private const string AG_STRIKE_MODE = "01";
        private const string AA_STRIKE_MODE = "10";
        private AGMissile selectedAGMMissile;
        private AAMissile selectedAAMMissile;
        private HARMissile selectedHARMMissile;
        public GameObject cameraGameObject;
        public GameObject targetingHUD;
        private bool cameraTacticalPositionSet = false;
        private bool isWeaponsSystemArmed = false;

        // Update is called once per frame
        void Update()
        {

            try{
                airMode = hotasInterface.sideStickControlParameters[6]+hotasInterface.sideStickControlParameters[7];

                switch (airMode)
                {
                    case AG_STRIKE_MODE: //AGM Mode
                        if(!cameraTacticalPositionSet){
                            cameraTacticalPositionSet = true;
                            cameraGameObject.transform.localPosition = new Vector3(0.03f, 3.25f, 4.6f);
                            targetingHUD.SetActive(true);
                        }
                        break;

                    case AA_STRIKE_MODE: // AAM Mode
                        if(!cameraTacticalPositionSet){
                            cameraTacticalPositionSet = true;
                            cameraGameObject.transform.localPosition = new Vector3(0.03f, 3.25f, 4.6f);
                            targetingHUD.SetActive(true);
                        }
                        break;

                    default:
                        if(cameraTacticalPositionSet){
                            targetingHUD.SetActive(false);
                            cameraTacticalPositionSet = false;
                            cameraGameObject.transform.localPosition = new Vector3(0f, 4f, -10f);
                        }
                        break;
                }

                if(hotasInterface.sideStickControlParameters[12].Equals("0") && !isWeaponsSystemArmed){
                    isWeaponsSystemArmed = true;
                    if(storesManagementSystem.isMasterArmEnabled && isWeaponsSystemArmed){

                        switch (airMode)
                        {
                            case AG_STRIKE_MODE: //AGM Mode
                                    if(storesManagementSystem.AGMS_STORES.Count > 0){
                                        selectedAGMMissile = storesManagementSystem.AGMS_STORES[storesManagementSystem.AGMS_STORE_COUNT-1];
                                        selectedAGMMissile.FireMissile("ground_target_1");
                                        storesManagementSystem.AGMS_STORES.RemoveAt(storesManagementSystem.AGMS_STORE_COUNT-1);
                                    }else{
                                        if(storesManagementSystem.HARM_STORES.Count > 0){
                                            selectedHARMMissile = storesManagementSystem.HARM_STORES[storesManagementSystem.HARM_STORE_COUNT-1];
                                            selectedHARMMissile.FireMissile("ground_target_1");
                                            storesManagementSystem.HARM_STORES.RemoveAt(storesManagementSystem.HARM_STORE_COUNT-1);
                                        }
                                    }
                               break;

                            case AA_STRIKE_MODE: // AAM Mode
                                if(storesManagementSystem.AAMS_STORES.Count > 0){
                                        selectedAAMMissile = storesManagementSystem.AAMS_STORES[storesManagementSystem.AAMS_STORE_COUNT-1];
                                        selectedAAMMissile.FireMissile("ground_target_1");
                                        storesManagementSystem.AAMS_STORES.RemoveAt(storesManagementSystem.AAMS_STORE_COUNT-1);
                                }
                                break;

                            default:
                                if(cameraTacticalPositionSet){
                                    cameraTacticalPositionSet = false;
                                    cameraGameObject.transform.localPosition = new Vector3(0f, 4f, -10f);
                                }
                                break;
                        }
                    }
                }else if(hotasInterface.sideStickControlParameters[12].Equals("1") && isWeaponsSystemArmed){
                    isWeaponsSystemArmed = false;
                }
            }catch{}

            HandleGameReset();
        }

        private void HandleGameReset(){
               
        }
    }

}