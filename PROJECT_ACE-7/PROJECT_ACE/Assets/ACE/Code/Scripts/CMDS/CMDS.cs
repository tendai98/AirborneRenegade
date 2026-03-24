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
        
        void Update()
        {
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