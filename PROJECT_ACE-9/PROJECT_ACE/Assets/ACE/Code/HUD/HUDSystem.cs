using UnityEngine;
using UnityEngine.UI;

namespace PROJECT_ACE_SIM{

    public class HUDSystem : MonoBehaviour
    {

        private const string AG_STRIKE_MODE = "01";
        private const string AA_STRIKE_MODE = "10";
        private const string NAV_STRIKE_MODE =  "00";

        public WeaponsControlSystem weaponsControlSystem;
        public Radar radarSystem;
        public RWR rwrSystem;
        public CMDS cmdsSystem;
        public TerrainWarningSystem terrainWarningSystem;
        public FlightSystem flightSystem;
        public Transform standbyGunReticle;
        public GameObject standbyGunReticleObject;
        public GameObject gunLockGunReticle;

        public GameObject targetCue, horizonCue, targetLockCue, masterArm, terrainWarningCue, gunReticle;
        public Text modeValue, scanModeValue, radarAzimuthValue, agmCounter, aamCounter, harmCounter, gunCounter;
        public Text altitudeTextValue, pitchTextValue, rollTextValue, speedTextValue, headingTextValue, threatLockCue, cmdsCounterText, bombCounter;
        public RectTransform horizonTransform;
        private Quaternion  updatedRotation;
        private float roll;
        private Vector3 gunRollReticleVector;

        void OnTriggerStay(Collider collider){
                try{            
                    string [] parameters = collider.tag.Split(':');
             
                    switch(parameters[0]){
                            case "S300":
                            case "SU33":
                            case "M29":
                            case "T3A":
                                standbyGunReticleObject.SetActive(false);
                                gunLockGunReticle.SetActive(true);
                                break;

                            default:
                                standbyGunReticleObject.SetActive(true);
                                gunLockGunReticle.SetActive(false);
                                break;
                    }
                }catch{}
        }

        void Start(){
            gunRollReticleVector = new Vector3(0f, 0f, 0f);
        }

        void Update(){

            roll = flightSystem.aircraftTransform.transform.localRotation.eulerAngles.z;
            gunRollReticleVector.z = roll;
            standbyGunReticle.rotation = Quaternion.Euler(gunRollReticleVector);

            updatedRotation = Quaternion.Euler(0f, 0f, -roll);
            horizonTransform.rotation = updatedRotation;
            renderMode();
            renderRadarCues();
            renderStatusInfo();
        }

        private void renderStatusInfo(){
            altitudeTextValue.text = string.Format("{0:D6}", ((int) flightSystem.aircraftTransform.position.y));
            headingTextValue.text = string.Format("{0:D6}", ((int) flightSystem.aircraftTransform.transform.localRotation.eulerAngles.y));
            pitchTextValue.text = string.Format("{0:D6}", ((int) flightSystem.aircraftTransform.transform.localRotation.eulerAngles.x));
            rollTextValue.text =  string.Format("{0:D6}", ((int) flightSystem.aircraftTransform.transform.localRotation.eulerAngles.z));
            speedTextValue.text = string.Format("{0:D6}:KPH", ((int) flightSystem.airplaneCharacteristics.kph));
            cmdsCounterText.text = string.Format("CMDS:{0:D2}", cmdsSystem.CMDSStoresCounter);
        }

        private void renderRadarCues(){
            terrainWarningCue.SetActive(terrainWarningSystem.enableWarning);
            targetCue.SetActive(radarSystem.isRadarLocked);
            targetLockCue.SetActive(radarSystem.isRadarLocked);
            threatLockCue.text = rwrSystem.threatDetectionMode;
            scanModeValue.text = radarSystem.radarScanMode;
            radarAzimuthValue.text = radarSystem.radarPivotPosition;
        }

        private void renderMode(){
            switch(weaponsControlSystem.airMode){
                case NAV_STRIKE_MODE:
                    modeValue.text = "NAV";
                    gunReticle.SetActive(false);
                break;

                case AA_STRIKE_MODE:
                    modeValue.text = "A-A";
                    gunReticle.SetActive(true);
                break;

                case AG_STRIKE_MODE:
                    modeValue.text = "A-G";
                    gunReticle.SetActive(true);
                break;
            }


            if(weaponsControlSystem.storesManagementSystem.isMasterArmEnabled){
                masterArm.SetActive(true);
                bombCounter.text = string.Format("BOMBS:{0:D3}", weaponsControlSystem.storesManagementSystem.BOMB_STORES.Count);
                aamCounter.text = string.Format("AAM:{0}", weaponsControlSystem.storesManagementSystem.AAMS_STORES.Count);
                agmCounter.text = string.Format("AGM:{0}", weaponsControlSystem.storesManagementSystem.AGMS_STORES.Count);
                harmCounter.text = string.Format("HRM:{0}", weaponsControlSystem.storesManagementSystem.HARM_STORES.Count);
                gunCounter.text = string.Format("GUN:{0}", weaponsControlSystem.storesManagementSystem.machineGunRounds);

            }else{
                bombCounter.text = "";
                aamCounter.text = "";
                agmCounter.text = "";
                harmCounter.text = "";
                gunCounter.text = "";
                masterArm.SetActive(false);
            }
        }
    }

}