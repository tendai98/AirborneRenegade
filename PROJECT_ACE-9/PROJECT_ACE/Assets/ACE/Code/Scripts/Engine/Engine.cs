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
        public GameObject reheatSystem;
        public bool isEnginePowered = false;
        private bool isPlayingEPU = false;
        private bool isPlayingEngine = false;
        public bool isAuxSoundEnabled = true;
        private bool isOutOfFuel = false;
        public AudioSource engineAudioSource;
        public AudioSource auxilliaryAudioSource;
        public AudioSource epuAudioSource;
        public AudioClip powerUpAudioClip;
        private AudioClip powerDownAudioClip;

        public HOTAS hotas;

        #endregion

        #region Builtin Methods
        
        void Start(){
            reheatSystem.SetActive(false);
            currentFuelCapacity = MAX_FUEL_CAPACITY;
            ReverseAudioClip(epuAudioSource.clip);
        }

        void Update(){
            //HandlePropulsionHOTAS();
            HandlePropulsionKeyboard();
            HandleAUXNoiseSFX();
        }

        #endregion

        #region Custom Methods

        private void HandleAUXNoiseSFX(){
            if(isAuxSoundEnabled){
                if(!auxilliaryAudioSource.isPlaying){
                    auxilliaryAudioSource.Play();
                }
            }else{
                auxilliaryAudioSource.Stop();
            }
        }

        private void ReverseAudioClip(AudioClip original){
            float[] samples = new float[original.samples];
            original.GetData(samples, 0);

            System.Array.Reverse(samples);

            powerDownAudioClip = AudioClip.Create(original.name + "_reversed", samples.Length, original.channels, original.frequency, false);
            powerDownAudioClip.SetData(samples, 0);
        }


        private void HandlePropulsionKeyboard(){
            if(currentFuelCapacity > 0){
                if(Input.GetKeyDown(KeyCode.E) && epuRunningState == 0){
                    epuRunningState = 1;
                }else if(Input.GetKeyDown(KeyCode.E) && epuRunningState == 1){
                    epuPower = 0;
                    epuRunningState = 0;
                }
                
                // Run the EPU
                if(epuRunningState == 1){
                    isAuxSoundEnabled = false;
                    if(!isPlayingEPU){
                        epuAudioSource.time = 0f;
                        epuAudioSource.clip = powerUpAudioClip;
                        epuAudioSource.Play();
                        isPlayingEPU = true;
                    }

                    if(epuAudioSource.time >= 30f){
                        epuAudioSource.time = 29.5f;
                    }
                    
                }else if(isPlayingEPU && epuRunningState == 0){
                    epuAudioSource.time = 13f;
                    isAuxSoundEnabled = true;
                    epuAudioSource.clip = powerDownAudioClip;
                    epuAudioSource.Play();
                    isPlayingEPU  = false;
                }
                // Run the EPU

                if(epuRunningState == 1 && epuPower < MAX_EPU_POWER){
                    epuPower += Time.deltaTime * 100f * epuPowerIncrement;
                    currentFuelCapacity -= fuelConsumptionDecrement + 0.5f;
                }else if(epuRunningState == 1){
                    currentFuelCapacity -= fuelConsumptionDecrement + 0.5f;
                }

                if(isEnginePowered && currentRPM > 1900f){
                    currentFuelCapacity -= fuelConsumptionDecrement + 0.5f;
                    reheatSystem.SetActive(true);
                }else if(isEnginePowered && currentRPM < 1900f){
                    reheatSystem.SetActive(false);
                }

                if(engineAudioSource.time >= 30f && isEnginePowered){
                        engineAudioSource.time = 29.5f;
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
                        isAuxSoundEnabled = true;
                        engineAudioSource.loop = false;
                        engineAudioSource.time = 10f;
                        engineAudioSource.clip = powerDownAudioClip;
                        engineAudioSource.Play();
                        isPlayingEngine = false;
                    }
                }

            }else{
                if(!isOutOfFuel){
                    isOutOfFuel = true;
                    isAuxSoundEnabled = false;
                    epuAudioSource.Stop();
                    reheatSystem.SetActive(false);

                    engineAudioSource.loop = false;
                    engineAudioSource.clip = powerDownAudioClip;
                    engineAudioSource.time = 10f;
                    engineAudioSource.Play();
                    isEnginePowered = false;
                    epuRunningState = 0;
                    epuPower = 0;
                }
            }
        }

        private void HandlePropulsionHOTAS(){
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

                    // Run the EPU
                    if(epuRunningState == 1){
                        isAuxSoundEnabled = false;
                        if(!isPlayingEPU){
                            epuAudioSource.time = 0f;
                            epuAudioSource.clip = powerUpAudioClip;
                            epuAudioSource.Play();
                            isPlayingEPU = true;
                        }

                        if(epuAudioSource.time >= 30f){
                            epuAudioSource.time = 29.5f;
                        }
                        
                    }else if(isPlayingEPU && epuRunningState == 0){
                        epuAudioSource.time = 13f;
                        isAuxSoundEnabled = true;
                        epuAudioSource.clip = powerDownAudioClip;
                        epuAudioSource.Play();
                        isPlayingEPU  = false;
                    }
                    // Run the EPU

                    if(epuRunningState == 1 && epuPower < MAX_EPU_POWER){
                        epuPower += Time.deltaTime * 100f * epuPowerIncrement;
                        currentFuelCapacity -= fuelConsumptionDecrement + 0.5f;
                    }else if(epuRunningState == 1){
                        currentFuelCapacity -= fuelConsumptionDecrement + 0.5f;
                    }

                    if(isEnginePowered && currentRPM > 1900f){
                        currentFuelCapacity -= fuelConsumptionDecrement + 2f;
                        reheatSystem.SetActive(true);
                    }else if(isEnginePowered && currentRPM < 1900f){
                        reheatSystem.SetActive(false);
                    }

                    if(engineAudioSource.time >= 30f && isEnginePowered){
                            engineAudioSource.time = 29.5f;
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
                            isAuxSoundEnabled = true;
                            engineAudioSource.loop = false;
                            engineAudioSource.time = 10f;
                            engineAudioSource.clip = powerDownAudioClip;
                            engineAudioSource.Play();
                            isPlayingEngine = false;
                        }
                    }

                }
            }else{
                if(!isOutOfFuel){
                    isOutOfFuel = true;
                    isAuxSoundEnabled = false;
                    epuAudioSource.Stop();
                    reheatSystem.SetActive(false);

                    engineAudioSource.loop = false;
                    engineAudioSource.clip = powerDownAudioClip;
                    engineAudioSource.time = 10f;
                    engineAudioSource.Play();
                    isEnginePowered = false;
                    epuRunningState = 0;
                    epuPower = 0;
                }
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