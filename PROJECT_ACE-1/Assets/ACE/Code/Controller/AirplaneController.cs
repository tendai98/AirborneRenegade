using UnityEngine;


namespace PROJECT_ACE_SIM{

    public class AirplaneController : BaseRigidbodyController
    {

        #region Variables
        [Tooltip("Weight in kgs")]
        public float airplaneWeight = 1000f;
        public Transform centerOfGravity;
        #endregion

        #region Builtin Methods
        public override void Start() {
            base.Start();
            if(rigidBody){
                rigidBody.mass = airplaneWeight;
                if(centerOfGravity){
                    rigidBody.centerOfMass = centerOfGravity.localPosition;
                }
            }
        }
        #endregion

        #region Custom Methods
        protected  override void HandlePhysics(){
            HandleEngines();
            HandleAerodynamics();
            HandleSteering();
            HandleWheelBrakes();
            HandleAirBrakes();
            HandleAltitude();
            HandleFlaps();
        }

        void HandleEngines(){

        }

        void HandleAerodynamics(){

        }

        void HandleWheelBrakes(){

        }

        void HandleAirBrakes(){

        }

        void HandleSteering(){

        }

        void HandleAltitude(){

        }

        void HandleFlaps(){

        }

        #endregion

    }

}