using UnityEngine;

namespace PROJECT_ACE_SIM{


    public enum ControlSurfaceType
    {
        Elevators,
        RightTrailingEdgeFlap,
        LeftTrailingEdgeFlap,
        LeftLeadingEdgeFlap,
        RightLeadingEdgeFlap
    }

    public class ControlSurfaces : MonoBehaviour
    {

        #region Variables
        [Header("Control Surface Properties")]
        public ControlSurfaceType type = ControlSurfaceType.Elevators;
        public float maxAngle = 30f;
        public bool isFlap = true;
        public string flapType = "trailing";
        public Vector3 axis = Vector3.right;
        public float wantedAngle;
        public float rudderYawValue = 0f;
        public Transform controlSurfaceGraphic;
        public float smoothSpeed = 4f;
        #endregion

        #region Default Methods
        // Update is called once per frame
        void Update()
        {

            if(controlSurfaceGraphic){
                Vector3 finalAngleAxis = axis * wantedAngle;

                // use isFlap and flapType to control flap surface offsetting

                if(isFlap && flapType.Equals("leading")){
                    // Fix y rotation of leading edge flaps control surface graphic
                    finalAngleAxis.y =  type == ControlSurfaceType.LeftLeadingEdgeFlap ?  -36.288f : type == ControlSurfaceType.RightLeadingEdgeFlap ?  36.254f : 0f;
                
                }

                if(isFlap && flapType.Equals("trialing")){
                    // Fix y rotation of trailing edge flaps control surface graphic
                    finalAngleAxis.y =  type == ControlSurfaceType.RightTrailingEdgeFlap ?  9.056f : type == ControlSurfaceType.LeftTrailingEdgeFlap ? -10.089f : 0f;
                }

                controlSurfaceGraphic.localRotation = Quaternion.Slerp(controlSurfaceGraphic.localRotation, Quaternion.Euler(finalAngleAxis), Time.deltaTime * smoothSpeed);
            }
        }
        #endregion


        #region Custom Methods
        public void HandleControlSurface(BaseAirplaneInput input){
            float inputValue = 0f;
            rudderYawValue = input.Yaw * maxAngle;

            switch(type){
                
                case ControlSurfaceType.Elevators:
                    inputValue = input.Pitch;
                    break;
                
                case ControlSurfaceType.LeftTrailingEdgeFlap:
                    inputValue = input.Roll;
                    break;

                case ControlSurfaceType.RightTrailingEdgeFlap:
                    inputValue = input.Roll;
                    break;

                case ControlSurfaceType.RightLeadingEdgeFlap:
                    inputValue = input.LeadingEdgeFlaps;
                    break;

                case ControlSurfaceType.LeftLeadingEdgeFlap:
                    inputValue = input.LeadingEdgeFlaps;
                    break;

                default:
                    break;
            }

            wantedAngle = maxAngle * inputValue;
            
        }
        #endregion
    }

}