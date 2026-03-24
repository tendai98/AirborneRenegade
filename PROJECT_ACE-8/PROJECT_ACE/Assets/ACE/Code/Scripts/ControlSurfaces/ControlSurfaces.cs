using UnityEngine;

namespace PROJECT_ACE_SIM{


    public enum ControlSurfaceType
    {
        Elevators,
        RightTrailingEdgeFlap,
        LeftTrailingEdgeFlap,
        RightLeadingEdgeFlap,
        LeftLeadingEdgeFlap,
        LeftTopAirBrake,
        LeftBottomAirBrake,
        RightTopAirBrake,
        RightBottomAirBrake
    }

    public class ControlSurfaces : MonoBehaviour
    {

        #region Variables
        [Header("Control Surface Properties")]
        public ControlSurfaceType type = ControlSurfaceType.Elevators;
        public float maxAngle = 40f;
        public bool isFlap = true;
        public string controlSurfaceTypeTag = "OTHER";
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

                // use isFlap and controlSurfaceTypeTag to control flap surface offsetting
                if(isFlap &&  controlSurfaceTypeTag.Equals("TRAILING-EDGE")){
                    // Fix y rotation of trailing edge flaps control surface graphic
                    finalAngleAxis.y =  type == ControlSurfaceType.RightTrailingEdgeFlap ?  9.056f : type == ControlSurfaceType.LeftTrailingEdgeFlap ? -10.089f : 0f;
                }

                if(isFlap && controlSurfaceTypeTag.Equals("LEADING-EDGE")){
                    finalAngleAxis.y = type == ControlSurfaceType.LeftLeadingEdgeFlap ? -36.288f : type == ControlSurfaceType.RightLeadingEdgeFlap ? 36.254f : 0f;
                }

                /* Aligns Air Brake axis using their default offsets not the zeroed Vector3 */
                if(controlSurfaceTypeTag.Equals("LTBRAKE")){
                    finalAngleAxis.x += -4.407f;
                }

                if(controlSurfaceTypeTag.Equals("RTBRAKE")){
                    finalAngleAxis.x += -6.762f;
                    finalAngleAxis.y = 2.095F;
                }

                if(controlSurfaceTypeTag.Equals("RBBRAKE")){
                    finalAngleAxis.x += -9.215f;
                    finalAngleAxis.z = 2.447f;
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
                    inputValue = input.Flaps;
                    break;

                case ControlSurfaceType.LeftLeadingEdgeFlap:
                    inputValue = input.Flaps;
                    break;

                case ControlSurfaceType.LeftTopAirBrake:
                    inputValue = input.AirBrakes;
                    break;

                case ControlSurfaceType.RightTopAirBrake:
                    inputValue = input.AirBrakes;
                    break;
                
                
                case ControlSurfaceType.LeftBottomAirBrake:
                    inputValue = -input.AirBrakes;
                    break;

                case ControlSurfaceType.RightBottomAirBrake:
                    inputValue = -input.AirBrakes;
                    break;


                default:
                    break;
            }

            wantedAngle = maxAngle * inputValue;
            
        }
        #endregion
    }

}