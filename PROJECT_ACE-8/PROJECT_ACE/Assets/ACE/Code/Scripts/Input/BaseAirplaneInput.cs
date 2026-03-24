using UnityEngine;

namespace PROJECT_ACE_SIM
{
    public class BaseAirplaneInput : MonoBehaviour
    {

        #region Variables
        protected float pitch = 0f;
        protected float roll = 0f;
        protected float yaw = 0f;
        protected float throttle = 0f;
        protected float flaps = 0f;
        protected float airBrakes = 0f;
        protected float wheelBrakes = 0f;
        protected int maxFlagIncrements = 9;
        protected float stickyThrottle = 0f;
        protected float throttleSpeed = 0.005f;
        public HOTAS hotasInterface;

        public GameObject landingGearGraphics;
        public GameObject landingGearColliders;
        public Transform frontLandingGearDoor, leftRearLandingGearDoor, rightLandingGearDoor;
        public int isLandingDown = 1;
        private string nwsMode = "";
        public bool isSidestickSensorSlewing = false;
        public string trimMode = "manualTrim";

        #endregion
        

        #region Properties

        public float StickyThrottle{
            get{ return stickyThrottle;}
        }
        
        public float Pitch{
            get{ return pitch; }
        }

        public float Roll{
            get { return roll; }
        }

        public float Yaw{
            get { return yaw; }
        }

        public float Throttle{
            get { return throttle; }
        }

        public float Flaps{
            get { return flaps; }
        }

        public float WheelBrakes{
            get { return wheelBrakes; }
        }

        public float AirBrakes{
            get { return airBrakes; }
        }

        #endregion

        #region Builtin Methods

        void Update()
        {
            //HandleHOTASInput();
            HandleKeyboardInput();
        }
        #endregion
        
        public void HandleKeyboardInput(){
            
            pitch = Input.GetAxis("Pitch"); // w - pitch up, s - pitch down
            roll = Input.GetAxis("Roll"); // a - roll left, b - roll right
            yaw = Input.GetAxis("Yaw"); // left - turn left, right - turn right
            throttle = Input.GetAxis("Throttle"); // up - throttle up , down - throttle down
            flaps = Input.GetAxis("Flaps"); // o - deploy 0- Not mapped to HOTAS
            airBrakes = Input.GetAxis("AirBrakes"); // i - deploy - Not mapped to HOTAS
        }

        public void HandleLandingGear(){
            if(isLandingDown == 1){
                if(hotasInterface.hotasStateInformationParameters[10].Equals("1")){

                    isLandingDown = 0;
                    frontLandingGearDoor.transform.localPosition = new Vector3(0.033f, 1.563f, 2.104f);
                    rightLandingGearDoor.transform.localPosition = new Vector3(0.4215f, 1.64f, -0.458f);
                    leftRearLandingGearDoor.transform.localPosition = new Vector3(-0.33f, 1.675f, -0.323f);

                    frontLandingGearDoor.transform.localRotation = Quaternion.Euler(-2.465f, -0.833f, 282.162f);
                    rightLandingGearDoor.transform.localRotation = Quaternion.Euler(-2.431f, 2.813f, -89.853f);
                    leftRearLandingGearDoor.transform.localRotation = Quaternion.Euler(-2.67f, -3.064f, 89.876f);
                    landingGearColliders.SetActive(false);

                }
            }else{
                if(hotasInterface.hotasStateInformationParameters[10].Equals("0")){

                    isLandingDown = 1;
                    frontLandingGearDoor.transform.localPosition = new Vector3(0.252f, 1.303f, 2.114f);
                    rightLandingGearDoor.transform.localPosition = new Vector3(1.036f, 1.665f, -0.491f);
                    leftRearLandingGearDoor.transform.localPosition = new Vector3(0.931f, 1.644f, 0.353f);

                    frontLandingGearDoor.transform.localRotation = Quaternion.Euler(0, 0, 0);
                    rightLandingGearDoor.transform.localRotation = Quaternion.Euler(0, 0, 0);
                    leftRearLandingGearDoor.transform.localRotation = Quaternion.Euler(0, 0, 0);   
                    landingGearColliders.SetActive(true); 
                
                }
            }

            landingGearGraphics.SetActive(isLandingDown == 1 ? true : false);
        }

        #region CustomMethods

        private void HandleLeadingEdgeFlaps(){           
            if(hotasInterface.hotasStateInformationParameters[8].Equals("1")){
                flaps = 1; 
            }else{
                flaps = 0;
            }
        }

        private void HandleAirBrakes(){           
            if(hotasInterface.hotasStateInformationParameters[9].Equals("1")){
                airBrakes = 1; 
            }else{
                airBrakes = 0;
            }
        }

        void HandleHOTASInput(){
           
        // All input values are input ranges of -1=<x<1
            try{
                // Nose wheel control
                nwsMode = hotasInterface.hotasStateInformationParameters[2];

                if(hotasInterface.sideStickControlParameters[11].Equals("0") && !isSidestickSensorSlewing){
                    isSidestickSensorSlewing = true;
                }else if(hotasInterface.sideStickControlParameters[10].Equals("0") && isSidestickSensorSlewing){
                    isSidestickSensorSlewing = false;   
                }
            }catch{}

            if(nwsMode.Equals("0")){
                if(!isSidestickSensorSlewing){
                        trimMode = "manualTrim";
                        try{
                        // Remap sidestick to sensor slew control
                            // Enable Side Stick Roll Mode
                            if(hotasInterface.hotasStateInformationParameters[6].Equals("1")){
                                if(hotasInterface.sideStickControlParameters[16].Equals("0")){
                                    roll += -0.05f;
                                    roll = Mathf.Clamp(roll, -1f, 1f);
                                }else{
                                    roll = hotasInterface.mapValues(float.Parse(hotasInterface.sideStickControlParameters[1]), 400f, 600f, -1f, 1f);
                                    roll = -Mathf.Clamp(roll, -1f, 1f);
                                }
                            }else{
                                roll = 0f;
                            }

                           // Enable Side Stick Pitch Mode
                            if(hotasInterface.sideStickControlParameters[3].Equals("0")){                  
                                pitch = hotasInterface.mapValues(float.Parse(hotasInterface.sideStickControlParameters[1]), 400f, 600f, -1f, 1f); // up - throttle up , down - throttle down
                                pitch = Mathf.Clamp(pitch, -1f, 1f);
                            }else{
                                pitch = 0f;
                            }
                        }
                        catch{}

                        try{
                            // Check is Yaw Mode Enabled and control Rudder if enabled
                            if(hotasInterface.hotasStateInformationParameters[8].Equals("1")){
                                if(hotasInterface.sideStickControlParameters[15].Equals("0")){
                                    trimMode = "manualTrim";
                                    yaw = -1f;
                                }else if(hotasInterface.sideStickControlParameters[16].Equals("0")){
                                    trimMode = "manualTrim";
                                    yaw = 1f;
                                }
                            }else{
                                trimMode = "autoTrim";
                                yaw = 0f;
                            }
                        }catch{}
                }else{
                    trimMode = "autoTrim";
                }
            }
            // Enable Nose wheel control
            else if(nwsMode.Equals("1")){
                // Enable Roll Mode and Rudder Control after NWS is disabled
                // Enable Rudder control
                try{
                    if(hotasInterface.sideStickControlParameters[15].Equals("0")){
                        trimMode = "manualTrim";
                        yaw = -1f;
                    }else if(hotasInterface.sideStickControlParameters[16].Equals("0")){
                        trimMode = "manualTrim";
                        yaw = 1f;
                    }else{
                        trimMode = "autoTrim";
                        yaw = 0f;
                    }
                }catch{}

            }

            
            try{
            
                if(wheelBrakes == 0f){
                    throttle = -hotasInterface.mapValues2(float.Parse(hotasInterface.hotasStateInformationParameters[0]), 1700, 3300, -1, 1); // up - throttle up , down - throttle down
                    throttle = Mathf.Clamp(throttle, -1f, 1f);
                }else{
                    throttle = 0f;
                }

                wheelBrakes = float.Parse(hotasInterface.hotasStateInformationParameters[11]);
                HandleLandingGear();
                HandleLeadingEdgeFlaps();
                HandleAirBrakes();

            }catch{}


        }

        public float StickyThrottleControl(){
            stickyThrottle = stickyThrottle + (throttle * throttleSpeed * Time.deltaTime);
            return stickyThrottle;
        }


        #endregion
    }    
}