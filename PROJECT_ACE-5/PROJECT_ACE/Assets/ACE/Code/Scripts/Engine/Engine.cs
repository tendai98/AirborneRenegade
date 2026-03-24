using UnityEngine;

namespace PROJECT_ACE_SIM{

    public class Engine : MonoBehaviour
    {
        #region Variables
        [Header("Engine Properties")]
        public float maxForce = 200000f;
        public float maxRPM = 12000f;
        public float MAX_FUEL_CAPACITY = 100000f;
        public float currentFuelCapacity = 0f;
        public float fuelConsumptionDecrement = 1f;
        public float epuPower = 0f;
        public float currentRPM = 0f;
        public float epuPowerIncrement = 0.1f;
        public float MAX_EPU_POWER = 100f;
        public AnimationCurve powerCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
        #endregion

        #region Builtin Methods
        
        void Start(){
            currentFuelCapacity = MAX_FUEL_CAPACITY;
        }

        #endregion

        #region Custom Methods
        public Vector3 CalculateForce(float throttle){

            // Calculate Power
            float finalThrottle = Mathf.Clamp01(throttle);
            finalThrottle = powerCurve.Evaluate(finalThrottle);

            // Calculate RPM
            currentRPM = finalThrottle * maxRPM;
            
            float finalPower = finalThrottle * maxForce;
            Vector3 finalForce = transform.forward * finalPower;
            return finalForce;
        }
        #endregion

    }

}