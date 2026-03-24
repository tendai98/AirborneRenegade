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
        protected float wheelBrakes = 0f;
        protected int leadingEdgeFlaps = 0;
        protected int trailingEdgeFlaps = 0;
        protected int maxFlagIncrements = 3;
        protected float stickyThrottle = 0f;
        protected float throttleSpeed = 0.005f;
        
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

        public int LeadingEdgeFlaps{
            get { return leadingEdgeFlaps; }
        }

        public int TrailingEdgeFlaps{
            get { return trailingEdgeFlaps; }
        }

        #endregion

        #region Builtin Methods
        void Start()
        {

        }


        void Update()
        {
            HandleInput();
        }
        #endregion


        #region CustomMethods

        void HandleInput(){

            // All input values are input ranges of -1=<x<1

            pitch = Input.GetAxis("Pitch"); // w - pitch up, s - pitch down
            roll = Input.GetAxis("Roll"); // a - roll left, b - roll right
            yaw = Input.GetAxis("Yaw"); // left - turn left, right - turn right
            throttle = Input.GetAxis("Throttle"); // up - throttle up , down - throttle down
            flaps = Input.GetAxis("Flaps"); // b - increase brakes, l = decrease brakes
            wheelBrakes = Input.GetKey(KeyCode.Space) ? 1f  : 0f;


            // Increase Leading flaps
            if(Input.GetKeyDown(KeyCode.F)){
                leadingEdgeFlaps += 1;
            }

            // Decrease Leading flaps
            if(Input.GetKeyDown(KeyCode.G)){
                leadingEdgeFlaps -= 1;
            }

            // Increase Trailing flaps
            if(Input.GetKeyDown(KeyCode.H)){
                trailingEdgeFlaps += 1;
            }

            // Decrease Trailing flaps
            if(Input.GetKeyDown(KeyCode.J)){
                trailingEdgeFlaps -= 1;
            }

            leadingEdgeFlaps = Mathf.Clamp(leadingEdgeFlaps, 0, maxFlagIncrements);
            trailingEdgeFlaps = Mathf.Clamp(trailingEdgeFlaps, 0, maxFlagIncrements);

        }

        
        public float StickyThrottleControl(){
            stickyThrottle = stickyThrottle + (throttle * throttleSpeed * Time.deltaTime);
            return stickyThrottle;
        }


        #endregion
    }    
}