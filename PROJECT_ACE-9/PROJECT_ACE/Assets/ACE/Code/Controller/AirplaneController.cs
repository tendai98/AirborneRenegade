using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace PROJECT_ACE_SIM{

    [RequireComponent(typeof(AirplaneCharacteristics))]
    public class AirplaneController : BaseRigidbodyController
    {

        #region Variables
        [Tooltip("Weight in kgs")]
        private float airplaneWeight = 1200f;
        public const float MAX_TAKEOFF_SPEED = 700f;
        public bool nwsModeDisabled = false; // Must be linked to NWS Switch on HOTAS
        private float forceMultiplier = 500f;
        public Transform centerOfGravity;
        public GameObject cameraGameObject;
        public GameObject targetingHUD;
        public bool isCockpitViewEnabled = true;

        public AirplaneCharacteristics airplaneCharacteristics;
       
        private Vector3 engineThrustForce;
        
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

        public HOTAS hotasInterface;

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
            rigidBody.mass  = airplaneCharacteristics.kph > 12 ? 15000f : airplaneWeight;
       
            if(airplaneCharacteristics.kph > MAX_TAKEOFF_SPEED && !nwsModeDisabled){
                characteristics.enableFlightDynamics = true;
            }else if(airplaneCharacteristics.kph < (MAX_TAKEOFF_SPEED / 4f) && nwsModeDisabled){
                characteristics.enableFlightDynamics = false;
            }

            if(isCockpitViewEnabled){
                targetingHUD.SetActive(true);
                cameraGameObject.transform.localPosition = new Vector3(0.03f, 3.25f, 6.5f);
            }else{
                targetingHUD.SetActive(true); // Enabled for testing
                cameraGameObject.transform.localPosition = new Vector3(0f, 4f, -10f);
            }
        }

        #endregion

        #region Custom Methods
        protected  override void HandlePhysics(){
            if(input){
                HandleEngines();
                HandleWheels();
                HandleControlSurfaces();
                HandleCharacteristics();
            }
        }

        void HandleEngines(){
            if(engines != null){
                if(engines.Count > 0){
                    foreach (Engine engine in engines)
                    {
                        engineThrustForce = engine.CalculateForce(input.StickyThrottleControl() * forceMultiplier);
                        rigidBody.AddForce(engineThrustForce);
                    }
                }
            }
        }

        void HandleWheels(){
            if(wheels.Count > 0){
                foreach(Wheels wheel in wheels){
                    wheel.HandleWheel(input);
                }
            }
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