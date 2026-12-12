using UnityEngine;

namespace PROJECT_ACE_SIM
{
        
    public class MachineGun : MonoBehaviour
    {

        public ParticleSystem machineGun;
        public AudioSource machineGunSFX;
        public HOTAS hotasInterface;
        public Transform turretGraphic;
        public Transform gunPosition;
        public GameObject bulletObject;
        public float turretRotationSpeed = 0f;
        public float firingRateLimit = 0.25f;
        private string airMode;
        private bool isFiringEnabled = false;
        public StoresManagementSystem storesManagementSystem;
        private const string NAV_MODE = "11";

        private void Shoot(){
            if(isFiringEnabled){
                Instantiate(bulletObject, gunPosition.position, bulletObject.transform.rotation, gunPosition.transform);   
                Debug.Log("FIRE");
            }
        }

        void Start() {
            //InvokeRepeating("Shoot", 0f, firingRateLimit);
        }

        void Update()
        {

            if(Input.GetKeyDown("1")){
                isFiringEnabled = true;
                Shoot();
            }else{
                isFiringEnabled = false;
            }

            try{

                airMode = hotasInterface.sideStickControlParameters[6]+hotasInterface.sideStickControlParameters[7];    

                if(!airMode.Equals(NAV_MODE) && hotasInterface.sideStickControlParameters[13].Equals("0") && storesManagementSystem.isMasterArmEnabled && storesManagementSystem.machineGunRounds > 0){
                    if(!machineGun.emission.enabled){
                        var emission = machineGun.emission;
                        emission.enabled = true;
                        if(!machineGunSFX.isPlaying){
                            machineGun.Play();
                            machineGunSFX.Play();
                        }
                        turretGraphic.Rotate(turretRotationSpeed, 0f, 0f, Space.Self);
                    }                    
                    storesManagementSystem.machineGunRounds -= 1;
                }else{
                    var emission = machineGun.emission;
                    emission.enabled = false;
                    machineGun.Stop();
                    machineGunSFX.Stop();
                    turretGraphic.Rotate(0f, 0f, 0f, Space.Self);
                }

            }catch{}
        }

    }

}