using UnityEngine;

namespace PROJECT_ACE_SIM
{
        
    public class MachineGun : MonoBehaviour
    {

        public ParticleSystem machineGun;
        public AudioSource machineGunSFX;
        public HOTAS hotasInterface;
        private string airMode;
        public StoresManagementSystem storesManagementSystem;
        private const string NAV_MODE = "11";

        void Update()
        {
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
                    }                    
                    storesManagementSystem.machineGunRounds -= 1;
                }else{
                    var emission = machineGun.emission;
                    emission.enabled = false;
                    machineGun.Stop();
                    machineGunSFX.Stop();
                }

            }catch{}
        }

    }

}