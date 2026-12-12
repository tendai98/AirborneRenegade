using UnityEngine;
using System.Threading;

namespace PROJECT_ACE_SIM{

    public class CMDS : MonoBehaviour
    {

        public AudioSource cmdsWarningSFX;
        public HOTAS hotasInterface;
        private bool cmdsDeploymentActive = false;
        private Thread cmdsDeploymentThread;
        private string mode;

        public GameObject chaffFlareObject;
        public Transform CMDSDispenser1;
        public Transform CMDSDispenser2;
        private Quaternion Rotation;

        public int CMDSStoresCounter = 95;

        void Update()
        {
            if(Input.GetKeyDown(KeyCode.C) && CMDSStoresCounter > 0 ){
                Instantiate(chaffFlareObject, CMDSDispenser1.position, chaffFlareObject.transform.rotation, CMDSDispenser1.transform);
                Instantiate(chaffFlareObject, CMDSDispenser2.position, chaffFlareObject.transform.rotation, CMDSDispenser2.transform); 
                CMDSStoresCounter--;
                if(!cmdsWarningSFX.isPlaying){
                    cmdsWarningSFX.Play();
                }
            }

            try{
                mode = hotasInterface.sideStickControlParameters[6]+hotasInterface.sideStickControlParameters[7];
                if(hotasInterface.hotasStateInformationParameters[5].Equals("1") && mode.Equals("10")){
                    if(!cmdsDeploymentActive){    
                        cmdsWarningSFX.Play();
                        cmdsDeploymentActive = true;      
                        cmdsDeploymentThread = new Thread(counterMearsureDeployThreadMethod);
                        cmdsDeploymentThread.Start();
                    } 
                }

                if(hotasInterface.hotasStateInformationParameters[5].Equals("1") &&  mode.Equals("01")){
                    if(!cmdsDeploymentActive){    
                        cmdsWarningSFX.Play();
                        cmdsDeploymentActive = true;      
                        cmdsDeploymentThread = new Thread(counterMearsureDeployThreadMethod);
                        cmdsDeploymentThread.Start();
                    } 
                }
            }catch{}
        }

        private void counterMearsureDeployThreadMethod(){
            Thread.Sleep(4000);
            cmdsDeploymentActive = false;
        }

    }

}