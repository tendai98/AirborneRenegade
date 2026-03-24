using UnityEngine;

namespace PROJECT_ACE_SIM{


    public enum ControlSurfaceType
    {
        Elevators,
        RightTrailingEdgeFlap,
        LeftTrailingEdgeFlap
    }

    public class ControlSurfaces : MonoBehaviour
    {

        #region Variables
        [Header("Control Surface Properties")]
        public ControlSurfaceType type = ControlSurfaceType.Elevators;
        public float maxAngle = 30f;
        public Vector3 axis = Vector3.right;
        public float wantedAngle;
        public Transform controlSurfaceGraphic;
        public float smoothSpeed = 4f;
        #endregion

        #region Default Methods
        // Start is called before the first frame update
        void Start()
        {
            
        }

        // Update is called once per frame
        void Update()
        {
            if(controlSurfaceGraphic){
                Vector3 finalAngleAxis = axis *  wantedAngle;
                controlSurfaceGraphic.localRotation = Quaternion.Slerp(controlSurfaceGraphic.localRotation, Quaternion.Euler(finalAngleAxis), Time.deltaTime * smoothSpeed);
            }
        }
        #endregion


        #region Custom Methods
        public void HandleControlSurface(BaseAirplaneInput input){
            float inputValue = 0f;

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

                default:
                    break;
            }

            wantedAngle = maxAngle * inputValue;
            
        }
        #endregion
    }

}