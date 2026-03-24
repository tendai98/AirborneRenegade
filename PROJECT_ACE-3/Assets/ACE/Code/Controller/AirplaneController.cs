using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace PROJECT_ACE_SIM{

    [RequireComponent(typeof(AirplaneCharacteristics))]
    public class AirplaneController : BaseRigidbodyController
    {

        #region Variables
        [Tooltip("Weight in kgs")]
        public float airplaneWeight = 1200f;
        public Transform centerOfGravity;
        public AirplaneCharacteristics airplaneCharacteristics;


        [Header("Input")]
        public BaseAirplaneInput input;

        [Header("Airplane Characteristics")]
        public AirplaneCharacteristics characteristics;

        [Header("Engines")]
        public List<Engine> engines = new List<Engine>();

        [Header("Wheels")]
        public List<Wheels> wheels = new List<Wheels>();

        [Header("Control Surfaces")]
        public List<ControlSurfaces> controlSurfaces = new List<ControlSurfaces>();

        #endregion

        #region Builtin Methods
        public override void Start() {
            base.Start();
            if(rigidBody){
                rigidBody.mass = airplaneWeight;
                if(centerOfGravity){
                    rigidBody.centerOfMass = centerOfGravity.localPosition;
                }

                characteristics = GetComponent<AirplaneCharacteristics>();
                if(characteristics){
                    characteristics.InitCharacteristics(rigidBody, input);
                }
            }

            if(wheels != null){
                if(wheels.Count > 0){
                    foreach (Wheels wheel in wheels)
                    {
                        wheel.InitWheel();
                    }
                }
            }

        }

        void Update(){
            rigidBody.mass = airplaneCharacteristics.kph > 12 ? 15000f : airplaneWeight;
        }

        #endregion

        #region Custom Methods
        protected  override void HandlePhysics(){
            if(input){
                HandleEngines();
                HandleAerodynamics();
                HandleWheels();
                HandleAltitude();
                HandleControlSurfaces();
                HandleCharacteristics();

            }
        }

        void HandleEngines(){
            if(engines != null){
                if(engines.Count > 0){
                    foreach (Engine engine in engines)
                    {
                        input.StickyThrottleControl();
                        rigidBody.AddForce(engine.CalculateForce(input.StickyThrottleControl()));
                    }
                }
            }
        }

        void HandleAerodynamics(){

        }


        void HandleWheels(){
            if(wheels.Count > 0){
                foreach(Wheels wheel in wheels){
                    wheel.HandleWheel(input);
                }
            }
        }

        void HandleAltitude(){

        }

        void  HandleControlSurfaces(){
            if(controlSurfaces.Count > 0){
                foreach(ControlSurfaces controlSurface in controlSurfaces){
                    controlSurface.HandleControlSurface(input);
                }
            }
        }

        void HandleCharacteristics(){
            if(characteristics){
                characteristics.UpdateCharacteristics();
            }
        }

        #endregion

    }

}