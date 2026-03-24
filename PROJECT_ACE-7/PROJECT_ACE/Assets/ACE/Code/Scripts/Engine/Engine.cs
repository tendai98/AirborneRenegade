using UnityEngine;

namespace PROJECT_ACE_SIM{

    public class Engine : MonoBehaviour
    {
        #region Variables
        [Header("Engine Properties")]
        public float maxForce = 6000000f;
        public float maxRPM = 300f;
        public float MAX_FUEL_CAPACITY = 2271f;
        public float currentFuelCapacity = 0f;
        public float fuelConsumptionDecrement = 0.08f;
        public float epuPower = 0f;
        public float currentRPM = 0f;
        public float epuPowerIncrement = 0.1f;
        public float MAX_EPU_POWER = 100f;
        public AnimationCurve powerCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
        public int epuRunningState = 0;

        public bool isEnginePowered = false;
        private bool isPlayingEPU = false;
        private bool isPlayingEngine = false;
        public AudioSource engineAudioSource;
        public AudioSource epuAudioSource;

        public HOTAS hotas;

        #endregion

        #region Builtin Methods
        
        void Start(){
            currentFuelCapacity = MAX_FUEL_CAPACITY;
        }

        void Update(){
            handleEPUStartupUsingHOTAS();
            //handleEPUStartupKeyboard();
        }

        #endregion

        #region HOTAS Methods


        private void handleEPUStartupKeyboard(){
            if(currentFuelCapacity > 0){
                if(Input.GetKeyDown(KeyCode.E) && epuRunningState == 0){
                    epuRunningState = 1;
                }else if(Input.GetKeyDown(KeyCode.E) && epuRunningState == 1){
                    epuPower = 0;
                    epuRunningState = 0;
                }
                
                if(epuRunningState==1){
                if(!isPlayingEPU){
                    epuAudioSource.Play();
                    isPlayingEPU = true;
                }

                if(epuAudioSource.time >= 30){
                    epuAudioSource.time = 28;
                }
                    
                }else{
                    epuAudioSource.Stop();
                    isPlayingEPU  = false;
                }

                if(epuRunningState == 1 && epuPower < MAX_EPU_POWER){
                    epuPower += Time.deltaTime * 100f * epuPowerIncrement;
                    currentFuelCapacity -= fuelConsumptionDecrement + 0.5f;
                }else if(epuRunningState == 1){
                    currentFuelCapacity -= fuelConsumptionDecrement + 0.5f;
                }


                if(engineAudioSource.time >= 30 && isEnginePowered){
                        engineAudioSource.time = 28;
                }

                if(epuPower >= MAX_EPU_POWER && Input.GetKeyDown(KeyCode.R) && epuRunningState == 1){
                    isEnginePowered = true;

                    if(!isPlayingEngine){
                        engineAudioSource.loop = true;
                        engineAudioSource.Play();
                        isPlayingEngine = true;
                    }
                    

                // Press R to start engine 
                }else if(isEnginePowered && Input.GetKeyDown(KeyCode.R)){
                    isEnginePowered = false;
                    if(isPlayingEngine){
                        engineAudioSource.Stop();
                        isPlayingEngine = false;
                    }
                }

            }else{
                epuAudioSource.Stop();
                engineAudioSource.Stop();
                isEnginePowered = false;
                epuRunningState = 0;
                epuPower = 0;
            }
        }

        private void handleEPUStartupUsingHOTAS(){
            if(currentFuelCapacity > 0){
                if(hotas.hotasStateInformationParameters.Length > 0){

                    if(hotas.hotasStateInformationParameters[4].Equals("1")){
                        if(hotas.hotasStateInformationParameters[1].Equals("1")){
                            epuRunningState = 1;
                        }else{
                            epuPower = 0;
                            epuRunningState = 0;
                        }
                    }

                    if(epuRunningState==1){
                        if(!isPlayingEPU){
                            epuAudioSource.Play();
                            isPlayingEPU = true;
                        }

                        if(epuAudioSource.time >= 30){
                            epuAudioSource.time = 28;
                        }
                        
                    }else{
                        epuAudioSource.Stop();
                        isPlayingEPU  = false;
                    }

                    if(epuRunningState == 1 && epuPower < MAX_EPU_POWER){
                        epuPower += Time.deltaTime * 100f * epuPowerIncrement;
                        currentFuelCapacity -= fuelConsumptionDecrement + 0.5f;
                    }else if(epuRunningState == 1){
                        currentFuelCapacity -= fuelConsumptionDecrement + 0.5f;
                    }


                    if(engineAudioSource.time >= 30 && isEnginePowered){
                            engineAudioSource.time = 28;
                    }

                    if(epuPower >= MAX_EPU_POWER && hotas.hotasStateInformationParameters[3].Equals("1") && epuRunningState == 1){
                        isEnginePowered = true;

                        if(!isPlayingEngine){
                            engineAudioSource.loop = true;
                            engineAudioSource.Play();
                            isPlayingEngine = true;
                        }
                        

                    }else if(isEnginePowered && hotas.hotasStateInformationParameters[3].Equals("0")){
                        isEnginePowered = false;
                        if(isPlayingEngine){
                            engineAudioSource.Stop();
                            isPlayingEngine = false;
                        }
                    }

                }
            }else{
                epuAudioSource.Stop();
                engineAudioSource.Stop();
                isEnginePowered = false;
                epuRunningState = 0;
                epuPower = 0;
                Debug.Log("FUEL");
            }
        }
        #endregion

        #region Custom Methods


        public Vector3 CalculateForce(float throttle){
            if(isEnginePowered){
                
                // Calculate Power
                float finalThrottle = Mathf.Clamp01(throttle);
                finalThrottle = powerCurve.Evaluate(finalThrottle);

                // Calculate RPM
                currentRPM = finalThrottle * maxRPM;
                currentFuelCapacity -= fuelConsumptionDecrement;
                
                float finalPower = finalThrottle * maxForce;
                Vector3 finalForce = transform.forward * finalPower;
                return finalForce;
            }else{
                return transform.forward * 0;
            }
        }
        #endregion

    }

}